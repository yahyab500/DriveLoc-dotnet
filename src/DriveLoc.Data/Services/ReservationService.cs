using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Infrastructure;
using DriveLoc.Core.Rules;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DriveLoc.Data.Services;

public class ReservationService : IReservationService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAvailabilityService _availability;
    private readonly ILogger<ReservationService> _logger;

    public ReservationService(IDbContextFactory<AppDbContext> dbFactory,
        IAvailabilityService availability, ILogger<ReservationService> logger)
    {
        _dbFactory = dbFactory;
        _availability = availability;
        _logger = logger;
    }

    public async Task<Result<Reservation>> CreateAsync(CreateReservationRequest request, CancellationToken ct = default)
    {
        // 1. Dates : debut a partir d'aujourd'hui et fin apres debut
        DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Today);
        if (request.DateFin <= request.DateDebut || request.DateDebut < aujourdhui)
            return Result<Reservation>.Fail(ErrorKeys.DatesInvalides);

        using var db = await _dbFactory.CreateDbContextAsync(ct);

        // 2. Le client et le vehicule existent
        Client? client = await db.Clients.FindAsync(new object[] { request.ClientId }, ct);
        Vehicule? vehicule = await db.Vehicules.Include(v => v.Categorie)
            .FirstOrDefaultAsync(v => v.Id == request.VehiculeId, ct);
        if (client == null || vehicule == null || vehicule.Categorie == null)
            return Result<Reservation>.Fail(ErrorKeys.NotFound);

        // 3. Le permis est valide jusqu'au retour
        if (client.ExpirationPermis < request.DateFin)
            return Result<Reservation>.Fail(ErrorKeys.PermisExpire);

        // 4. Le vehicule est libre
        bool disponible = await _availability.IsAvailableAsync(request.VehiculeId, request.DateDebut, request.DateFin, null, ct);
        if (!disponible)
            return Result<Reservation>.Fail(ErrorKeys.VehiculeIndisponible);

        // 5. Calcul du prix (fige dans la reservation)
        decimal tarif = vehicule.TarifJournalierSpecifique ?? vehicule.Categorie.TarifJournalier;
        int jours = ReservationRules.CalculerNombreJours(request.DateDebut, request.DateFin);

        bool enAttente = request.Source == SourceReservation.Desktop && request.Provisoire;

        var reservation = new Reservation
        {
            Code = Guid.NewGuid().ToString(),   // provisoire, remplace juste apres
            ClientId = client.Id,
            VehiculeId = vehicule.Id,
            DateDebut = request.DateDebut,
            DateFin = request.DateFin,
            NombreJours = jours,
            TarifJournalierApplique = tarif,
            MontantTotal = jours * tarif,
            CautionMontant = vehicule.Categorie.Caution,
            Statut = enAttente ? StatutReservation.EnAttente : StatutReservation.Confirmee,
            Source = request.Source,
            CreeParUtilisateurId = request.CreeParUtilisateurId,
            Notes = request.Notes
        };

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(ct);

        // 6. Code lisible base sur l'Id genere par la base : il est donc forcement unique.
        reservation.Code = $"DL-{reservation.CreeLe.Year}-{reservation.Id:D6}";
        await db.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {Code} creee ({Source})", reservation.Code, reservation.Source);
        return Result<Reservation>.Ok(reservation);
    }

    public async Task<decimal> ComputeTotalAsync(int vehiculeId, DateOnly debut, DateOnly fin, CancellationToken ct = default)
    {
        if (fin <= debut) return 0;

        using var db = await _dbFactory.CreateDbContextAsync(ct);
        Vehicule? vehicule = await db.Vehicules.Include(v => v.Categorie).AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == vehiculeId, ct);
        if (vehicule == null || vehicule.Categorie == null) return 0;

        decimal tarif = vehicule.TarifJournalierSpecifique ?? vehicule.Categorie.TarifJournalier;
        return ReservationRules.CalculerNombreJours(debut, fin) * tarif;
    }

    public async Task<Result> ChangeStatusAsync(int reservationId, StatutReservation nouveauStatut, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        Reservation? reservation = await db.Reservations.Include(r => r.Vehicule)
            .FirstOrDefaultAsync(r => r.Id == reservationId, ct);
        if (reservation == null || reservation.Vehicule == null)
            return Result.Fail(ErrorKeys.NotFound);

        if (!ReservationRules.TransitionAutorisee(reservation.Statut, nouveauStatut))
            return Result.Fail(ErrorKeys.TransitionInterdite);

        // Une reservation "en attente" ne bloque pas le vehicule : on reverifie avant de la confirmer.
        if (nouveauStatut == StatutReservation.Confirmee)
        {
            bool disponible = await _availability.IsAvailableAsync(reservation.VehiculeId,
                reservation.DateDebut, reservation.DateFin, reservation.Id, ct);
            if (!disponible) return Result.Fail(ErrorKeys.VehiculeIndisponible);
        }

        Vehicule vehicule = reservation.Vehicule;

        if (nouveauStatut == StatutReservation.EnCours)       // remise des cles
        {
            vehicule.Statut = StatutVehicule.Loue;
            reservation.KmDepart ??= vehicule.Kilometrage;
        }
        else if (nouveauStatut == StatutReservation.Terminee) // retour du vehicule
        {
            vehicule.Statut = StatutVehicule.Disponible;
            if (reservation.KmRetour > vehicule.Kilometrage)
                vehicule.Kilometrage = reservation.KmRetour.Value;
        }

        reservation.Statut = nouveauStatut;
        await db.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {Code} : statut {Statut}", reservation.Code, nouveauStatut);
        return Result.Ok();
    }

    public Task<Result> CancelAsync(int reservationId, CancellationToken ct = default)
    {
        return ChangeStatusAsync(reservationId, StatutReservation.Annulee, ct);
    }

    public async Task<PagedResult<Reservation>> ListAsync(ListQuery query, StatutReservation? statut = null,
        int? clientId = null, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        IQueryable<Reservation> requete = db.Reservations
            .Include(r => r.Client)
            .Include(r => r.Vehicule)
            .AsNoTracking();

        if (statut != null)   requete = requete.Where(r => r.Statut == statut);
        if (clientId != null) requete = requete.Where(r => r.ClientId == clientId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string s = query.Search.Trim().ToLower();
            requete = requete.Where(r => r.Code.ToLower().Contains(s)
                                      || r.Client!.Nom.ToLower().Contains(s)
                                      || r.Vehicule!.Immatriculation.ToLower().Contains(s));
        }

        return await requete.ToPagedResultAsync(db, query, ct);
    }

    public async Task<Reservation?> GetAsync(int id, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Reservations
            .Include(r => r.Client)
            .Include(r => r.Vehicule).ThenInclude(v => v!.Categorie)
            .Include(r => r.Paiements)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    // Donnees du bon de reservation (PDF) : on copie les champs utiles dans un objet simple.
    public async Task<BonReservationData?> BuildBonDataAsync(int reservationId, CancellationToken ct = default)
    {
        Reservation? r = await GetAsync(reservationId, ct);
        if (r == null || r.Client == null || r.Vehicule == null) return null;

        var paiements = r.Paiements
            .OrderBy(p => p.Date)
            .Select(p => new LignePaiement(p.Date, p.Type, p.Mode, p.Montant))
            .ToList();

        return new BonReservationData(
            CodeReservation: r.Code,
            DateEmission: DateTime.UtcNow,
            ClientNomComplet: $"{r.Client.Prenom} {r.Client.Nom}",
            ClientCin: r.Client.Cin,
            ClientTelephone: r.Client.Telephone,
            ClientEmail: r.Client.Email,
            NumeroPermis: r.Client.NumeroPermis,
            VehiculeLibelle: $"{r.Vehicule.Marque} {r.Vehicule.Modele} ({r.Vehicule.Annee})",
            Immatriculation: r.Vehicule.Immatriculation,
            DateDebut: r.DateDebut,
            DateFin: r.DateFin,
            NombreJours: r.NombreJours,
            TarifJournalier: r.TarifJournalierApplique,
            MontantTotal: r.MontantTotal,
            Caution: r.CautionMontant,
            Statut: r.Statut,
            Paiements: paiements,
            QrContent: $"driveloc://reservation/{r.Code}");
    }
}
