using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Entities;

public class Entretien
{
    public int Id { get; set; }
    public int VehiculeId { get; set; }
    public TypeEntretien Type { get; set; }
    public DateOnly? DateEcheance { get; set; }        // assurance, visite technique
    public int? KmEcheance { get; set; }               // vidange
    public StatutEntretien Statut { get; set; } = StatutEntretien.Planifie;
    public string? Commentaire { get; set; }
}
