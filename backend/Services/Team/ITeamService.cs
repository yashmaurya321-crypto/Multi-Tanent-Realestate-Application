using backend.Auth;
using backend.Dtos;

namespace backend.Services;

public enum UpdateMemberError { None, NotFound, Forbidden }

public interface ITeamService
{
    Task<List<TeamMemberDto>> ListAsync(Guid orgId, OrgAccess actor);
    Task<UpdateMemberError> UpdateAsync(Guid orgId, Guid memberId, UpdateMemberRequest request, OrgAccess actor);
}
