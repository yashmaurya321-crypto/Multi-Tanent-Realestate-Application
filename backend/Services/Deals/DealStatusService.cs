using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface IDealStatusService
{
    Task<Deal?> ChangeAsync(Guid orgId, Guid id, string status);
    Task<Deal?> SetCommissionPaidAsync(Guid orgId, Guid id, bool paid);
}

public class DealStatusService(AppDbContext db) : IDealStatusService
{
    private async Task<Deal?> LockedAsync(Guid orgId, Guid id)
    {
        await db.LockAsync($"deal:{id}");
        return await db.Deals.FirstOrDefaultAsync(d => d.OrganizationId == orgId && d.Id == id);
    }

    public async Task<Deal?> ChangeAsync(Guid orgId, Guid id, string status)
    {
        if (await LockedAsync(orgId, id) is not { } deal) return null;
        if (deal.Status != "negotiation" || status is not ("completed" or "cancelled"))
            throw new BusinessRuleException($"A {deal.Status} deal cannot be marked {status}.");

        if (status == "completed")
        {
            await db.LockAsync($"property-sale:{deal.PropertyId}");
            if (!await db.Properties.AnyAsync(p => p.OrganizationId == orgId && p.Id == deal.PropertyId
                    && p.Status != "sold" && p.Status != "rented"))
                throw new BusinessRuleException("This property is already sold or rented.", 409);
            if (await db.Leads.AnyAsync(l => l.Id == deal.LeadId && l.Status == LeadPipeline.Lost))
                throw new BusinessRuleException("Reopen the lead before completing this sale.");
        }

        deal.Status = status;
        await db.SaveChangesAsync();
        await db.Entry(deal).ReloadAsync();
        return deal;
    }

    public async Task<Deal?> SetCommissionPaidAsync(Guid orgId, Guid id, bool paid)
    {
        if (await LockedAsync(orgId, id) is not { } deal) return null;
        if (deal.Status != "completed" || deal.BrokerCommission is not > 0)
            throw new BusinessRuleException("There is no broker commission on this deal.");
        deal.CommissionPaid = paid;
        await db.SaveChangesAsync();
        return deal;
    }
}
