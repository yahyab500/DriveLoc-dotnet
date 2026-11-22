using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Infrastructure;

namespace DriveLoc.Core.Services;

// Disponibilite : un vehicule est INDISPONIBLE pour [debut, fin[ si
//   - il est en Maintenance, OU
//   - une reservation Confirmee ou EnCours chevauche la periode
//     (existante.DateDebut < fin ET existante.DateFin > debut).
public interface IAvailabilityService
{
    Task<bool> IsAvailableAsync(int vehiculeId, DateOnly debut, DateOnly fin,
                                int? excludeReservationId = null, CancellationToken ct = default);
    Task<IReadOnlyList<Vehicule>> SearchAvailableAsync(DateOnly debut, DateOnly fin,
                                int? categorieId = null, CancellationToken ct = default);
}

public record CreateReservationRequest(int ClientId, int VehiculeId, DateOnly DateDebut, DateOnly DateFin,
                                       SourceReservation Source, int? CreeParUtilisateurId = null,
                                       bool Provisoire = false, string? Notes = null);

public interface IReservationService
{
    // Web => Confirmee. Desktop => Confirmee, ou EnAttente si Provisoire = true.
    Task<Result<Reservation>> CreateAsync(CreateReservationRequest request, CancellationToken ct = default);
    Task<decimal> ComputeTotalAsync(int vehiculeId, DateOnly debut, DateOnly fin,
                                    CancellationToken ct = default);
    Task<Result> ChangeStatusAsync(int reservationId, StatutReservation nouveauStatut,
                                   CancellationToken ct = default);
    Task<Result> CancelAsync(int reservationId, CancellationToken ct = default);
    Task<PagedResult<Reservation>> ListAsync(ListQuery query, StatutReservation? statut = null,
                                             int? clientId = null, CancellationToken ct = default);
    Task<Reservation?> GetAsync(int id, CancellationToken ct = default);
    Task<BonReservationData?> BuildBonDataAsync(int reservationId, CancellationToken ct = default);
}

public interface IPaiementService
{
    Task<Result<Paiement>> AddAsync(Paiement paiement, CancellationToken ct = default);
    Task<IReadOnlyList<Paiement>> ListByReservationAsync(int reservationId, CancellationToken ct = default);
    Task<decimal> GetResteAPayerAsync(int reservationId, CancellationToken ct = default);
}
