using DriveLoc.Core.Common;
using DriveLoc.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

// CRUD de base pour toutes les entites.
// Chaque methode ouvre un DbContext neuf ("using") : pas de donnees perimees entre deux ecrans.
public class EfCrudService<T> : ICrudService<T> where T : class
{
    protected readonly IDbContextFactory<AppDbContext> DbFactory;

    public EfCrudService(IDbContextFactory<AppDbContext> dbFactory)
    {
        DbFactory = dbFactory;
    }

    // ---- Methodes que les services enfants peuvent redefinir ----

    // Requete de depart (ex : ajouter des Include).
    protected virtual IQueryable<T> Query(AppDbContext db) => db.Set<T>();

    // Filtre de recherche. "search" est deja en minuscules.
    protected virtual IQueryable<T> ApplySearch(IQueryable<T> query, string search) => query;

    // Retourne une cle d'erreur (ErrorKeys) si l'entite est invalide, sinon null.
    protected virtual Task<string?> ValidateAsync(AppDbContext db, T entity, CancellationToken ct)
        => Task.FromResult<string?>(null);

    // Appelee juste avant d'enregistrer une modification.
    protected virtual void BeforeUpdate(AppDbContext db, T entity) { }

    // ---- CRUD ----

    public virtual async Task<PagedResult<T>> ListAsync(ListQuery query, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        IQueryable<T> requete = Query(db).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
            requete = ApplySearch(requete, query.Search.Trim().ToLower());

        return await requete.ToPagedResultAsync(db, query, ct);
    }

    public virtual async Task<T?> GetAsync(int id, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);
        return await Query(db).AsNoTracking()
            .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, ct);
    }

    public virtual async Task<Result<T>> CreateAsync(T entity, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);

        string? erreur = await ValidateAsync(db, entity, ct);
        if (erreur != null) return Result<T>.Fail(erreur);

        // On n'ajoute que l'entite elle-meme (pas ses objets lies) : utilisez les Id (ex : CategorieId).
        db.Entry(entity).State = EntityState.Added;
        await db.SaveChangesAsync(ct);
        return Result<T>.Ok(entity);
    }

    public virtual async Task<Result> UpdateAsync(T entity, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);

        string? erreur = await ValidateAsync(db, entity, ct);
        if (erreur != null) return Result.Fail(erreur);

        db.Entry(entity).State = EntityState.Modified;
        BeforeUpdate(db, entity);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Fail(ErrorKeys.NotFound); // la ligne n'existe plus
        }
        return Result.Ok();
    }

    public virtual async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        using var db = await DbFactory.CreateDbContextAsync(ct);

        T? entity = await db.Set<T>().FindAsync(new object[] { id }, ct);
        if (entity == null) return Result.Fail(ErrorKeys.NotFound);

        db.Set<T>().Remove(entity);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return Result.Fail(ErrorKeys.SuppressionImpossible); // encore utilisee ailleurs
        }
        return Result.Ok();
    }
}
