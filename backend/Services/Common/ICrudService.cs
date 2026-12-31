using backend.Auth;
using backend.Models;

namespace backend.Services;

public interface ICrudService<T> where T : OrgEntity
{
    Task<List<T>> ListAsync(Guid orgId, int skip, int take, CancellationToken ct);
    Task<T?> GetAsync(Guid orgId, Guid id);
    Task CreateAsync(Guid orgId, T entity, OrgAccess access);

    Task<T?> UpdateAsync(Guid orgId, Guid id, T changes);

    Task<bool> DeleteAsync(Guid orgId, Guid id);
}
