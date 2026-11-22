namespace DriveLoc.Core.Entities;

public class CategorieVehicule
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";              // Economique, SUV, Utilitaire...
    public decimal TarifJournalier { get; set; }       // en MAD
    public decimal Caution { get; set; }               // en MAD
    public List<Vehicule> Vehicules { get; set; } = new();
}
