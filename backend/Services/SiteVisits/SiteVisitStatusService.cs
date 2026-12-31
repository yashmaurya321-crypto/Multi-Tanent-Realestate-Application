using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface ISiteVisitStatusService
{
    Task<SiteVisit?> ChangeAsync(Guid orgId, Guid id, string status, string? feedback);
}

public class SiteVisitStatusService(AppDbContext db) : ISiteVisitStatusService
{
    public async Task<SiteVisit?> ChangeAsync(Guid orgId, Guid id, string status, string? feedback)
    {
        await db.LockAsync($"visit-status:{id}");
        var visit = await db.SiteVisits.FirstOrDefaultAsync(v => v.OrganizationId == orgId && v.Id == id);
        if (visit is null) return null;

        var allowed = visit.Status == "scheduled"
            ? status is "completed" or "cancelled" or "no_show"
            : visit.Status == "completed" && status == "completed";
        if (!allowed)
            throw new BusinessRuleException($"A {visit.Status} visit cannot be marked {status}.");
        if (status is "completed" or "no_show" && visit.ScheduledAt > DateTimeOffset.UtcNow)
            throw new BusinessRuleException("This visit has not happened yet.");

        visit.Status = status;
        visit.Feedback = string.IsNullOrWhiteSpace(feedback) ? null : feedback.Trim();
        await db.SaveChangesAsync();
        return visit;
    }
}
