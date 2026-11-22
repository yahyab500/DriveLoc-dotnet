namespace DriveLoc.Core.Common;

// Une page de resultats + le nombre total de lignes (pour afficher "page 2 sur 7").
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
