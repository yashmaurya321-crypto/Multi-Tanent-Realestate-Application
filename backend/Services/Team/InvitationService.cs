using backend.Auth;
using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class InvitationService(AppDbContext db) : IInvitationService
{
    public Task<List<InvitationDto>> ListPendingAsync(Guid orgId) => db.Database.SqlQuery<InvitationDto>(
        $"""
         select id as "Id", email as "Email", role as "Role", expires_at as "ExpiresAt"
         from public.invitations where organization_id = {orgId} and accepted_at is null
         """).ToListAsync();

    public async Task<InviteResult> InviteAsync(Guid orgId, InviteRequest request, OrgAccess actor)
    {
        if (!Permissions.CanManage(actor.Role, request.Role)) return new(InviteError.Forbidden);

        var email = request.Email.Trim().ToLowerInvariant();
        var existing = await (
            from m in db.Members
            join p in db.Profiles on m.UserId equals p.Id
            where m.TenantId == actor.TenantId && (m.OrganizationId == null || m.OrganizationId == orgId)
                && p.Email != null && p.Email.ToLower() == email
            select (bool?)m.IsActive).FirstOrDefaultAsync();
        if (existing is { } active)
            return new(active ? InviteError.AlreadyMember : InviteError.Deactivated);

        await db.Database.ExecuteSqlAsync(
            $"""
             delete from public.invitations where organization_id = {orgId} and email = {email}
               and accepted_at is null and expires_at <= now()
             """);
        var id = (await db.Database.SqlQuery<Guid>(
            $"""
             insert into public.invitations (tenant_id, organization_id, email, role, commission_pct)
             values ({actor.TenantId}, {orgId}, {email}, {request.Role}, {request.CommissionPct})
             returning id as "Value"
             """).ToListAsync()).Single();
        return new(InviteError.None, id);
    }

    public async Task<bool> RevokeAsync(Guid orgId, Guid id) =>
        await db.Database.ExecuteSqlAsync(
            $"delete from public.invitations where id = {id} and organization_id = {orgId}") != 0;
}
