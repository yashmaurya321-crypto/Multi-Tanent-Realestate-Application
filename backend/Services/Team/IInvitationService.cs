using backend.Auth;
using backend.Dtos;

namespace backend.Services;

public enum InviteError { None, Forbidden, AlreadyMember, Deactivated }

public record InviteResult(InviteError Error, Guid Id = default);

public interface IInvitationService
{
    Task<List<InvitationDto>> ListPendingAsync(Guid orgId);
    Task<InviteResult> InviteAsync(Guid orgId, InviteRequest request, OrgAccess actor);

    Task<bool> RevokeAsync(Guid orgId, Guid id);
}
