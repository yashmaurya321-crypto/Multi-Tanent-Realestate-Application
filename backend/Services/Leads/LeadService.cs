using backend.Auth;
using backend.Data;
using backend.Models;

namespace backend.Services;

public class LeadService(AppDbContext db, IBrokerDirectory brokers) : CrudService<Lead>(db)
{
    protected override IReadOnlyCollection<string> ReadOnlyOnUpdate =>
        [nameof(Lead.Status), nameof(Lead.AssignedTo), nameof(Lead.CustomerId)];

    protected override void Prepare(Lead lead, OrgAccess access)
    {
        lead.Status = LeadPipeline.New;
        lead.CustomerId = null;
        if (access.Role == Permissions.Broker) lead.AssignedTo = access.MemberId;
    }

    protected override async Task ValidateCreateAsync(Guid orgId, Lead lead, OrgAccess access)
    {
        if (lead.AssignedTo is { } brokerId) await brokers.EnsureActiveBrokerAsync(orgId, brokerId);
    }
}
