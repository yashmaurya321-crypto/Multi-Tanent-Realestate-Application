using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class SiteVisitService(AppDbContext db, IVisitRules rules, IBrokerDirectory brokers)
    : CrudService<SiteVisit>(db)
{
    private readonly AppDbContext _db = db;

    protected override IReadOnlyCollection<string> ReadOnlyOnUpdate =>
        [nameof(SiteVisit.LeadId), nameof(SiteVisit.Status), nameof(SiteVisit.Feedback)];

    protected override void Prepare(SiteVisit visit, OrgAccess access)
    {
        visit.Status = "scheduled";
        visit.Feedback = null;
        if (access.Role == Permissions.Broker) visit.AssignedTo = access.MemberId;
    }

    protected override async Task ValidateCreateAsync(Guid orgId, SiteVisit visit, OrgAccess access)
    {
        rules.EnsureFutureTime(visit.ScheduledAt);
        await rules.EnsurePropertyCanBeShownAsync(orgId, visit.PropertyId);

        var lead = await _db.Leads.FirstOrDefaultAsync(l => l.OrganizationId == orgId && l.Id == visit.LeadId)
            ?? throw new BusinessRuleException("Lead not found.");
        if (!LeadPipeline.IsOpen(lead.Status))
            throw new BusinessRuleException("This lead is closed. Reopen it before scheduling a visit.");

        if (visit.AssignedTo is { } chosen)
            await brokers.EnsureActiveBrokerAsync(orgId, chosen);
        else if (lead.AssignedTo is { } owner && await brokers.IsActiveBrokerAsync(orgId, owner))
            visit.AssignedTo = owner;

        await rules.EnsureNoClashAsync(orgId, visit);

        if (access.Role == Permissions.Broker && lead.AssignedTo != access.MemberId) return;
        lead.AssignedTo ??= visit.AssignedTo;
        if (lead.Status is LeadPipeline.New or LeadPipeline.Contacted) lead.Status = LeadPipeline.Visit;
    }

    protected override async Task ValidateUpdateAsync(Guid orgId, SiteVisit current, SiteVisit changes)
    {
        if (current.Status != "scheduled")
            throw new BusinessRuleException("Only a scheduled visit can be changed. Schedule a new one instead.");
        changes.LeadId = current.LeadId;

        var moved = changes.ScheduledAt.ToUniversalTime() != current.ScheduledAt.ToUniversalTime();
        var reassigned = changes.AssignedTo != current.AssignedTo;
        if (moved) rules.EnsureFutureTime(changes.ScheduledAt);
        if (changes.PropertyId != current.PropertyId)
            await rules.EnsurePropertyCanBeShownAsync(orgId, changes.PropertyId);
        if (reassigned && changes.AssignedTo is { } brokerId)
            await brokers.EnsureActiveBrokerAsync(orgId, brokerId);
        if (moved || reassigned) await rules.EnsureNoClashAsync(orgId, changes);
    }
}
