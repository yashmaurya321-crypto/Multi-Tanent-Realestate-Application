using backend.Auth;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Reports;

public interface IReportService
{
    Task<DashboardDto> DashboardAsync(Guid orgId, OrgAccess access);
    Task<AnalyticsDto> AnalyticsAsync(Guid orgId, int months);
    Task<byte[]?> ExportAsync(Guid orgId, string type, int months);
}

public class ReportService(AppDbContext db) : IReportService
{
    private static readonly TimeSpan India = new(5, 30, 0);

    private static DateTimeOffset MonthStart(int monthsBack)
    {
        var now = DateTimeOffset.UtcNow.ToOffset(India);
        return new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, India).AddMonths(-monthsBack);
    }

    private IQueryable<Deal> Completed(Guid orgId) =>
        db.Deals.AsNoTracking().Where(d => d.OrganizationId == orgId && d.Status == "completed");

    public async Task<DashboardDto> DashboardAsync(Guid orgId, OrgAccess access)
    {
        bool Can(Resource r) => Permissions.Allows(access.Role, r, Act.Read);
        var month = MonthStart(0).ToUniversalTime();
        int? properties = null, available = null, active = null, completed = null, monthly = null;
        decimal? sales = null, revenue = null, monthRevenue = null;
        Dictionary<string, int>? pipeline = null;

        if (Can(Resource.Properties))
        {
            var query = db.Properties.Where(p => p.OrganizationId == orgId);
            properties = await query.CountAsync();
            available = await query.CountAsync(p => p.Status == "available");
        }
        if (Can(Resource.Leads))
        {
            var counts = await db.Leads.Where(l => l.OrganizationId == orgId).GroupBy(l => l.Status)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
            pipeline = LeadPipeline.Stages.ToDictionary(s => s, s => counts.FirstOrDefault(c => c.Key == s)?.Count ?? 0);
            active = pipeline.Where(x => LeadPipeline.IsOpen(x.Key)).Sum(x => x.Value);
        }
        if (Can(Resource.Deals))
        {
            completed = await Completed(orgId).CountAsync();
            var thisMonth = Completed(orgId).Where(d => d.ClosedAt >= month);
            monthly = await thisMonth.CountAsync();
            sales = await thisMonth.SumAsync(d => d.Amount);
        }
        if (Can(Resource.Payments))
        {
            revenue = await Completed(orgId).SumAsync(d => d.AgencyCommission);
            monthRevenue = await Completed(orgId).Where(d => d.ClosedAt >= month).SumAsync(d => d.AgencyCommission);
        }

        var tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Id == access.TenantId);
        return new(properties, available, active, completed, monthly, sales, revenue, monthRevenue, pipeline,
            tenant?.TrialEndsAt, tenant?.CurrentPeriodEnd);
    }

    public async Task<AnalyticsDto> AnalyticsAsync(Guid orgId, int months)
    {
        months = Math.Clamp(months, 1, 24);
        var from = MonthStart(months - 1).ToUniversalTime();

        var deals = await Completed(orgId).Where(d => d.ClosedAt >= from).ToListAsync();
        var leads = await db.Leads.AsNoTracking().Where(l => l.OrganizationId == orgId && l.CreatedAt >= from)
            .Select(l => new { l.AssignedTo, l.Status, l.CreatedAt }).ToListAsync();
        var now = DateTimeOffset.UtcNow;
        var visits = await db.SiteVisits.AsNoTracking()
            .Where(v => v.OrganizationId == orgId && v.Status == "completed"
                && v.ScheduledAt >= from && v.ScheduledAt <= now)
            .GroupBy(v => v.AssignedTo).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();

        static string Key(DateTimeOffset at) => at.ToOffset(India).ToString("yyyy-MM");
        var series = Enumerable.Range(0, months).Select(i => Key(MonthStart(months - 1 - i))).Select(m =>
        {
            var closed = deals.Where(d => d.ClosedAt is { } at && Key(at) == m).ToList();
            return new MonthStatsDto(m, closed.Count, closed.Sum(d => d.Amount),
                closed.Sum(d => d.AgencyCommission), leads.Count(l => Key(l.CreatedAt) == m));
        }).ToList();

        var members = await (
            from m in db.Members
            join p in db.Profiles on m.UserId equals p.Id
            join o in db.Organizations on m.TenantId equals o.TenantId
            where o.Id == orgId && (m.OrganizationId == null || m.OrganizationId == orgId)
            select new { m.Id, m.Role, m.IsActive, Name = p.FullName ?? p.Email }).ToListAsync();

        var brokers = members.Select(m =>
        {
            var own = deals.Where(d => d.AssignedTo == m.Id).ToList();
            var assigned = leads.Where(l => l.AssignedTo == m.Id).ToList();
            var row = new BrokerPerformanceDto(m.Id, m.Name ?? "Broker", assigned.Count,
                assigned.Count(l => l.Status == LeadPipeline.Won),
                visits.FirstOrDefault(v => v.Key == m.Id)?.Count ?? 0,
                own.Count, own.Sum(d => d.Amount), own.Sum(d => d.AgencyCommission),
                own.Sum(d => d.BrokerCommission ?? 0),
                own.Sum(d => d.CommissionPaid ? 0 : d.BrokerCommission ?? 0));
            var show = (m.Role == Permissions.Broker && m.IsActive) || row.Leads + row.Visits + row.Deals > 0;
            return (row, show);
        }).Where(x => x.show).Select(x => x.row).OrderByDescending(b => b.Sales).ThenBy(b => b.Name).ToList();

        return new(series, brokers);
    }

    public async Task<byte[]?> ExportAsync(Guid orgId, string type, int months)
    {
        months = Math.Clamp(months, 1, 24);
        if (type == "sales")
        {
            var from = MonthStart(months - 1).ToUniversalTime();
            var rows = await Completed(orgId).Where(d => d.ClosedAt >= from).OrderByDescending(d => d.ClosedAt)
                .Select(d => new
                {
                    d.ClosedAt, d.Amount, d.AgencyCommission, d.BrokerCommission, d.CommissionPaid,
                    Buyer = db.Leads.Where(l => l.Id == d.LeadId).Select(l => l.ContactName).FirstOrDefault(),
                    Property = db.Properties.Where(p => p.Id == d.PropertyId).Select(p => p.Title).FirstOrDefault(),
                    Broker = (from m in db.Members
                              join p in db.Profiles on m.UserId equals p.Id
                              where m.Id == d.AssignedTo
                              select p.FullName ?? p.Email).FirstOrDefault(),
                }).ToListAsync();
            return Csv.Write(
                ["Closed", "Buyer or tenant", "Property", "Broker", "Amount", "Agency commission",
                    "Broker commission", "Commission paid"],
                rows.Select(r => new object?[]
                {
                    r.ClosedAt?.ToOffset(India).ToString("yyyy-MM-dd"), r.Buyer, r.Property, r.Broker,
                    r.Amount, r.AgencyCommission, r.BrokerCommission, r.CommissionPaid ? "Yes" : "No"
                }));
        }

        if (type is not ("brokers" or "monthly")) return null;
        var data = await AnalyticsAsync(orgId, months);
        return type == "monthly"
            ? Csv.Write(["Month", "Deals", "Sales value", "Revenue", "New leads"],
                data.Months.Select(m => new object?[] { m.Month, m.Deals, m.Sales, m.Revenue, m.Leads }))
            : Csv.Write(["Broker", "Leads", "Won", "Completed visits", "Deals", "Sales value",
                    "Agency commission", "Broker commission", "Unpaid"],
                data.Brokers.Select(b => new object?[]
                {
                    b.Name, b.Leads, b.Won, b.Visits, b.Deals, b.Sales, b.AgencyCommission, b.Earned, b.Unpaid
                }));
    }
}
