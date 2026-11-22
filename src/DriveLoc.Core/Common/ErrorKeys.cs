namespace DriveLoc.Core.Common;

// Toutes les cles d'erreur au meme endroit (evite les fautes de frappe).
public static class ErrorKeys
{
    public const string NotFound = "NOT_FOUND";
    public const string VehiculeIndisponible = "VEHICULE_INDISPONIBLE";
    public const string DatesInvalides = "DATES_INVALIDES";
    public const string PermisExpire = "PERMIS_EXPIRE";
    public const string TransitionInterdite = "TRANSITION_INTERDITE";
    public const string ImmatriculationDupliquee = "IMMATRICULATION_DUPLIQUEE";
    public const string EmailDuplique = "EMAIL_DUPLIQUE";
    public const string CinDuplique = "CIN_DUPLIQUE";
    public const string IdentifiantsInvalides = "IDENTIFIANTS_INVALIDES";
    public const string CompteInactif = "COMPTE_INACTIF";

    // Ajouts (ne cassent rien dans le contrat) :
    public const string SuppressionImpossible = "SUPPRESSION_IMPOSSIBLE"; // ligne utilisee ailleurs (ex : categorie avec vehicules)
    public const string MotDePasseInvalide = "MOT_DE_PASSE_INVALIDE";     // moins de 6 caracteres
    public const string MontantInvalide = "MONTANT_INVALIDE";             // montant <= 0
}
