namespace DriveLoc.Core.Enums;

public enum RoleUtilisateur   { Admin, Agent }
public enum StatutVehicule    { Disponible, Loue, Maintenance }
public enum Carburant         { Essence, Diesel, Hybride, Electrique }
public enum BoiteVitesse      { Manuelle, Automatique }
public enum StatutReservation { EnAttente, Confirmee, EnCours, Terminee, Annulee }
public enum SourceReservation { Web, Desktop }
public enum TypePaiement      { Acompte, Solde, Caution }
public enum ModePaiement      { Especes, Carte, Virement }
public enum TypeEntretien     { Vidange, Assurance, VisiteTechnique, Autre }
public enum StatutEntretien   { Planifie, Realise }
