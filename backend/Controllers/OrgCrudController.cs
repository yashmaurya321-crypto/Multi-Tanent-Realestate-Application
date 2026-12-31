using backend.Auth;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
public abstract class OrgCrudController<T>(ICrudService<T> service) : ControllerBase where T : OrgEntity
{
    [HttpGet, OrgAccess]
    public async Task<IActionResult> List(Guid orgId, int skip = 0, int take = 50) =>
        Ok(await service.ListAsync(orgId, skip, take, HttpContext.RequestAborted));

    [HttpGet("{id:guid}"), OrgAccess]
    public async Task<IActionResult> Get(Guid orgId, Guid id) =>
        await service.GetAsync(orgId, id) is { } row ? Ok(row) : NotFound();

    [HttpPost, OrgAccess(Act.Write)]
    public async Task<IActionResult> Create(Guid orgId, T body)
    {
        await service.CreateAsync(orgId, body, HttpContext.Access());
        return CreatedAtAction(nameof(Get), new { orgId, id = body.Id }, body);
    }

    [HttpPut("{id:guid}"), OrgAccess(Act.Write)]
    public async Task<IActionResult> Update(Guid orgId, Guid id, T body) =>
        await service.UpdateAsync(orgId, id, body) is { } row ? Ok(row) : NotFound();

    [HttpDelete("{id:guid}"), OrgAccess(Act.Delete)]
    public async Task<IActionResult> Delete(Guid orgId, Guid id) =>
        await service.DeleteAsync(orgId, id) ? NoContent() : NotFound();
}
