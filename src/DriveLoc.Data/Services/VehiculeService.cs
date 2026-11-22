using DriveLoc.Core.Common;
using DriveLoc.Core.Entities;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public class VehiculeService : EfCrudService<Vehicule>, IVehiculeService
{
    public VehiculeService(IDbContextFactory<AppDbContext> dbFactory) : base(dbFactory) { }

    // Chaque vehicule est charge avec sa categorie et ses images.
    protected override IQueryable<Vehicule> Query(AppDbContext db)
    {
        return db.Vehicules.Include(v => v.Categorie).Include(v => v.Images);
    }

    protected override IQueryable<Vehicule> ApplySearch(IQueryable<Vehicule> query, string search)
    {
        return query.Where(v => v.Immatriculation.ToLower().Contains(search)
                             || v.Marque.ToLower().Contains(search)
                             || v.Modele.ToLower().Contains(search));
    }

    protected override async Task<string?> ValidateAsync(AppDbContext db, Vehicule vehicule, CancellationToken ct)
    {
        vehicule.Immatriculation = vehicule.Immatriculation.Trim().ToUpper();

        bool dejaPrise = await db.Vehicules
            .AnyAsync(v => v.Immatriculation == vehicule.Immatriculation && v.Id != vehicule.Id, ct);
        return dejaPrise ? ErrorKeys.ImmatriculationDupliquee : null;
    }

    // La fiche d'un vehicule contient aussi ses entretiens.
    public override async Task<Vehicule?> GetAsync(int id, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        return await Query(db).Include(v => v.Entretiens).AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id, ct);
    }

    public async Task<PagedResult<Vehicule>> SearchAsync(VehiculeFilter filter, ListQuery query, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        IQueryable<Vehicule> requete = Query(db).AsNoTracking();

        if (filter.CategorieId != null) requete = requete.Where(v => v.CategorieId == filter.CategorieId);
        if (filter.Statut != null)      requete = requete.Where(v => v.Statut == filter.Statut);
        if (filter.Carburant != null)   requete = requete.Where(v => v.Carburant == filter.Carburant);
        if (filter.Boite != null)       requete = requete.Where(v => v.Boite == filter.Boite);
        if (filter.NbPlacesMin != null) requete = requete.Where(v => v.NbPlaces >= filter.NbPlacesMin);

        if (!string.IsNullOrWhiteSpace(query.Search))
            requete = ApplySearch(requete, query.Search.Trim().ToLower());

        return await requete.ToPagedResultAsync(db, query, ct);
    }

    public async Task<Result> AddImageAsync(int vehiculeId, string cheminRelatif, bool principale, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        if (!await db.Vehicules.AnyAsync(v => v.Id == vehiculeId, ct))
            return Result.Fail(ErrorKeys.NotFound);

        var images = await db.ImagesVehicules.Where(i => i.VehiculeId == vehiculeId).ToListAsync(ct);

        if (images.Count == 0) principale = true;          // la premiere image est toujours principale
        if (principale)
        {
            foreach (var image in images) image.EstPrincipale = false;
        }

        db.ImagesVehicules.Add(new ImageVehicule
        {
            VehiculeId = vehiculeId,
            Chemin = cheminRelatif,
            EstPrincipale = principale
        });
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> RemoveImageAsync(int imageId, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        ImageVehicule? image = await db.ImagesVehicules.FindAsync(new object[] { imageId }, ct);
        if (image == null) return Result.Fail(ErrorKeys.NotFound);

        db.ImagesVehicules.Remove(image);

        // Si on supprime l'image principale, une autre image devient principale.
        if (image.EstPrincipale)
        {
            ImageVehicule? autre = await db.ImagesVehicules
                .FirstOrDefaultAsync(i => i.VehiculeId == image.VehiculeId && i.Id != image.Id, ct);
            if (autre != null) autre.EstPrincipale = true;
        }

        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> SetMainImageAsync(int imageId, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        ImageVehicule? choisie = await db.ImagesVehicules.FindAsync(new object[] { imageId }, ct);
        if (choisie == null) return Result.Fail(ErrorKeys.NotFound);

        var images = await db.ImagesVehicules.Where(i => i.VehiculeId == choisie.VehiculeId).ToListAsync(ct);
        foreach (var image in images)
        {
            image.EstPrincipale = image.Id == imageId;
        }

        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
