using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;
using DriveLoc.Core.Rules;
using DriveLoc.Data.Security;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Seed;

// Donnees de demonstration, ajoutees seulement si la base est vide.
// Comptes de demo : admin@driveloc.ma / Admin123!   et   agent@driveloc.ma / Agent123!
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Utilisateurs.AnyAsync()) return;   // deja rempli

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // ---- Utilisateurs du back-office
        db.Utilisateurs.AddRange(
            new Utilisateur { Nom = "Administrateur", Email = "admin@driveloc.ma", Role = RoleUtilisateur.Admin, MotDePasseHash = PasswordHelper.Hash("Admin123!") },
            new Utilisateur { Nom = "Agent Comptoir", Email = "agent@driveloc.ma", Role = RoleUtilisateur.Agent, MotDePasseHash = PasswordHelper.Hash("Agent123!") });

        // ---- Categories
        var eco = new CategorieVehicule { Nom = "Économique", TarifJournalier = 250, Caution = 3000 };
        var suv = new CategorieVehicule { Nom = "SUV", TarifJournalier = 550, Caution = 6000 };
        var utilitaire = new CategorieVehicule { Nom = "Utilitaire", TarifJournalier = 450, Caution = 5000 };
        db.Categories.AddRange(eco, suv, utilitaire);

        // ---- Vehicules
        var clio = new Vehicule { Immatriculation = "12345-A-1", Marque = "Renault", Modele = "Clio 5", Annee = 2023, Carburant = Carburant.Diesel, Boite = BoiteVitesse.Manuelle, NbPlaces = 5, Kilometrage = 42000, Categorie = eco };
        var logan = new Vehicule { Immatriculation = "23456-B-6", Marque = "Dacia", Modele = "Logan", Annee = 2022, Carburant = Carburant.Essence, Boite = BoiteVitesse.Manuelle, NbPlaces = 5, Kilometrage = 61000, Categorie = eco };
        var i20 = new Vehicule { Immatriculation = "34567-D-1", Marque = "Hyundai", Modele = "i20", Annee = 2024, Carburant = Carburant.Essence, Boite = BoiteVitesse.Automatique, NbPlaces = 5, Kilometrage = 15000, Categorie = eco };
        var tucson = new Vehicule { Immatriculation = "45678-A-6", Marque = "Hyundai", Modele = "Tucson", Annee = 2023, Carburant = Carburant.Diesel, Boite = BoiteVitesse.Automatique, NbPlaces = 5, Kilometrage = 38000, Categorie = suv };
        var duster = new Vehicule { Immatriculation = "56789-B-1", Marque = "Dacia", Modele = "Duster", Annee = 2022, Carburant = Carburant.Diesel, Boite = BoiteVitesse.Manuelle, NbPlaces = 5, Kilometrage = 74600, Categorie = suv };
        var kangoo = new Vehicule { Immatriculation = "67890-D-6", Marque = "Renault", Modele = "Kangoo", Annee = 2021, Carburant = Carburant.Diesel, Boite = BoiteVitesse.Manuelle, NbPlaces = 2, Kilometrage = 98000, Categorie = utilitaire };
        db.Vehicules.AddRange(clio, logan, i20, tucson, duster, kangoo);

        // ---- Entretiens (pour voir des alertes)
        clio.Entretiens.Add(new Entretien { Type = TypeEntretien.Assurance, DateEcheance = today.AddDays(10) });
        tucson.Entretiens.Add(new Entretien { Type = TypeEntretien.VisiteTechnique, DateEcheance = today.AddDays(60) });
        duster.Entretiens.Add(new Entretien { Type = TypeEntretien.Vidange, KmEcheance = 75000 });

        // ---- Clients
        var sara = new Client { Nom = "Alaoui", Prenom = "Sara", Cin = "AB123456", Telephone = "0612345678", Email = "sara.alaoui@example.com", Adresse = "Casablanca", NumeroPermis = "P-2019-0451", ExpirationPermis = today.AddYears(4) };
        var omar = new Client { Nom = "Bennani", Prenom = "Omar", Cin = "CD234567", Telephone = "0623456789", Email = "omar.bennani@example.com", Adresse = "Rabat", NumeroPermis = "P-2015-1188", ExpirationPermis = today.AddYears(2) };
        var nadia = new Client { Nom = "El Idrissi", Prenom = "Nadia", Cin = "EF345678", Telephone = "0634567890", Email = "nadia.elidrissi@example.com", Adresse = "Marrakech", NumeroPermis = "P-2012-0730", ExpirationPermis = today.AddDays(20) };
        db.Clients.AddRange(sara, omar, nadia);

        // ---- Reservations (passees, en cours et futures, pour le tableau de bord)
        var reservations = new List<Reservation>
        {
            NouvelleReservation(nadia, duster, today.AddDays(-60), today.AddDays(-55), StatutReservation.Terminee),
            NouvelleReservation(omar, kangoo, today.AddDays(-35), today.AddDays(-30), StatutReservation.Terminee),
            NouvelleReservation(sara, clio, today.AddDays(-20), today.AddDays(-15), StatutReservation.Terminee),
            NouvelleReservation(omar, tucson, today.AddDays(-2), today.AddDays(3), StatutReservation.EnCours),
            NouvelleReservation(sara, i20, today.AddDays(5), today.AddDays(8), StatutReservation.Confirmee),
            NouvelleReservation(omar, logan, today.AddDays(10), today.AddDays(12), StatutReservation.EnAttente)
        };
        tucson.Statut = StatutVehicule.Loue;

        // Paiements : les locations terminees sont payees, celle en cours a un acompte.
        foreach (var r in reservations)
        {
            if (r.Statut == StatutReservation.Terminee)
                r.Paiements.Add(new Paiement { Montant = r.MontantTotal, Type = TypePaiement.Solde, Mode = ModePaiement.Carte, Date = r.DateDebut });
            if (r.Statut == StatutReservation.EnCours)
                r.Paiements.Add(new Paiement { Montant = 1000, Type = TypePaiement.Acompte, Mode = ModePaiement.Especes, Date = r.DateDebut });
        }
        db.Reservations.AddRange(reservations);

        await db.SaveChangesAsync();

        // Code lisible a partir de l'Id (meme format que ReservationService).
        foreach (var r in reservations)
            r.Code = $"DL-{r.CreeLe.Year}-{r.Id:D6}";
        await db.SaveChangesAsync();
    }

    private static Reservation NouvelleReservation(Client client, Vehicule vehicule,
        DateOnly debut, DateOnly fin, StatutReservation statut)
    {
        int jours = ReservationRules.CalculerNombreJours(debut, fin);
        decimal tarif = vehicule.Categorie!.TarifJournalier;

        return new Reservation
        {
            Code = Guid.NewGuid().ToString(),
            Client = client,
            Vehicule = vehicule,
            DateDebut = debut,
            DateFin = fin,
            NombreJours = jours,
            TarifJournalierApplique = tarif,
            MontantTotal = jours * tarif,
            CautionMontant = vehicule.Categorie.Caution,
            Statut = statut,
            Source = SourceReservation.Desktop
        };
    }
}
