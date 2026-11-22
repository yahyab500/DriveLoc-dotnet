using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class CategorieService : EfCrudService<CategorieVehicule>, ICategorieService
{
    public CategorieService(IDbContextFactory<AppDbContext> dbFactory) : base(dbFactory) { }

    protected override IQueryable<CategorieVehicule> ApplySearch(IQueryable<CategorieVehicule> query, string search)
    {
        return query.Where(c => c.Nom.ToLower().Contains(search));
    }
    // Suppression d'une categorie qui a des vehicules : refusee par la base -> SUPPRESSION_IMPOSSIBLE.
}
