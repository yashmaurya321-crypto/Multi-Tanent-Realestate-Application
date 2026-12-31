using backend.Auth;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class DealService(AppDbContext db, IBrokerDirectory brokers) : CrudService<Deal>(db)
{
    private readonly AppDbContext _db = db;

    protected override IReadOnlyCollection<string> ReadOnlyOnUpdate =>
        [nameof(Deal.LeadId), nameof(Deal.PropertyId), nameof(Deal.Status), nameof(Deal.CommissionPaid)];

    protected override void Prepare(Deal deal, OrgAccess access)
    {
        deal.Status = "negotiation";
        deal.CommissionPaid = false;
    }

    private static void EnsureMoney(Deal d)
    {
        if (d.Amount is <= 0 or > 999_999_999_999m)
            throw new BusinessRuleException("Enter a deal amount above zero.");
        if (d.AgencyCommission < 0 || d.AgencyCommission > d.Amount)
            throw new BusinessRuleException("Agency commission must be between zero and the deal amount.");
    }

    protected override async Task ValidateCreateAsync(Guid orgId, Deal deal, OrgAccess access)
    {
        EnsureMoney(deal);
        await _db.LockAsync($"deal-open:{deal.LeadId}");

        var lead = await _db.Leads.FirstOrDefaultAsync(l => l.OrganizationId == orgId && l.Id == deal.LeadId)
            ?? throw new BusinessRuleException("Lead not found.");
        if (!LeadPipeline.IsOpen(lead.Status))
            throw new BusinessRuleException("This lead is closed. Reopen it before starting a negotiation.");
        if (!await _db.Properties.AnyAsync(p => p.OrganizationId == orgId && p.Id == deal.PropertyId
                && (p.Status == "available" || p.Status == "on_hold")))
            throw new BusinessRuleException("Choose a property that is available or on hold.");
        if (await _db.Deals.AnyAsync(d => d.OrganizationId == orgId && d.LeadId == deal.LeadId
                && d.PropertyId == deal.PropertyId && d.Status == "negotiation"))
            throw new BusinessRuleException("This lead is already negotiating for that property.", 409);

        if (deal.AssignedTo is { } chosen)
            await brokers.EnsureActiveBrokerAsync(orgId, chosen);
        else if (lead.AssignedTo is { } owner && await brokers.IsActiveBrokerAsync(orgId, owner))
            deal.AssignedTo = owner;

        lead.Status = LeadPipeline.Negotiation;
    }

    protected override async Task ValidateUpdateAsync(Guid orgId, Deal current, Deal changes)
    {
        await _db.LockAsync($"deal:{current.Id}");
        await _db.Entry(current).ReloadAsync();
        if (current.Status != "negotiation")
            throw new BusinessRuleException("Only a deal in negotiation can be changed.");
        EnsureMoney(changes);
        if (changes.AssignedTo != current.AssignedTo && changes.AssignedTo is { } broker)
            await brokers.EnsureActiveBrokerAsync(orgId, broker);
        var received = await _db.DealPayments.Where(p => p.DealId == current.Id).SumAsync(p => p.Amount);
        if (changes.Amount < received)
            throw new BusinessRuleException("The amount cannot be less than the payments already received.");
    }

    protected override Task ValidateDeleteAsync(Deal row) =>
        row.Status == "completed"
            ? throw new BusinessRuleException("A completed sale is part of your records and cannot be deleted.")
            : Task.CompletedTask;
}

public class DealPaymentService(AppDbContext db) : CrudService<DealPayment>(db)
{
    private readonly AppDbContext _db = db;

    protected override void Prepare(DealPayment payment, OrgAccess access)
    {
        payment.PaidAt = payment.PaidAt == default ? DateTimeOffset.UtcNow : payment.PaidAt.ToUniversalTime();
    }

    protected override async Task ValidateCreateAsync(Guid orgId, DealPayment payment, OrgAccess access)
    {
        if (payment.Amount <= 0) throw new BusinessRuleException("Enter an amount above zero.");
        if (payment.Method?.Length > 50) throw new BusinessRuleException("Payment method is too long.");
        await _db.LockAsync($"deal:{payment.DealId}");
        var deal = await _db.Deals.FirstOrDefaultAsync(d => d.OrganizationId == orgId && d.Id == payment.DealId)
            ?? throw new BusinessRuleException("Deal not found.");
        if (deal.Status == "cancelled") throw new BusinessRuleException("This deal was cancelled.");
        var received = await _db.DealPayments.Where(p => p.DealId == deal.Id).SumAsync(p => p.Amount);
        if (received + payment.Amount > deal.Amount)
            throw new BusinessRuleException("This is more than the balance due on the deal.");
    }

    protected override Task ValidateUpdateAsync(Guid orgId, DealPayment current, DealPayment changes) =>
        throw new BusinessRuleException("Delete the payment and record it again.");
}
