using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class EntretienService : EfCrudService<Entretien>, IEntretienService
{
    public EntretienService(IDbContextFactory<AppDbContext> dbFactory) : base(dbFactory) { }

    protected override IQueryable<Entretien> ApplySearch(IQueryable<Entretien> query, string search)
    {
        return query.Where(e => e.Commentaire != null && e.Commentaire.ToLower().Contains(search));
    }
}
