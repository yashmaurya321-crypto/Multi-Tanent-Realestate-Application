using System.Text.Json;
using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Billing;

public interface IBillingService
{
    Task<BillingDto> OverviewAsync(Guid tenantId);
    Task<CheckoutDto> CheckoutAsync(Guid tenantId, CheckoutRequest request);
    Task VerifyAsync(Guid tenantId, VerifyPaymentRequest request);
    Task CancelAsync(Guid tenantId);
    Task WebhookAsync(string eventId, JsonElement body);
}

public class BillingService(IServiceScopeFactory scopes, IRazorpayClient razorpay, ILogger<BillingService> log)
    : IBillingService
{
    private async Task<T> LockedAsync<T>(Guid tenantId, Func<AppDbContext, Tenant, Task<T>> work)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.LockAsync($"billing:{tenantId}");
        var tenant = await db.Tenants.SingleAsync(t => t.Id == tenantId);
        var result = await work(db, tenant);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return result;
    }

    private async Task CatchUpAsync(Guid tenantId)
    {
        try
        {
            await LockedAsync(tenantId, async (db, tenant) =>
            {
                if (tenant.PendingSubscriptionId is { } pending) await SyncAsync(db, tenant, pending);
                if (tenant.RazorpaySubscriptionId is { } id
                    && tenant.SubscriptionStatus is not ("cancelled" or "completed" or "expired")
                    && (!(tenant.CurrentPeriodEnd > DateTimeOffset.UtcNow)
                        || !await db.BillingPayments.AnyAsync(p => p.TenantId == tenantId)))
                    await SyncAsync(db, tenant, id);
                return true;
            });
        }
        catch (Exception e) when (e is BusinessRuleException or HttpRequestException or TaskCanceledException)
        {
            log.LogWarning(e, "Could not refresh billing of tenant {TenantId} from Razorpay", tenantId);
        }
    }

    private async Task<RazorpaySubscription> SyncAsync(AppDbContext db, Tenant tenant, string subscriptionId)
    {
        var sub = await razorpay.GetAsync(subscriptionId);
        await ApplyAsync(tenant, sub);
        if (sub.Status != "created")
            foreach (var payment in await razorpay.InvoicePaymentsAsync(subscriptionId))
                await RecordAsync(db, tenant.Id, payment);
        return sub;
    }

    private static Task RecordAsync(AppDbContext db, Guid tenantId, RazorpayPayment p) =>
        db.Database.ExecuteSqlAsync(
            $"""
             insert into public.billing_payments (razorpay_payment_id, tenant_id, amount_paise, status, paid_at)
             values ({p.Id}, {tenantId}, {p.AmountPaise}, {p.Status}, {p.PaidAt})
             on conflict (razorpay_payment_id) do update set status = excluded.status
             where billing_payments.status = 'authorized'
             """);

    public async Task<BillingDto> OverviewAsync(Guid tenantId)
    {
        await CatchUpAsync(tenantId);
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var t = await db.Tenants.AsNoTracking().SingleAsync(x => x.Id == tenantId);
        var plans = await db.Plans.AsNoTracking().OrderBy(p => p.MonthlyPaise == null).ThenBy(p => p.MonthlyPaise)
            .ToListAsync();
        var current = (await db.Database.SqlQuery<string>(
            $"""select (private.plan_of({tenantId})).code as "Value" """).ToListAsync()).Single();
        var payments = await db.BillingPayments.AsNoTracking().Where(p => p.TenantId == tenantId)
            .OrderByDescending(p => p.PaidAt).Take(24)
            .Select(p => new BillingPaymentDto(p.RazorpayPaymentId, p.AmountPaise, p.Status, p.PaidAt))
            .ToListAsync();
        var (users, listings, organizations) = await UsageAsync(db, tenantId);
        return new BillingDto(current, t.PlanCode, t.BillingCycle, t.SubscriptionStatus, t.TrialEndsAt,
            t.CurrentPeriodEnd, t.CancelAtPeriodEnd, users, listings, organizations, plans, payments);
    }

    private static async Task<(int Users, int Listings, int Organizations)> UsageAsync(AppDbContext db, Guid tenantId) => (
        await db.Members.Where(m => m.TenantId == tenantId && m.IsActive)
            .Select(m => m.UserId).Distinct().CountAsync(),
        await (from p in db.Properties
               join o in db.Organizations on p.OrganizationId equals o.Id
               where o.TenantId == tenantId
               select p.Id).CountAsync(),
        await db.Organizations.CountAsync(o => o.TenantId == tenantId));

    public Task<CheckoutDto> CheckoutAsync(Guid tenantId, CheckoutRequest request) =>
        LockedAsync(tenantId, async (db, tenant) =>
        {
            var plan = await db.Plans.AsNoTracking().FirstOrDefaultAsync(p => p.Code == request.Plan);
            var yearly = request.Cycle == "yearly";
            if (plan is null || (yearly ? plan.YearlyPaise : plan.MonthlyPaise) is null)
                throw new BusinessRuleException("This plan cannot be bought online.");
            var planId = razorpay.PlanId(plan.Code, request.Cycle)
                ?? throw new BusinessRuleException("Online payments are not set up for this plan yet.", 503);

            var (users, listings, organizations) = await UsageAsync(db, tenantId);
            if (users > plan.MaxUsers || listings > plan.MaxListings || organizations > plan.MaxOrganizations)
                throw new BusinessRuleException(
                    $"You have {users} users, {listings} listings and {organizations} organizations, more than {plan.Name} allows.");

            if (tenant.PendingSubscriptionId is { } pendingId)
            {
                var pending = await SyncAsync(db, tenant, pendingId);
                if (tenant.PendingSubscriptionId == pendingId)
                {
                    if (!pending.IsTerminal) await razorpay.CancelAsync(pendingId, atCycleEnd: false);
                    tenant.PendingSubscriptionId = null;
                }
            }

            var now = DateTimeOffset.UtcNow;
            var current = tenant.RazorpaySubscriptionId is { } id ? await razorpay.GetAsync(id) : null;
            var samePlan = tenant.RazorpayPlanId == planId;
            var ending = tenant.CancelAtPeriodEnd || current?.Status == "cancelled";
            if (samePlan && !ending && current?.Status is "active" or "authenticated")
                throw new BusinessRuleException("You are already on this plan.", 409);

            DateTimeOffset? startAt = null;
            if (tenant.CurrentPeriodEnd > now)
            {
                if (samePlan && ending) startAt = tenant.CurrentPeriodEnd;
            }
            else if (tenant.TrialEndsAt > now.AddHours(1)) startAt = tenant.TrialEndsAt;

            var created = await razorpay.CreateAsync(planId, yearly ? 10 : 120, startAt, tenantId);
            tenant.PendingSubscriptionId = created.Id;
            return new CheckoutDto(razorpay.KeyId, created.Id, plan.Name, startAt);
        });

    public async Task VerifyAsync(Guid tenantId, VerifyPaymentRequest request)
    {
        var signed = razorpay.IsCheckoutSignatureValid(request.PaymentId, request.SubscriptionId, request.Signature);
        await LockedAsync(tenantId, async (db, tenant) =>
        {
            if (request.SubscriptionId != tenant.PendingSubscriptionId
                && request.SubscriptionId != tenant.RazorpaySubscriptionId)
                throw new BusinessRuleException("This payment does not belong to your agency.");

            var sub = await SyncAsync(db, tenant, request.SubscriptionId);
            if (signed) await RecordAsync(db, tenantId, await razorpay.GetPaymentAsync(request.PaymentId));
            else
            {
                log.LogWarning("Checkout signature mismatch for {SubscriptionId} (status {Status}): check that "
                    + "Razorpay:KeySecret belongs to Razorpay:KeyId", sub.Id, sub.Status);
                if (sub.Status is not ("active" or "authenticated"))
                    throw new BusinessRuleException("The payment could not be verified.");
            }
            return true;
        });
    }

    public Task CancelAsync(Guid tenantId) => LockedAsync(tenantId, async (_, tenant) =>
    {
        var current = tenant.RazorpaySubscriptionId is { } id ? await razorpay.GetAsync(id) : null;
        if (current is null || current.IsTerminal)
            throw new BusinessRuleException("There is no subscription to cancel.");

        if (tenant.PendingSubscriptionId is { } pending)
        {
            if (!(await razorpay.GetAsync(pending)).IsTerminal) await razorpay.CancelAsync(pending, atCycleEnd: false);
            tenant.PendingSubscriptionId = null;
        }

        var atCycleEnd = current.Status == "active";
        await razorpay.CancelAsync(current.Id, atCycleEnd);
        tenant.CancelAtPeriodEnd = true;
        if (!atCycleEnd) tenant.SubscriptionStatus = "cancelled";
        return true;
    });

    public async Task WebhookAsync(string eventId, JsonElement body)
    {
        var type = body.GetProperty("event").GetString() ?? "";
        if (!type.StartsWith("subscription.", StringComparison.Ordinal)) return;
        var payload = body.GetProperty("payload");
        var reported = RazorpaySubscription.From(payload.GetProperty("subscription").GetProperty("entity"));

        Guid tenantId;
        await using (var scope = scopes.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var found = await db.Tenants.Where(t => t.RazorpaySubscriptionId == reported.Id
                    || t.PendingSubscriptionId == reported.Id)
                .Select(t => (Guid?)t.Id).FirstOrDefaultAsync();
            if (found is not { } match) return;
            tenantId = match;
        }

        await LockedAsync(tenantId, async (db, tenant) =>
        {
            if (await db.Database.ExecuteSqlAsync(
                    $"insert into public.billing_events (event_id, type) values ({eventId}, {type}) on conflict do nothing") == 0)
                return false;

            var charged = type == "subscription.charged";
            await ApplyAsync(tenant, await razorpay.GetAsync(reported.Id), charged ? reported.CurrentEnd : null);

            if (charged && payload.TryGetProperty("payment", out var wrapper))
            {
                await RecordAsync(db, tenantId, RazorpayPayment.From(wrapper.GetProperty("entity")));
            }
            return true;
        });
    }

    private async Task ApplyAsync(Tenant tenant, RazorpaySubscription sub, DateTimeOffset? chargedUntil = null)
    {
        var isNew = tenant.PendingSubscriptionId == sub.Id;
        if (isNew)
        {
            var ready = sub.Status == "active"
                || (sub.Status == "authenticated" && sub.StartAt > DateTimeOffset.UtcNow);
            if (!ready) return;
            if (tenant.RazorpaySubscriptionId is { } oldId && oldId != sub.Id
                && !(await razorpay.GetAsync(oldId)).IsTerminal)
                await razorpay.CancelAsync(oldId, atCycleEnd: false);
            tenant.RazorpaySubscriptionId = sub.Id;
            tenant.PendingSubscriptionId = null;
            tenant.CancelAtPeriodEnd = false;
        }
        else if (tenant.RazorpaySubscriptionId != sub.Id) return;

        tenant.SubscriptionStatus = sub.Status;
        tenant.RazorpayCustomerId = sub.CustomerId ?? tenant.RazorpayCustomerId;
        if (razorpay.PlanFor(sub.PlanId) is { } plan)
        {
            tenant.RazorpayPlanId = sub.PlanId;
            tenant.PlanCode = plan.Code;
            tenant.BillingCycle = plan.Cycle;
        }

        var paidUntil = sub.Status == "active" ? sub.CurrentEnd : chargedUntil;
        if (paidUntil is { } end && (isNew || !(tenant.CurrentPeriodEnd >= end)))
            tenant.CurrentPeriodEnd = end;
    }
}
