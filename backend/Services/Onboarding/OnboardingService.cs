using System.Text.Json;
using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace backend.Services;

public class OnboardingService(AppDbContext db) : IOnboardingService
{
    public async Task<OnboardingStatusResponse?> GetStatusAsync(Guid userId, CancellationToken ct)
    {
        if (!await IsRegisteredAsync(userId, ct)) return null;

        var membership = await db.Members.AsNoTracking()
            .Where(m => m.UserId == userId && (m.IsActive || m.Role == "owner"))
            .OrderByDescending(m => m.IsActive).ThenBy(m => m.OrganizationId)
            .Select(m => new MembershipDto(m.TenantId, m.OrganizationId, m.Role, m.IsActive))
            .FirstOrDefaultAsync(ct);
        if (membership is { OrganizationId: null })
           {
               var orgId = await db.Organizations
                   .Where(o => o.TenantId == membership.TenantId)
                   .OrderBy(o => o.CreatedAt)
                   .Select(o => (Guid?)o.Id)
                   .FirstOrDefaultAsync(ct);

                 membership = membership with { OrganizationId = orgId };
           }
        return new OnboardingStatusResponse(membership is null, membership);
    }

    public async Task<CreateAgencyResult> CreateAgencyAsync(
        Guid userId, CreateAgencyRequest request, CancellationToken ct)
    {
        if (!await IsRegisteredAsync(userId, ct))
            return new(CreateAgencyError.NotRegistered);

        try
        {
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var claims = JsonSerializer.Serialize(new { sub = userId, role = "authenticated" });
            await db.Database.ExecuteSqlAsync(
                $"select set_config('request.jwt.claims', {claims}, true)", ct);

            var city = Clean(request.City);
            var phone = Clean(request.Phone);
            var tenantId = (await db.Database.SqlQuery<Guid>(
                $"""
                 select public.create_agency({request.AgencyName}, {request.OrganizationName},
                                             {city}::text, {phone}::text) as "Value"
                 """).ToListAsync(ct)).Single();

            var organizationId = await db.Organizations
                .Where(o => o.TenantId == tenantId).Select(o => o.Id).SingleAsync(ct);

            await tx.CommitAsync(ct);
            return new(CreateAgencyError.None, new(tenantId, organizationId));
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return new(CreateAgencyError.AlreadyMember);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.CheckViolation)
        {
            return new(CreateAgencyError.InvalidName);
        }
    }

    private Task<bool> IsRegisteredAsync(Guid userId, CancellationToken ct) =>
        db.Profiles.AnyAsync(p => p.Id == userId, ct);

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
