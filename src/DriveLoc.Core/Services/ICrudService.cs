using DriveLoc.Core.Common;

namespace DriveLoc.Core.Services;

// CRUD generique, utilise par toutes les entites simples.
public interface ICrudService<T> where T : class
{
    Task<PagedResult<T>> ListAsync(ListQuery query, CancellationToken ct = default);
    Task<T?> GetAsync(int id, CancellationToken ct = default);
    Task<Result<T>> CreateAsync(T entity, CancellationToken ct = default);
    Task<Result> UpdateAsync(T entity, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
