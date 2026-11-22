using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Entities;

// Employe qui utilise le back-office (Admin ou Agent).
public class Utilisateur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Email { get; set; } = "";           // unique
    public string MotDePasseHash { get; set; } = "";  // jamais le mot de passe en clair
    public RoleUtilisateur Role { get; set; }
    public bool Actif { get; set; } = true;
    public DateTime CreeLe { get; set; } = DateTime.UtcNow;
}
