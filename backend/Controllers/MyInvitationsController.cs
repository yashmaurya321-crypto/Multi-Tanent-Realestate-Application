using backend.Auth;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/invitations")]
public class MyInvitationsController(IMyInvitationService invitations) : ControllerBase
{
    [HttpGet("mine"), Rls]
    public async Task<IActionResult> Mine() => Ok(await invitations.ListAsync());

    [HttpPost("{id:guid}/accept"), Rls]
    public async Task<IActionResult> Accept(Guid id)
    {
        await invitations.AcceptAsync(id);
        return NoContent();
    }
}
