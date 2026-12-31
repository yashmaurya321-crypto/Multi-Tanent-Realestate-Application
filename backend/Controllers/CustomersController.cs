using backend.Auth;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Route("api/orgs/{orgId:guid}/customers"), Resource(Resource.Customers)]
public class CustomersController(ICrudService<Customer> crud, ICustomerService customers)
    : OrgCrudController<Customer>(crud)
{
    [HttpGet("search"), OrgAccess]
    public async Task<IActionResult> Search(Guid orgId, string? q, int page = 1, int pageSize = 20) =>
        Ok(await customers.SearchAsync(orgId, q, page, pageSize));

    [HttpGet("{id:guid}/interactions"), OrgAccess]
    public async Task<IActionResult> History(Guid orgId, Guid id) =>
        await customers.GetHistoryAsync(orgId, id) is { } history ? Ok(history) : NotFound();
}
