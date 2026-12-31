using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class CrudService<T>(AppDbContext db) : ICrudService<T> where T : OrgEntity
{
    private static readonly string[] ServerOwned =
        ["Id", "OrganizationId", "CreatedAt", "CreatedBy", "ClosedAt", "BrokerCommission",
         "ConvertedAt", "ReminderSentAt"];

    private IQueryable<T> InOrg(Guid orgId) => db.Set<T>().Where(x => x.OrganizationId == orgId);

    public Task<List<T>> ListAsync(Guid orgId, int skip, int take, CancellationToken ct) =>
        InOrg(orgId).AsNoTracking().OrderBy(x => x.Id)
            .Skip(Math.Max(skip, 0)).Take(Math.Clamp(take, 1, 100)).ToListAsync(ct);

    public Task<T?> GetAsync(Guid orgId, Guid id) =>
        InOrg(orgId).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task CreateAsync(Guid orgId, T entity, OrgAccess access)
    {
        var entry = db.Entry(entity);
        foreach (var p in entry.Properties.Where(p => ServerOwned.Contains(p.Metadata.Name)))
            p.CurrentValue = p.Metadata.ClrType.IsValueType && Nullable.GetUnderlyingType(p.Metadata.ClrType) is null
                ? Activator.CreateInstance(p.Metadata.ClrType) : null;
        entity.OrganizationId = orgId;
        Prepare(entity, access);
        await ValidateCreateAsync(orgId, entity, access);

        db.Add(entity);
        await db.SaveChangesAsync();
        await entry.ReloadAsync();
    }

    public async Task<T?> UpdateAsync(Guid orgId, Guid id, T changes)
    {
        if (await InOrg(orgId).FirstOrDefaultAsync(x => x.Id == id) is not { } row) return null;

        changes.Id = id;
        changes.OrganizationId = orgId;
        await ValidateUpdateAsync(orgId, row, changes);
        var entry = db.Entry(row);
        entry.CurrentValues.SetValues(changes);
        foreach (var p in entry.Properties)
        {
            var keep = ServerOwned.Contains(p.Metadata.Name)
                || ReadOnlyOnUpdate.Contains(p.Metadata.Name)
                || p.Metadata.Name == "Images"
                || (p.Metadata.Name == "PaidAt" && p.CurrentValue is DateTimeOffset at && at == default);
            if (!keep) continue;
            p.CurrentValue = p.OriginalValue;
            p.IsModified = false;
        }

        await db.SaveChangesAsync();
        await entry.ReloadAsync();
        return row;
    }

    public async Task<bool> DeleteAsync(Guid orgId, Guid id)
    {
        if (await InOrg(orgId).FirstOrDefaultAsync(x => x.Id == id) is not { } row) return false;
        await ValidateDeleteAsync(row);
        db.Remove(row);
        await db.SaveChangesAsync();
        await AfterDeleteAsync(row);
        return true;
    }


    protected virtual IReadOnlyCollection<string> ReadOnlyOnUpdate => [];
    protected virtual void Prepare(T entity, OrgAccess access) { }
    protected virtual Task ValidateCreateAsync(Guid orgId, T entity, OrgAccess access) => Task.CompletedTask;
    protected virtual Task ValidateUpdateAsync(Guid orgId, T current, T changes) => Task.CompletedTask;
    protected virtual Task ValidateDeleteAsync(T row) => Task.CompletedTask;
    protected virtual Task AfterDeleteAsync(T row) => Task.CompletedTask;
}
