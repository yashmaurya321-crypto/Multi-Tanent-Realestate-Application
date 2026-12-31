using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface ISiteVisitQueryService
{
    Task<PagedResult<SiteVisitDto>> SearchAsync(Guid orgId, VisitFilter filter);
    Task<VisitRemindersDto> RemindersAsync(Guid orgId);
}

public class SiteVisitQueryService(AppDbContext db) : ISiteVisitQueryService
{
    private IQueryable<SiteVisit> InOrg(Guid orgId) =>
        db.SiteVisits.AsNoTracking().Where(v => v.OrganizationId == orgId);

    public async Task<PagedResult<SiteVisitDto>> SearchAsync(Guid orgId, VisitFilter f)
    {
        var now = DateTimeOffset.UtcNow;
        var query = InOrg(orgId);
        query = f.View switch
        {
            "upcoming" => query.Where(v => v.Status == "scheduled" && v.ScheduledAt >= now),
            "overdue" => query.Where(v => v.Status == "scheduled" && v.ScheduledAt < now),
            "history" => query.Where(v => v.Status != "scheduled"),
            _ => query
        };
        if (f.AssignedTo is { } broker) query = query.Where(v => v.AssignedTo == broker);
        if (f.LeadId is { } lead) query = query.Where(v => v.LeadId == lead);

        var total = await query.CountAsync();
        var size = Math.Clamp(f.PageSize, 1, 100);
        var page = Math.Clamp(f.Page, 1, 10_000);
        var ordered = f.View is "upcoming" or "overdue"
            ? query.OrderBy(v => v.ScheduledAt)
            : query.OrderByDescending(v => v.ScheduledAt);
        var items = await Project(ordered.ThenBy(v => v.Id).Skip((page - 1) * size).Take(size)).ToListAsync();

        return new(items, total, page, size);
    }

    public async Task<VisitRemindersDto> RemindersAsync(Guid orgId)
    {
        var now = DateTimeOffset.UtcNow;
        var until = now.AddHours(24);
        var scheduled = InOrg(orgId).Where(v => v.Status == "scheduled");

        var soon = await Project(scheduled.Where(v => v.ScheduledAt >= now && v.ScheduledAt <= until)
            .OrderBy(v => v.ScheduledAt).Take(20)).ToListAsync();
        var overdue = await scheduled.CountAsync(v => v.ScheduledAt < now);
        return new(soon, overdue);
    }

    private IQueryable<SiteVisitDto> Project(IQueryable<SiteVisit> visits) => visits.Select(v => new SiteVisitDto(
        v.Id, v.LeadId, v.PropertyId, v.AssignedTo, v.ScheduledAt, v.Status, v.Feedback, v.ReminderSentAt,
        db.Leads.Where(l => l.Id == v.LeadId).Select(l => l.ContactName).FirstOrDefault(),
        db.Leads.Where(l => l.Id == v.LeadId).Select(l => l.ContactPhone).FirstOrDefault(),
        db.Properties.Where(p => p.Id == v.PropertyId).Select(p => p.Title).FirstOrDefault(),
        db.Properties.Where(p => p.Id == v.PropertyId).Select(p => p.City).FirstOrDefault(),
        (from m in db.Members
         join p in db.Profiles on m.UserId equals p.Id
         where m.Id == v.AssignedTo
         select p.FullName ?? p.Email).FirstOrDefault()));
}
