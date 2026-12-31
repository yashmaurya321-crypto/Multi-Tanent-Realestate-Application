using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/onboarding")]
public class OnboardingController(IOnboardingService onboarding) : ControllerBase
{
    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken ct)
    {
        if (SignedInUserId() is not { } userId) return NotRegistered();

        var status = await onboarding.GetStatusAsync(userId, ct);
        return status is null ? NotRegistered() : Ok(status);
    }

    [HttpPost("agency")]
    public async Task<IActionResult> CreateAgency(CreateAgencyRequest request, CancellationToken ct)
    {
        if (SignedInUserId() is not { } userId) return NotRegistered();

        var result = await onboarding.CreateAgencyAsync(userId, request, ct);
        return result.Error switch
        {
            CreateAgencyError.None => StatusCode(StatusCodes.Status201Created, result.Agency),
            CreateAgencyError.NotRegistered => NotRegistered(),
            CreateAgencyError.AlreadyMember => Problem("You already own an agency.", statusCode: 409),
            CreateAgencyError.InvalidName => Problem("Names must be 2 to 120 characters.", statusCode: 400),
            _ => Problem(statusCode: 500)
        };
    }

    private Guid? SignedInUserId() =>
        User.FindFirst("role")?.Value == "authenticated"
        && !string.Equals(User.FindFirst("is_anonymous")?.Value, "true", StringComparison.OrdinalIgnoreCase)
        && Guid.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : null;

    private ObjectResult NotRegistered() =>
        Problem("Only registered users can do this.", statusCode: 403);
}
