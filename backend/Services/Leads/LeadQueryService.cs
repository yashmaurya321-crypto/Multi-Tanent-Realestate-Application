using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public interface ILeadQueryService
{
    Task<PagedResult<LeadDto>> SearchAsync(Guid orgId, LeadFilter filter);
    Task<LeadSummaryDto> SummaryAsync(Guid orgId);
}

public class LeadQueryService(AppDbContext db) : ILeadQueryService
{
    private IQueryable<Lead> InOrg(Guid orgId) => db.Leads.AsNoTracking().Where(l => l.OrganizationId == orgId);

    public async Task<PagedResult<LeadDto>> SearchAsync(Guid orgId, LeadFilter f)
    {
        var query = InOrg(orgId);
        if (!string.IsNullOrWhiteSpace(f.Q))
        {
            var like = SearchText.Like(f.Q);
            query = query.Where(l => EF.Functions.ILike(l.ContactName, like)
                || EF.Functions.ILike(l.ContactPhone, like)
                || EF.Functions.ILike(l.ContactEmail!, like)
                || EF.Functions.ILike(l.Requirement!, like));
        }
        if (!string.IsNullOrEmpty(f.Status)) query = query.Where(l => l.Status == f.Status);
        if (f.Unassigned) query = query.Where(l => l.AssignedTo == null);
        else if (f.AssignedTo is { } broker) query = query.Where(l => l.AssignedTo == broker);

        var total = await query.CountAsync();
        var size = Math.Clamp(f.PageSize, 1, 100);
        var page = Math.Clamp(f.Page, 1, 10_000);
        var items = await query.OrderByDescending(l => l.CreatedAt).ThenBy(l => l.Id)
            .Skip((page - 1) * size).Take(size)
            .Select(l => new LeadDto(l.Id, l.ContactName, l.ContactPhone, l.ContactEmail, l.Requirement,
                l.Budget, l.Source, l.Status, l.AssignedTo,
                (from m in db.Members
                 join p in db.Profiles on m.UserId equals p.Id
                 where m.Id == l.AssignedTo
                 select p.FullName ?? p.Email).FirstOrDefault(),
                l.CustomerId, l.ConvertedAt, l.CreatedAt))
            .ToListAsync();

        return new(items, total, page, size);
    }

    public async Task<LeadSummaryDto> SummaryAsync(Guid orgId)
    {
        var counts = await InOrg(orgId).GroupBy(l => l.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
        var byStatus = LeadPipeline.Stages.ToDictionary(s => s, s => counts.FirstOrDefault(c => c.Key == s)?.Count ?? 0);
        var converted = await InOrg(orgId).CountAsync(l => l.CustomerId != null);
        return new(byStatus, byStatus.Values.Sum(), converted);
    }
}
