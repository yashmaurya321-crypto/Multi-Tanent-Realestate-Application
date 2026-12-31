using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Route("api/orgs/{orgId:guid}/interactions"), Resource(Resource.Customers)]
public class InteractionsController(ICrudService<Interaction> service) : OrgCrudController<Interaction>(service);

[Route("api/orgs/{orgId:guid}/deals"), Resource(Resource.Deals)]
public class DealsController(ICrudService<Deal> crud, IDealQueryService queries, IDealStatusService statuses)
    : OrgCrudController<Deal>(crud)
{
    [HttpGet("search"), OrgAccess]
    public async Task<IActionResult> Search(Guid orgId, [FromQuery] DealFilter filter) =>
        Ok(await queries.SearchAsync(orgId, filter));

    [HttpGet("commissions"), OrgAccess(Feature = PlanFeature.BrokerCommissions)]
    public async Task<IActionResult> Commissions(Guid orgId, DateTimeOffset? from, DateTimeOffset? to) =>
        Ok(await queries.CommissionsAsync(orgId, from, to));

    [HttpPatch("{id:guid}/status"), OrgAccess(Act.Write)]
    public async Task<IActionResult> ChangeStatus(Guid orgId, Guid id, DealStatusRequest request) =>
        await statuses.ChangeAsync(orgId, id, request.Status) is { } deal ? Ok(deal) : NotFound();

    [HttpPatch("{id:guid}/commission"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Commission(Guid orgId, Guid id, CommissionPaidRequest request) =>
        await statuses.SetCommissionPaidAsync(orgId, id, request.Paid) is { } deal ? Ok(deal) : NotFound();
}

[Route("api/orgs/{orgId:guid}/deal-payments"), Resource(Resource.Payments)]
public class DealPaymentsController(ICrudService<DealPayment> crud, IDealQueryService queries)
    : OrgCrudController<DealPayment>(crud)
{
    [HttpGet("by-deal/{dealId:guid}"), OrgAccess]
    public async Task<IActionResult> ByDeal(Guid orgId, Guid dealId) =>
        Ok(await queries.PaymentsAsync(orgId, dealId));
}
