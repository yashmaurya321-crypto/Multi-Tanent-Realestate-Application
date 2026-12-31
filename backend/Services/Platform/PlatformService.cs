using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PlatformService(AppDbContext db) : IPlatformService
{
    public Task<List<AgencyDto>> ListAgenciesAsync(int skip, int take) => db.Tenants
        .OrderByDescending(t => t.CreatedAt)
        .Skip(Math.Max(skip, 0)).Take(Math.Clamp(take, 1, 100))
        .Select(t => new AgencyDto(t.Id, t.Name, t.SubscriptionStatus, t.TrialEndsAt, t.CurrentPeriodEnd,
            t.SuspendedAt,
            db.Organizations.Count(o => o.TenantId == t.Id),
            db.Members.Where(m => m.TenantId == t.Id && m.IsActive).Select(m => m.UserId).Distinct().Count()))
        .ToListAsync();

    public async Task<bool> SetSuspensionAsync(Guid tenantId, bool suspended)
    {
        DateTimeOffset? at = suspended ? DateTimeOffset.UtcNow : null;
        var rows = await db.Tenants.Where(t => t.Id == tenantId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.SuspendedAt, at));
        return rows != 0;
    }
}
