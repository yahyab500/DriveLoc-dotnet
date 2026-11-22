using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Services;

public interface IUtilisateurService : ICrudService<Utilisateur>
{
    // A appeler juste apres CreateAsync pour donner un mot de passe au nouvel utilisateur.
    Task<Result> ResetPasswordAsync(int utilisateurId, string newPassword, CancellationToken ct = default);
}

public interface IClientService : ICrudService<Client>
{
    Task<Client?> GetByUserIdAsync(string identityUserId, CancellationToken ct = default);
}

public interface ICategorieService : ICrudService<CategorieVehicule> { }

public interface IEntretienService : ICrudService<Entretien> { }

public record VehiculeFilter(int? CategorieId = null, StatutVehicule? Statut = null,
                             Carburant? Carburant = null, BoiteVitesse? Boite = null,
                             int? NbPlacesMin = null);

public interface IVehiculeService : ICrudService<Vehicule>
{
    Task<PagedResult<Vehicule>> SearchAsync(VehiculeFilter filter, ListQuery query,
                                            CancellationToken ct = default);
    Task<Result> AddImageAsync(int vehiculeId, string cheminRelatif, bool principale,
                               CancellationToken ct = default);
    Task<Result> RemoveImageAsync(int imageId, CancellationToken ct = default);
    Task<Result> SetMainImageAsync(int imageId, CancellationToken ct = default);   // choisir l'image principale
}

public interface IUserAuthService
{
    Task<Result<Utilisateur>> LoginAsync(string email, string motDePasse, CancellationToken ct = default);
}
