using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using DriveLoc.Data.Security;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class UtilisateurService : EfCrudService<Utilisateur>, IUtilisateurService
{
    public UtilisateurService(IDbContextFactory<AppDbContext> dbFactory) : base(dbFactory) { }

    protected override IQueryable<Utilisateur> ApplySearch(IQueryable<Utilisateur> query, string search)
    {
        return query.Where(u => u.Nom.ToLower().Contains(search) || u.Email.Contains(search));
    }

    protected override async Task<string?> ValidateAsync(AppDbContext db, Utilisateur utilisateur, CancellationToken ct)
    {
        utilisateur.Email = utilisateur.Email.Trim().ToLower();

        bool emailPris = await db.Utilisateurs
            .AnyAsync(u => u.Email == utilisateur.Email && u.Id != utilisateur.Id, ct);
        return emailPris ? ErrorKeys.EmailDuplique : null;
    }

    // Le formulaire de modification ne doit jamais ecraser le mot de passe.
    protected override void BeforeUpdate(AppDbContext db, Utilisateur utilisateur)
    {
        db.Entry(utilisateur).Property(u => u.MotDePasseHash).IsModified = false;
    }

    public async Task<Result> ResetPasswordAsync(int utilisateurId, string newPassword, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            return Result.Fail(ErrorKeys.MotDePasseInvalide);

        using var db = await DbFactory.CreateDbContextAsync(ct);
        Utilisateur? utilisateur = await db.Utilisateurs.FindAsync(new object[] { utilisateurId }, ct);
        if (utilisateur == null) return Result.Fail(ErrorKeys.NotFound);

        utilisateur.MotDePasseHash = PasswordHelper.Hash(newPassword);
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
