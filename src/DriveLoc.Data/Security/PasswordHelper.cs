using DriveLoc.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace DriveLoc.Data.Security;

// Hachage des mots de passe (algorithme PBKDF2 fourni par Microsoft).
public static class PasswordHelper
{
    private static readonly PasswordHasher<Utilisateur> Hasher = new();

    public static string Hash(string motDePasse)
    {
        return Hasher.HashPassword(new Utilisateur(), motDePasse);
    }

    public static bool Verify(string hash, string motDePasse)
    {
        if (string.IsNullOrEmpty(hash)) return false;
        var resultat = Hasher.VerifyHashedPassword(new Utilisateur(), hash, motDePasse);
        return resultat != PasswordVerificationResult.Failed;
    }
}
