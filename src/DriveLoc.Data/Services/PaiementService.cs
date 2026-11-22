using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class PaiementService : IPaiementService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public PaiementService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<Result<Paiement>> AddAsync(Paiement paiement, CancellationToken ct = default)
    {
        if (paiement.Montant <= 0)
            return Result<Paiement>.Fail(ErrorKeys.MontantInvalide);

        using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (!await db.Reservations.AnyAsync(r => r.Id == paiement.ReservationId, ct))
            return Result<Paiement>.Fail(ErrorKeys.NotFound);

        if (paiement.Date == default)
            paiement.Date = DateOnly.FromDateTime(DateTime.Today);

        db.Paiements.Add(paiement);
        await db.SaveChangesAsync(ct);
        return Result<Paiement>.Ok(paiement);
    }

    public async Task<IReadOnlyList<Paiement>> ListByReservationAsync(int reservationId, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Paiements.AsNoTracking()
            .Where(p => p.ReservationId == reservationId)
            .OrderBy(p => p.Date)
            .ToListAsync(ct);
    }

    // Reste a payer = montant total - (acomptes + soldes). La caution n'est pas un paiement de la location.
    public async Task<decimal> GetResteAPayerAsync(int reservationId, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        Reservation? reservation = await db.Reservations.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reservationId, ct);
        if (reservation == null) return 0;

        decimal dejaPaye = await db.Paiements
            .Where(p => p.ReservationId == reservationId && p.Type != TypePaiement.Caution)
            .SumAsync(p => p.Montant, ct);

        return Math.Max(0, reservation.MontantTotal - dejaPaye);
    }
}
