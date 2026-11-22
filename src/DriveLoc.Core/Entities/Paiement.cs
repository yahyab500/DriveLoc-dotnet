using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Entities;

public class Paiement
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public decimal Montant { get; set; }
    public TypePaiement Type { get; set; }
    public ModePaiement Mode { get; set; }
    public DateOnly Date { get; set; }
}
