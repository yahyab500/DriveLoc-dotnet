using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Rules;

// Regles metier des reservations, ecrites une seule fois et testees (voir DriveLoc.Tests).
public static class ReservationRules
{
    // Deux periodes [debut, fin[ se chevauchent si l'une commence avant que l'autre finisse.
    // Exemple : 10->15 et 15->18 ne se chevauchent PAS (la voiture rendue le 15 peut repartir le 15).
    public static bool PeriodesSeChevauchent(DateOnly debut1, DateOnly fin1, DateOnly debut2, DateOnly fin2)
    {
        return debut1 < fin2 && fin1 > debut2;
    }

    // Nombre de jours factures (au minimum 1).
    public static int CalculerNombreJours(DateOnly debut, DateOnly fin)
    {
        return Math.Max(1, fin.DayNumber - debut.DayNumber);
    }

    // Seules ces reservations "bloquent" un vehicule.
    public static bool BloqueLeVehicule(StatutReservation statut)
    {
        return statut == StatutReservation.Confirmee || statut == StatutReservation.EnCours;
    }

    // Changements de statut autorises.
    public static bool TransitionAutorisee(StatutReservation actuel, StatutReservation nouveau)
    {
        switch (actuel)
        {
            case StatutReservation.EnAttente:
                return nouveau == StatutReservation.Confirmee || nouveau == StatutReservation.Annulee;
            case StatutReservation.Confirmee:
                return nouveau == StatutReservation.EnCours || nouveau == StatutReservation.Annulee;
            case StatutReservation.EnCours:
                return nouveau == StatutReservation.Terminee;
            default:
                return false; // Terminee et Annulee sont definitifs
        }
    }
}
