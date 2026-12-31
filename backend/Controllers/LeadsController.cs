using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Route("api/orgs/{orgId:guid}/leads"), Resource(Resource.Leads)]
public class LeadsController(
    ICrudService<Lead> crud, ILeadQueryService queries, ILeadWorkflowService workflow,
    ILeadConversionService conversion) : OrgCrudController<Lead>(crud)
{
    [HttpGet("search"), OrgAccess]
    public async Task<IActionResult> Search(Guid orgId, [FromQuery] LeadFilter filter) =>
        Ok(await queries.SearchAsync(orgId, filter));

    [HttpGet("summary"), OrgAccess]
    public async Task<IActionResult> Summary(Guid orgId) => Ok(await queries.SummaryAsync(orgId));

    [HttpPatch("{id:guid}/status"), OrgAccess(Act.Write)]
    public async Task<IActionResult> ChangeStatus(Guid orgId, Guid id, ChangeLeadStatusRequest request) =>
        await workflow.ChangeStatusAsync(orgId, id, request.Status) is { } lead ? Ok(lead) : NotFound();

    [HttpPatch("{id:guid}/assignee"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Assign(Guid orgId, Guid id, AssignLeadRequest request) =>
        await workflow.AssignAsync(orgId, id, request.BrokerId, HttpContext.Access()) is { } lead
            ? Ok(lead) : NotFound();

    [HttpPost("{id:guid}/convert"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Convert(Guid orgId, Guid id) =>
        await conversion.ConvertAsync(orgId, id) is { } result ? Ok(result) : NotFound();
}

[ApiController]
[Route("api/orgs/{orgId:guid}/brokers"), Resource(Resource.Leads)]
public class BrokersController(IBrokerDirectory brokers) : ControllerBase
{
    [HttpGet, OrgAccess]
    public async Task<IActionResult> List(Guid orgId) => Ok(await brokers.ListAsync(orgId));
}
