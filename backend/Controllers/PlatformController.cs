using backend.Auth;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/platform/agencies")]
public class PlatformController(IPlatformService platform) : ControllerBase
{
    [HttpGet, SaasAdmin]
    public async Task<IActionResult> List(int skip = 0, int take = 50) =>
        Ok(await platform.ListAgenciesAsync(skip, take));

    [HttpPut("{tenantId:guid}/suspension"), SaasAdmin]
    public async Task<IActionResult> Suspend(Guid tenantId, SuspensionRequest request) =>
        await platform.SetSuspensionAsync(tenantId, request.Suspended == true) ? NoContent() : NotFound();
}
