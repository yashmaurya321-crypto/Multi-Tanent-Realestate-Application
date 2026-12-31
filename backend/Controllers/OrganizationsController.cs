using System.ComponentModel.DataAnnotations;
using backend.Auth;
using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

public record CreateOrganizationRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Name,
    [StringLength(100)] string? City,
    [StringLength(20)] string? Phone);

[ApiController]
[Route("api/orgs/{orgId:guid}/organizations")]
[Resource(Resource.Agency)]
public class OrganizationsController(AppDbContext db) : ControllerBase
{
    [HttpGet, OrgAccess(NeedsPermission = false)]
    public async Task<IActionResult> List(Guid orgId)
    {
        var userId = User.UserId();
        return Ok(await (
            from o in db.Organizations
            join m in db.Members on o.TenantId equals m.TenantId
            where m.UserId == userId && m.IsActive && (m.OrganizationId == null || m.OrganizationId == o.Id)
            orderby o.CreatedAt
            select new { o.Id, o.TenantId, o.Name, o.City, o.Phone, m.Role })
            .ToListAsync(HttpContext.RequestAborted));
    }

    [HttpPost, OrgAccess(Act.Write)]
    public async Task<IActionResult> Create(Guid orgId, CreateOrganizationRequest request)
    {
        var city = string.IsNullOrWhiteSpace(request.City) ? null : request.City.Trim();
        var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        var id = (await db.Database.SqlQuery<Guid>(
            $"""
             select public.create_organization({orgId}, {request.Name},
                                               {city}::text, {phone}::text) as "Value"
             """).ToListAsync(HttpContext.RequestAborted)).Single();
        return StatusCode(StatusCodes.Status201Created, new { id });
    }
}
