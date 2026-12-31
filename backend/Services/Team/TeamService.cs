using backend.Auth;
using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TeamService(AppDbContext db) : ITeamService
{
    public Task<List<TeamMemberDto>> ListAsync(Guid orgId, OrgAccess actor) => (
        from m in db.Members
        join p in db.Profiles on m.UserId equals p.Id
        where m.TenantId == actor.TenantId && (m.OrganizationId == null || m.OrganizationId == orgId)
        orderby p.FullName
        select new TeamMemberDto(m.Id, m.UserId, p.FullName, p.Email, m.Role, m.CommissionPct, m.IsActive))
        .ToListAsync();

    public async Task<UpdateMemberError> UpdateAsync(
        Guid orgId, Guid memberId, UpdateMemberRequest request, OrgAccess actor)
    {
        var member = await db.Members.FirstOrDefaultAsync(m => m.Id == memberId
            && m.TenantId == actor.TenantId && (m.OrganizationId == null || m.OrganizationId == orgId));
        if (member is null) return UpdateMemberError.NotFound;

        if (member.Id == actor.MemberId
            || !Permissions.CanManage(actor.Role, member.Role)
            || !Permissions.CanManage(actor.Role, request.Role ?? member.Role))
            return UpdateMemberError.Forbidden;

        member.Role = request.Role ?? member.Role;
        member.IsActive = request.IsActive ?? member.IsActive;
        member.CommissionPct = request.CommissionPct ?? member.CommissionPct;
        await db.SaveChangesAsync();
        return UpdateMemberError.None;
    }
}
