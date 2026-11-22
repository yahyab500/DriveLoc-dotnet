using DriveLoc.Core.Common;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data.Services;

public static class QueryExtensions
{
    // Trie puis decoupe une requete en pages. Utilise par toutes les listes.
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> source,
        AppDbContext db, ListQuery query, CancellationToken ct) where T : class
    {
        int page = Math.Max(1, query.Page);
        int pageSize = Math.Clamp(query.PageSize, 1, 100);

        // Tri sur la colonne demandee si elle existe, sinon sur Id.
        string colonne = "Id";
        if (!string.IsNullOrWhiteSpace(query.SortBy)
            && db.Model.FindEntityType(typeof(T))?.FindProperty(query.SortBy) != null)
        {
            colonne = query.SortBy;
        }

        IQueryable<T> triee = query.Descending
            ? source.OrderByDescending(e => EF.Property<object>(e, colonne))
            : source.OrderBy(e => EF.Property<object>(e, colonne));

        int total = await source.CountAsync(ct);
        List<T> items = await triee.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T>(items, total, page, pageSize);
    }
}
