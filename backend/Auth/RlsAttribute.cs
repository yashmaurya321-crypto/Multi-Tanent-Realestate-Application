using System.Security.Claims;
using System.Text.Json;
using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend.Auth;

public record OrgAccess(Guid TenantId, Guid MemberId, string Role);

[AttributeUsage(AttributeTargets.Method)]
public class RlsAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        if (http.User.UserId() is not { } userId)
        {
            context.Result = Fail(403, "Only registered users can do this.");
            return;
        }

        var db = http.RequestServices.GetRequiredService<AppDbContext>();
        var ct = http.RequestAborted;
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var claims = JsonSerializer.Serialize(new { sub = userId, role = "authenticated" });
        await db.Database.ExecuteSqlAsync($"select set_config('request.jwt.claims', {claims}, true)", ct);
        await db.Database.ExecuteSqlRawAsync("set local role authenticated", ct);

        if (await CheckAsync(context, db, ct) is { } denied)
        {
            context.Result = denied;
            return;
        }

        var executed = await next();
        if (executed.Exception is { } error)
        {
            if (Map(error) is not { } mapped) return;
            executed.Result = mapped;
            executed.ExceptionHandled = true;
            return;
        }

        if (executed.Result is not ObjectResult { StatusCode: >= 400 } and not StatusCodeResult { StatusCode: >= 400 })
            await tx.CommitAsync(ct);
    }

    protected virtual Task<IActionResult?> CheckAsync(
        ActionExecutingContext context, AppDbContext db, CancellationToken ct) =>
        Task.FromResult<IActionResult?>(null);

    protected static ObjectResult Fail(int status, string title) =>
        new(new ProblemDetails { Status = status, Title = title }) { StatusCode = status };

    private static ObjectResult? Map(Exception e)
    {
        if (e is BusinessRuleException rule) return Fail(rule.Status, rule.Message);
        if (e is DbUpdateConcurrencyException) return Fail(403, "You are not allowed to change this record.");
        var postgres = e as PostgresException ?? e.InnerException as PostgresException;
        return postgres?.SqlState switch
        {
            "PL001" => Fail(402, postgres.MessageText),
            "42501" => Fail(403, "You are not allowed to do this."),
            "23505" => Fail(409, "This conflicts with an existing record."),
            "P0002" => Fail(404, "Not found."),
            "23502" or "23503" or "23514" or "22003" or "P0001" =>
                Fail(400, "The data is invalid or refers to a record that cannot be used."),
            _ => null
        };
    }
}

[AttributeUsage(AttributeTargets.Class)]
public class ResourceAttribute(Resource resource) : Attribute
{
    public Resource Resource { get; } = resource;
}

public enum PlanFeature { None, Reports, BrokerCommissions }

public class OrgAccessAttribute(Act act = Act.Read) : RlsAttribute
{
    public const string Key = "org-access";

    public bool NeedsPermission { get; init; } = true;

    public bool NeedsSubscription { get; init; } = true;

    public PlanFeature Feature { get; init; }

    protected override async Task<IActionResult?> CheckAsync(
        ActionExecutingContext context, AppDbContext db, CancellationToken ct)
    {
        if (!Guid.TryParse(context.RouteData.Values["orgId"]?.ToString(), out var orgId))
            return Fail(404, "Not found.");

        var access = (await db.Database.SqlQuery<OrgAccess>(
            $"""
             select tenant_id as "TenantId", id as "MemberId", role as "Role"
             from private.me({orgId}) where id is not null
             """).ToListAsync(ct)).SingleOrDefault();

        if (access is null) return Fail(404, "Not found.");

        var resource = context.Controller.GetType()
            .GetCustomAttributes(typeof(ResourceAttribute), true).Cast<ResourceAttribute>()
            .SingleOrDefault()?.Resource;

        if (NeedsPermission && (resource is null || !Permissions.Allows(access.Role, resource.Value, act)))
            return Fail(403, "Your role does not allow this.");

        if (act != Act.Read && NeedsSubscription && !(await db.Database.SqlQuery<bool>(
                $"""select private.is_paid({orgId}) as "Value" """).ToListAsync(ct)).Single())
            return Fail(402, "Your subscription has expired. The workspace is read-only.");

        if (Feature != PlanFeature.None)
        {
            var reports = Feature == PlanFeature.Reports;
            var included = (await db.Database.SqlQuery<bool>(
                $"""
                 select case when {reports} then (private.plan_of({access.TenantId})).reports
                             else (private.plan_of({access.TenantId})).broker_commissions end as "Value"
                 """).ToListAsync(ct)).Single();
            if (!included)
                return Fail(402, reports
                    ? "Reports and analytics are part of the Growth plan."
                    : "Broker commissions are part of the Growth plan.");
        }

        context.HttpContext.Items[Key] = access;
        return null;
    }
}

public class SaasAdminAttribute : RlsAttribute
{
    protected override async Task<IActionResult?> CheckAsync(
        ActionExecutingContext context, AppDbContext db, CancellationToken ct) =>
        (await db.Database.SqlQuery<bool>($"""select private.is_saas_admin() as "Value" """)
            .ToListAsync(ct)).Single()
            ? null : Fail(403, "SaaS administrators only.");
}

public static class UserExtensions
{
    public static Guid? UserId(this ClaimsPrincipal user) =>
        user.FindFirst("role")?.Value == "authenticated"
        && !string.Equals(user.FindFirst("is_anonymous")?.Value, "true", StringComparison.OrdinalIgnoreCase)
        && Guid.TryParse(user.FindFirst("sub")?.Value, out var id) ? id : null;

    public static OrgAccess Access(this HttpContext http) => (OrgAccess)http.Items[OrgAccessAttribute.Key]!;
}
