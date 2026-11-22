using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Entities;

public class Vehicule
{
    public int Id { get; set; }
    public string Immatriculation { get; set; } = "";  // unique
    public string Marque { get; set; } = "";
    public string Modele { get; set; } = "";
    public int Annee { get; set; }
    public Carburant Carburant { get; set; }
    public BoiteVitesse Boite { get; set; }
    public int NbPlaces { get; set; }
    public int Kilometrage { get; set; }
    public StatutVehicule Statut { get; set; } = StatutVehicule.Disponible;
    public decimal? TarifJournalierSpecifique { get; set; }  // si rempli, remplace le tarif de la categorie

    public int CategorieId { get; set; }
    public CategorieVehicule? Categorie { get; set; }

    public List<ImageVehicule> Images { get; set; } = new();
    public List<Entretien> Entretiens { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
}
