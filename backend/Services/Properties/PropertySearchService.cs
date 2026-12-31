using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PropertySearchService(AppDbContext db) : IPropertySearchService
{
    public async Task<PagedResult<Property>> SearchAsync(Guid orgId, PropertyFilter f)
    {
        var query = db.Properties.Where(p => p.OrganizationId == orgId).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(f.Q))
        {
            var like = SearchText.Like(f.Q);
            query = query.Where(p => EF.Functions.ILike(p.Title, like)
                || EF.Functions.ILike(p.Address!, like)
                || EF.Functions.ILike(p.Description!, like));
        }
        if (!string.IsNullOrWhiteSpace(f.City))
        {
            var city = SearchText.Like(f.City);
            query = query.Where(p => EF.Functions.ILike(p.City, city));
        }
        if (!string.IsNullOrEmpty(f.Category)) query = query.Where(p => p.Category == f.Category);
        if (!string.IsNullOrEmpty(f.ListingType)) query = query.Where(p => p.ListingType == f.ListingType);
        if (!string.IsNullOrEmpty(f.Status)) query = query.Where(p => p.Status == f.Status);
        if (f.MinPrice is { } min) query = query.Where(p => p.Price >= min);
        if (f.MaxPrice is { } max) query = query.Where(p => p.Price <= max);
        if (f.Bedrooms is { } beds) query = query.Where(p => p.Bedrooms == beds);
        if (!string.IsNullOrWhiteSpace(f.Amenity))
        {
            var amenity = f.Amenity.Trim().ToLowerInvariant();
            query = query.Where(p => p.Amenities.Contains(amenity));
        }

        var total = await query.CountAsync();
        var ordered = f.Sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };
        var size = Math.Clamp(f.PageSize, 1, 100);
        var page = Math.Clamp(f.Page, 1, 10_000);
        var items = await ordered.ThenBy(p => p.Id).Skip((page - 1) * size).Take(size).ToListAsync();

        return new(items, total, page, size);
    }
}
