using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface ILeadWorkflowService
{
    Task<Lead?> ChangeStatusAsync(Guid orgId, Guid leadId, string status);
    Task<Lead?> AssignAsync(Guid orgId, Guid leadId, Guid? brokerId, OrgAccess actor);
}

public class LeadWorkflowService(AppDbContext db, IBrokerDirectory brokers) : ILeadWorkflowService
{
    private Task<Lead?> FindAsync(Guid orgId, Guid id) =>
        db.Leads.FirstOrDefaultAsync(l => l.OrganizationId == orgId && l.Id == id);

    public async Task<Lead?> ChangeStatusAsync(Guid orgId, Guid leadId, string status)
    {
        await db.LockAsync($"lead:{leadId}");
        if (await FindAsync(orgId, leadId) is not { } lead) return null;
        if (lead.Status == status) return lead;
        if (!LeadPipeline.CanMove(lead.Status, status))
            throw new BusinessRuleException($"A lead cannot move from '{lead.Status}' to '{status}'.");
        if (status == LeadPipeline.Won)
            throw new BusinessRuleException("Complete the sale on the Sales page to mark this lead won.");

        lead.Status = status;
        await db.SaveChangesAsync();
        return lead;
    }

    public async Task<Lead?> AssignAsync(Guid orgId, Guid leadId, Guid? brokerId, OrgAccess actor)
    {
        if (!Permissions.CanAssign(actor.Role))
            throw new BusinessRuleException("Your role cannot assign leads.", 403);

        await db.LockAsync($"lead:{leadId}");
        if (await FindAsync(orgId, leadId) is not { } lead) return null;
        if (lead.AssignedTo == brokerId) return lead;
        if (brokerId is { } id) await brokers.EnsureActiveBrokerAsync(orgId, id);

        var previous = lead.AssignedTo;
        lead.AssignedTo = brokerId;
        if (brokerId is not null)
        {
            var now = DateTimeOffset.UtcNow;
            var visits = await db.SiteVisits.Where(v => v.OrganizationId == orgId && v.LeadId == leadId
                && v.Status == "scheduled" && v.ScheduledAt > now
                && (v.AssignedTo == null || v.AssignedTo == previous)).ToListAsync();
            foreach (var visit in visits) visit.AssignedTo = brokerId;
        }
        await db.SaveChangesAsync();
        return lead;
    }
}
