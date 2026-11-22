using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

// Disponibilite des vehicules. Meme regle que ReservationRules.PeriodesSeChevauchent,
// ecrite ici directement dans la requete pour qu'EF la traduise en SQL.
public class AvailabilityService : IAvailabilityService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public AvailabilityService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<bool> IsAvailableAsync(int vehiculeId, DateOnly debut, DateOnly fin,
        int? excludeReservationId = null, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);

        Vehicule? vehicule = await db.Vehicules.FindAsync(new object[] { vehiculeId }, ct);
        if (vehicule == null || vehicule.Statut == StatutVehicule.Maintenance)
            return false;

        bool dejaReserve = await db.Reservations.AnyAsync(r =>
            r.VehiculeId == vehiculeId
            && (excludeReservationId == null || r.Id != excludeReservationId)
            && (r.Statut == StatutReservation.Confirmee || r.Statut == StatutReservation.EnCours)
            && r.DateDebut < fin && r.DateFin > debut, ct);

        return !dejaReserve;
    }

    public async Task<IReadOnlyList<Vehicule>> SearchAvailableAsync(DateOnly debut, DateOnly fin,
        int? categorieId = null, CancellationToken ct = default)
    {
        if (fin <= debut) return new List<Vehicule>();

        using var db = await _dbFactory.CreateDbContextAsync(ct);

        IQueryable<Vehicule> requete = db.Vehicules
            .Include(v => v.Categorie)
            .Include(v => v.Images)
            .Where(v => v.Statut != StatutVehicule.Maintenance);

        if (categorieId != null)
            requete = requete.Where(v => v.CategorieId == categorieId);

        requete = requete.Where(v => !v.Reservations.Any(r =>
            (r.Statut == StatutReservation.Confirmee || r.Statut == StatutReservation.EnCours)
            && r.DateDebut < fin && r.DateFin > debut));

        return await requete.AsNoTracking().OrderBy(v => v.Marque).ToListAsync(ct);
    }
}
