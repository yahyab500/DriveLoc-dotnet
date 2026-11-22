using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using DriveLoc.Data.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DriveLoc.Data.Services;

// Connexion au back-office.
public class UserAuthService : IUserAuthService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly ILogger<UserAuthService> _logger;

    public UserAuthService(IDbContextFactory<AppDbContext> dbFactory, ILogger<UserAuthService> logger)
    {
        _dbFactory = dbFactory;
        _logger = logger;
    }

    public async Task<Result<Utilisateur>> LoginAsync(string email, string motDePasse, CancellationToken ct = default)
    {
        string emailNormalise = (email ?? "").Trim().ToLower();

        using var db = await _dbFactory.CreateDbContextAsync(ct);
        Utilisateur? utilisateur = await db.Utilisateurs.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == emailNormalise, ct);

        // Meme message si l'email ou le mot de passe est faux (on ne dit pas lequel).
        if (utilisateur == null || !PasswordHelper.Verify(utilisateur.MotDePasseHash, motDePasse ?? ""))
        {
            _logger.LogWarning("Echec de connexion pour {Email}", emailNormalise);
            return Result<Utilisateur>.Fail(ErrorKeys.IdentifiantsInvalides);
        }

        if (!utilisateur.Actif)
            return Result<Utilisateur>.Fail(ErrorKeys.CompteInactif);

        _logger.LogInformation("Connexion de {Email}", emailNormalise);
        return Result<Utilisateur>.Ok(utilisateur);
    }
}
