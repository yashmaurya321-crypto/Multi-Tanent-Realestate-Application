using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface IDealQueryService
{
    Task<PagedResult<DealDto>> SearchAsync(Guid orgId, DealFilter filter);
    Task<List<BrokerCommissionDto>> CommissionsAsync(Guid orgId, DateTimeOffset? from, DateTimeOffset? to);
    Task<List<DealPayment>> PaymentsAsync(Guid orgId, Guid dealId);
}

public class DealQueryService(AppDbContext db) : IDealQueryService
{
    private IQueryable<Deal> InOrg(Guid orgId) => db.Deals.AsNoTracking().Where(d => d.OrganizationId == orgId);

    public async Task<PagedResult<DealDto>> SearchAsync(Guid orgId, DealFilter f)
    {
        var query = InOrg(orgId);
        if (!string.IsNullOrEmpty(f.Status)) query = query.Where(d => d.Status == f.Status);
        var total = await query.CountAsync();
        var size = Math.Clamp(f.PageSize, 1, 100);
        var page = Math.Clamp(f.Page, 1, 10_000);
        var items = await query.OrderByDescending(d => d.ClosedAt ?? d.CreatedAt).ThenBy(d => d.Id)
            .Skip((page - 1) * size).Take(size)
            .Select(d => new DealDto(d.Id, d.LeadId, d.PropertyId, d.AssignedTo, d.Status, d.Amount,
                d.AgencyCommission, d.BrokerCommission, d.CommissionPaid, d.ClosedAt, d.CreatedAt,
                db.Leads.Where(l => l.Id == d.LeadId).Select(l => l.ContactName).FirstOrDefault(),
                db.Properties.Where(p => p.Id == d.PropertyId).Select(p => p.Title).FirstOrDefault(),
                (from m in db.Members
                 join p in db.Profiles on m.UserId equals p.Id
                 where m.Id == d.AssignedTo
                 select p.FullName ?? p.Email).FirstOrDefault(),
                db.DealPayments.Where(p => p.DealId == d.Id).Sum(p => (decimal?)p.Amount) ?? 0))
            .ToListAsync();
        return new(items, total, page, size);
    }

    public async Task<List<BrokerCommissionDto>> CommissionsAsync(Guid orgId, DateTimeOffset? from, DateTimeOffset? to)
    {
        var query = InOrg(orgId).Where(d => d.Status == "completed");
        if (from is { } start) query = query.Where(d => d.ClosedAt >= start.ToUniversalTime());
        if (to is { } end) query = query.Where(d => d.ClosedAt < end.ToUniversalTime());

        var totals = await query.GroupBy(d => d.AssignedTo).Select(g => new
        {
            BrokerId = g.Key,
            Deals = g.Count(),
            Sales = g.Sum(d => d.Amount),
            Agency = g.Sum(d => d.AgencyCommission),
            Earned = g.Sum(d => d.BrokerCommission ?? 0),
            Unpaid = g.Sum(d => d.CommissionPaid ? 0 : d.BrokerCommission ?? 0),
        }).ToListAsync();

        var ids = totals.Select(t => t.BrokerId).ToList();
        var names = await (from m in db.Members
                           join p in db.Profiles on m.UserId equals p.Id
                           where ids.Contains(m.Id)
                           select new { m.Id, Name = p.FullName ?? p.Email })
            .ToDictionaryAsync(x => x.Id, x => x.Name);

        return [.. totals.OrderByDescending(t => t.Sales).Select(t => new BrokerCommissionDto(t.BrokerId,
            t.BrokerId is { } id ? names.GetValueOrDefault(id) : null,
            t.Deals, t.Sales, t.Agency, t.Earned, t.Unpaid))];
    }

    public Task<List<DealPayment>> PaymentsAsync(Guid orgId, Guid dealId) =>
        db.DealPayments.AsNoTracking().Where(p => p.OrganizationId == orgId && p.DealId == dealId)
            .OrderByDescending(p => p.PaidAt).ToListAsync();
}
