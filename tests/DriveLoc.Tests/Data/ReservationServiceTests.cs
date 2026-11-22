using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Services;
using DriveLoc.Data.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace DriveLoc.Tests.Data;

public class ReservationServiceTests
{
    private readonly TestDbFactory _factory = new();
    private readonly ReservationService _service;
    private readonly DateOnly _today = DateOnly.FromDateTime(DateTime.Today);
    private int _clientId;
    private int _vehiculeId;

    public ReservationServiceTests()
    {
        var availability = new AvailabilityService(_factory);
        _service = new ReservationService(_factory, availability, NullLogger<ReservationService>.Instance);

        // Donnees de depart : 1 categorie a 300 MAD/jour, 1 vehicule, 1 client
        using var db = _factory.CreateDbContext();
        var categorie = new CategorieVehicule { Nom = "Eco", TarifJournalier = 300, Caution = 2000 };
        var vehicule = new Vehicule { Immatriculation = "1-A-1", Marque = "Dacia", Modele = "Logan", Categorie = categorie };
        var client = new Client { Nom = "Test", Prenom = "Ali", Cin = "X1", Email = "ali@test.ma", ExpirationPermis = _today.AddYears(1) };
        db.AddRange(categorie, vehicule, client);
        db.SaveChanges();
        _clientId = client.Id;
        _vehiculeId = vehicule.Id;
    }

    private CreateReservationRequest Demande(int debutDans, int finDans) =>
        new(_clientId, _vehiculeId, _today.AddDays(debutDans), _today.AddDays(finDans), SourceReservation.Desktop);

    [Fact]
    public async Task Creer_une_reservation_valide_calcule_le_prix_et_le_code()
    {
        var resultat = await _service.CreateAsync(Demande(2, 5));

        Assert.True(resultat.IsSuccess);
        Assert.Equal(3, resultat.Value!.NombreJours);
        Assert.Equal(900m, resultat.Value.MontantTotal);
        Assert.Equal(StatutReservation.Confirmee, resultat.Value.Statut);
        Assert.StartsWith("DL-", resultat.Value.Code);
    }

    [Fact]
    public async Task Refuse_une_periode_qui_chevauche_une_reservation_confirmee()
    {
        await _service.CreateAsync(Demande(2, 5));

        var resultat = await _service.CreateAsync(Demande(4, 7));

        Assert.False(resultat.IsSuccess);
        Assert.Equal(ErrorKeys.VehiculeIndisponible, resultat.ErrorKey);
    }

    [Fact]
    public async Task Accepte_une_location_qui_commence_le_jour_du_retour()
    {
        await _service.CreateAsync(Demande(2, 5));

        var resultat = await _service.CreateAsync(Demande(5, 8));

        Assert.True(resultat.IsSuccess);
    }

    [Fact]
    public async Task Refuse_des_dates_inversees()
    {
        var resultat = await _service.CreateAsync(Demande(5, 2));
        Assert.Equal(ErrorKeys.DatesInvalides, resultat.ErrorKey);
    }

    [Fact]
    public async Task Refuse_si_le_permis_expire_avant_le_retour()
    {
        var resultat = await _service.CreateAsync(Demande(400, 405));
        Assert.Equal(ErrorKeys.PermisExpire, resultat.ErrorKey);
    }

    [Fact]
    public async Task Passer_en_cours_marque_le_vehicule_comme_loue()
    {
        var creation = await _service.CreateAsync(Demande(0, 3));

        var resultat = await _service.ChangeStatusAsync(creation.Value!.Id, StatutReservation.EnCours);

        Assert.True(resultat.IsSuccess);
        using var db = _factory.CreateDbContext();
        Assert.Equal(StatutVehicule.Loue, db.Vehicules.Find(_vehiculeId)!.Statut);
    }

    [Fact]
    public async Task Refuse_une_transition_interdite()
    {
        var creation = await _service.CreateAsync(Demande(1, 3));

        var resultat = await _service.ChangeStatusAsync(creation.Value!.Id, StatutReservation.Terminee);

        Assert.Equal(ErrorKeys.TransitionInterdite, resultat.ErrorKey);
    }

    [Fact]
    public async Task Le_reste_a_payer_ignore_la_caution()
    {
        var creation = await _service.CreateAsync(Demande(1, 4));   // 3 jours x 300 = 900
        var paiements = new PaiementService(_factory);
        int id = creation.Value!.Id;

        await paiements.AddAsync(new Paiement { ReservationId = id, Montant = 400, Type = TypePaiement.Acompte });
        await paiements.AddAsync(new Paiement { ReservationId = id, Montant = 2000, Type = TypePaiement.Caution });

        Assert.Equal(500m, await paiements.GetResteAPayerAsync(id));
    }
}
