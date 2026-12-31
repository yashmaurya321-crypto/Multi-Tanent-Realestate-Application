using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface IVisitRules
{
    void EnsureFutureTime(DateTimeOffset at);
    Task EnsurePropertyCanBeShownAsync(Guid orgId, Guid propertyId);
    Task EnsureNoClashAsync(Guid orgId, SiteVisit visit);
}

public class VisitRules(AppDbContext db) : IVisitRules
{
    public static readonly TimeSpan Gap = TimeSpan.FromHours(1);

    public void EnsureFutureTime(DateTimeOffset at)
    {
        var now = DateTimeOffset.UtcNow;
        if (at < now.AddMinutes(-5)) throw new BusinessRuleException("Pick a time in the future.");
        if (at > now.AddYears(1)) throw new BusinessRuleException("Pick a time within the next year.");
    }

    public async Task EnsurePropertyCanBeShownAsync(Guid orgId, Guid propertyId)
    {
        if (!await db.Properties.AnyAsync(p => p.OrganizationId == orgId && p.Id == propertyId
                && (p.Status == "available" || p.Status == "on_hold")))
            throw new BusinessRuleException("Choose a property that is available or on hold.");
    }

    public async Task EnsureNoClashAsync(Guid orgId, SiteVisit visit)
    {
        if (visit.AssignedTo is { } broker) await db.LockAsync($"visit:{broker}");

        var from = visit.ScheduledAt.ToUniversalTime() - Gap;
        var to = visit.ScheduledAt.ToUniversalTime() + Gap;
        var clash = await db.SiteVisits.AnyAsync(v => v.OrganizationId == orgId && v.Id != visit.Id
            && v.Status == "scheduled" && v.ScheduledAt > from && v.ScheduledAt < to
            && (v.LeadId == visit.LeadId || (visit.AssignedTo != null && v.AssignedTo == visit.AssignedTo)));
        if (clash)
            throw new BusinessRuleException("This broker or lead already has a visit within an hour of that time.", 409);
    }
}
