using backend.Auth;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/orgs/{orgId:guid}")]
[Resource(Resource.Team)]
public class TeamController(ITeamService team, IInvitationService invitations) : ControllerBase
{
    [HttpGet("me"), OrgAccess(NeedsPermission = false)]
    public IActionResult Me(Guid orgId)
    {
        var a = HttpContext.Access();
        return Ok(new AccessResponse(a.TenantId, orgId, a.MemberId, a.Role, Permissions.For(a.Role)));
    }

    [HttpGet("team"), OrgAccess]
    public async Task<IActionResult> List(Guid orgId) =>
        Ok(await team.ListAsync(orgId, HttpContext.Access()));

    [HttpPatch("team/{memberId:guid}"), OrgAccess(Act.Write, NeedsSubscription = false)]
    public async Task<IActionResult> Update(Guid orgId, Guid memberId, UpdateMemberRequest request) =>
        await team.UpdateAsync(orgId, memberId, request, HttpContext.Access()) switch
        {
            UpdateMemberError.None => NoContent(),
            UpdateMemberError.NotFound => NotFound(),
            UpdateMemberError.Forbidden => Problem("You cannot make this change to this member.", statusCode: 403),
            _ => Problem(statusCode: 500)
        };

    [HttpGet("invitations"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Invitations(Guid orgId) =>
        Ok(await invitations.ListPendingAsync(orgId));

    [HttpPost("invitations"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Invite(Guid orgId, InviteRequest request)
    {
        var result = await invitations.InviteAsync(orgId, request, HttpContext.Access());
        return result.Error switch
        {
            InviteError.None => StatusCode(201, new { id = result.Id }),
            InviteError.Forbidden => Problem("You cannot invite someone with this role.", statusCode: 403),
            InviteError.AlreadyMember => Problem(statusCode: 409, title: "This person is already on your team."),
            InviteError.Deactivated => Problem(statusCode: 409,
                title: "This person was deactivated. Reactivate them from the member list."),
            _ => Problem(statusCode: 500)
        };
    }

    [HttpDelete("invitations/{id:guid}"), OrgAccess(Act.Write, NeedsSubscription = false)]
    public async Task<IActionResult> Revoke(Guid orgId, Guid id) =>
        await invitations.RevokeAsync(orgId, id) ? NoContent() : NotFound();
}
