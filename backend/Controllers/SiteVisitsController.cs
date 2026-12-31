using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Route("api/orgs/{orgId:guid}/site-visits"), Resource(Resource.Visits)]
public class SiteVisitsController(
    ICrudService<SiteVisit> crud, ISiteVisitQueryService queries, ISiteVisitStatusService statuses)
    : OrgCrudController<SiteVisit>(crud)
{
    [HttpGet("search"), OrgAccess]
    public async Task<IActionResult> Search(Guid orgId, [FromQuery] VisitFilter filter) =>
        Ok(await queries.SearchAsync(orgId, filter));

    [HttpGet("reminders"), OrgAccess]
    public async Task<IActionResult> Reminders(Guid orgId) => Ok(await queries.RemindersAsync(orgId));

    [HttpPatch("{id:guid}/status"), OrgAccess(Act.Write)]
    public async Task<IActionResult> ChangeStatus(Guid orgId, Guid id, VisitStatusRequest request) =>
        await statuses.ChangeAsync(orgId, id, request.Status, request.Feedback) is { } visit
            ? Ok(visit) : NotFound();
}
