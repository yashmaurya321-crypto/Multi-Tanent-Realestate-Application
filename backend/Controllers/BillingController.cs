using System.Security.Cryptography;
using System.Text.Json;
using backend.Auth;
using backend.Dtos;
using backend.Services.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/orgs/{orgId:guid}/billing"), Resource(Resource.Billing)]
public class BillingController(IBillingService billing) : ControllerBase
{
    private Guid TenantId => HttpContext.Access().TenantId;

    [HttpGet, OrgAccess]
    public async Task<IActionResult> Overview(Guid orgId) => Ok(await billing.OverviewAsync(TenantId));

    [HttpPost("checkout"), OrgAccess(Act.Write, NeedsSubscription = false)]
    public async Task<IActionResult> Checkout(Guid orgId, CheckoutRequest request) =>
        Ok(await billing.CheckoutAsync(TenantId, request));

    [HttpPost("verify"), OrgAccess(Act.Write, NeedsSubscription = false)]
    public async Task<IActionResult> Verify(Guid orgId, VerifyPaymentRequest request)
    {
        await billing.VerifyAsync(TenantId, request);
        return NoContent();
    }

    [HttpPost("cancel"), OrgAccess(Act.Write, NeedsSubscription = false)]
    public async Task<IActionResult> Cancel(Guid orgId)
    {
        await billing.CancelAsync(TenantId);
        return NoContent();
    }
}

[ApiController, AllowAnonymous]
[Route("api/webhooks/razorpay")]
public class RazorpayWebhookController(IBillingService billing, IRazorpayClient razorpay) : ControllerBase
{
    [HttpPost, RequestSizeLimit(256_000)]
    public async Task<IActionResult> Receive()
    {
        using var buffer = new MemoryStream();
        await Request.Body.CopyToAsync(buffer);
        var body = buffer.ToArray();
        if (!razorpay.IsWebhookSignatureValid(body, Request.Headers["X-Razorpay-Signature"].ToString()))
            return Unauthorized();

        var eventId = Request.Headers["x-razorpay-event-id"].ToString();
        if (eventId.Length == 0) eventId = Convert.ToHexString(SHA256.HashData(body));

        using var json = JsonDocument.Parse(body);
        await billing.WebhookAsync(eventId, json.RootElement);
        return Ok();
    }
}
