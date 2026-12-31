using backend.Auth;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface IBrokerDirectory
{
    Task<List<BrokerDto>> ListAsync(Guid orgId);
    Task<bool> IsActiveBrokerAsync(Guid orgId, Guid memberId);
}

public static class BrokerRules
{
    public static async Task EnsureActiveBrokerAsync(this IBrokerDirectory brokers, Guid orgId, Guid memberId)
    {
        if (!await brokers.IsActiveBrokerAsync(orgId, memberId))
            throw new BusinessRuleException("Choose an active broker of this branch.");
    }
}

public class BrokerDirectory(AppDbContext db) : IBrokerDirectory
{
    private IQueryable<Member> Brokers(Guid orgId) =>
        from m in db.Members
        join o in db.Organizations on m.TenantId equals o.TenantId
        where o.Id == orgId && m.IsActive && m.Role == Permissions.Broker
            && (m.OrganizationId == null || m.OrganizationId == orgId)
        select m;

    public Task<List<BrokerDto>> ListAsync(Guid orgId) => (
        from m in Brokers(orgId)
        join p in db.Profiles on m.UserId equals p.Id
        orderby p.FullName
        select new BrokerDto(m.Id, p.FullName ?? p.Email ?? "Broker"))
        .ToListAsync();

    public Task<bool> IsActiveBrokerAsync(Guid orgId, Guid memberId) =>
        Brokers(orgId).AnyAsync(m => m.Id == memberId);
}
