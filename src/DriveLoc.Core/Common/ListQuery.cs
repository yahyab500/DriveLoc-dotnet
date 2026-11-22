namespace DriveLoc.Core.Common;

// Parametres d'une liste : recherche, tri et pagination.
public record ListQuery(string? Search = null, string? SortBy = null,
                        bool Descending = false, int Page = 1, int PageSize = 20);
