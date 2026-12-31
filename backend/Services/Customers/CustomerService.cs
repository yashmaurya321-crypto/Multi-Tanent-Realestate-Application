using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class CustomerService(AppDbContext db) : ICustomerService
{
    public async Task<PagedResult<Customer>> SearchAsync(Guid orgId, string? q, int page, int pageSize)
    {
        var query = db.Customers.Where(c => c.OrganizationId == orgId).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var like = SearchText.Like(q);
            query = query.Where(c => EF.Functions.ILike(c.Name, like)
                || EF.Functions.ILike(c.Phone, like)
                || EF.Functions.ILike(c.Email!, like)
                || EF.Functions.ILike(c.Preferences!, like));
        }

        var total = await query.CountAsync();
        pageSize = Math.Clamp(pageSize, 1, 100);
        page = Math.Clamp(page, 1, 10_000);
        var items = await query.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new(items, total, page, pageSize);
    }

    public async Task<List<Interaction>?> GetHistoryAsync(Guid orgId, Guid customerId)
    {
        if (!await db.Customers.AnyAsync(c => c.OrganizationId == orgId && c.Id == customerId)) return null;
        return await db.Interactions.AsNoTracking()
            .Where(i => i.OrganizationId == orgId && i.CustomerId == customerId)
            .OrderByDescending(i => i.CreatedAt).Take(100).ToListAsync();
    }
}
