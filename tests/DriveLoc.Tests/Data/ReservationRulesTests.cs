using DriveLoc.Core.Enums;
using DriveLoc.Core.Rules;

namespace DriveLoc.Tests.Data;

public class ReservationRulesTests
{
    private static DateOnly Jour(int n) => new DateOnly(2026, 12, 1).AddDays(n);

    [Theory]
    [InlineData(10, 15, 12, 18, true)]   // chevauchement partiel
    [InlineData(10, 15, 11, 13, true)]   // l'une est dans l'autre
    [InlineData(10, 15, 15, 18, false)]  // rendue le 15, repart le 15 : OK
    [InlineData(10, 15, 5, 10, false)]   // finit le jour ou l'autre commence : OK
    [InlineData(10, 15, 20, 25, false)]  // aucun rapport
    public void PeriodesSeChevauchent_retourne_le_bon_resultat(int d1, int f1, int d2, int f2, bool attendu)
    {
        bool resultat = ReservationRules.PeriodesSeChevauchent(Jour(d1), Jour(f1), Jour(d2), Jour(f2));
        Assert.Equal(attendu, resultat);
    }

    [Fact]
    public void CalculerNombreJours_compte_les_nuits_avec_un_minimum_de_1()
    {
        Assert.Equal(5, ReservationRules.CalculerNombreJours(Jour(10), Jour(15)));
        Assert.Equal(1, ReservationRules.CalculerNombreJours(Jour(10), Jour(10)));
    }

    [Theory]
    [InlineData(StatutReservation.EnAttente, StatutReservation.Confirmee, true)]
    [InlineData(StatutReservation.Confirmee, StatutReservation.EnCours, true)]
    [InlineData(StatutReservation.EnCours, StatutReservation.Terminee, true)]
    [InlineData(StatutReservation.Confirmee, StatutReservation.Terminee, false)]
    [InlineData(StatutReservation.Terminee, StatutReservation.Annulee, false)]
    [InlineData(StatutReservation.Annulee, StatutReservation.Confirmee, false)]
    public void TransitionAutorisee_respecte_le_cycle_de_vie(StatutReservation actuel, StatutReservation nouveau, bool attendu)
    {
        Assert.Equal(attendu, ReservationRules.TransitionAutorisee(actuel, nouveau));
    }
}
