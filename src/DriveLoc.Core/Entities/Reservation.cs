using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Entities;

public class Reservation
{
    public int Id { get; set; }
    public string Code { get; set; } = "";             // unique, ex : DL-2026-000123

    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int VehiculeId { get; set; }
    public Vehicule? Vehicule { get; set; }

    public DateOnly DateDebut { get; set; }            // jour de remise des cles
    public DateOnly DateFin { get; set; }              // jour de retour
    public int NombreJours { get; set; }
    public decimal TarifJournalierApplique { get; set; }
    public decimal MontantTotal { get; set; }          // NombreJours x TarifJournalierApplique (fige a la creation)
    public decimal CautionMontant { get; set; }

    public StatutReservation Statut { get; set; }
    public SourceReservation Source { get; set; }
    public int? CreeParUtilisateurId { get; set; }     // null si creee depuis le web
    public DateTime CreeLe { get; set; } = DateTime.UtcNow;

    public int? KmDepart { get; set; }
    public int? KmRetour { get; set; }
    public string? Notes { get; set; }

    public List<Paiement> Paiements { get; set; } = new();
}
