using backend.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PropertyImageService(AppDbContext db, IFileStorage storage) : IPropertyImageService
{
    public const int MaxImages = 10;
    private const long MaxBytes = 5_000_000;

    public async Task<ImageResult> AddAsync(Guid orgId, Guid propertyId, Stream content, string contentType, long length)
    {
        var ext = contentType switch
        {
            "image/jpeg" => "jpg", "image/png" => "png", "image/webp" => "webp", _ => null
        };
        if (ext is null || length is 0 or > MaxBytes) return new(ImageError.InvalidFile);

        var property = (await db.Properties.FromSql(
            $"select * from public.properties where id = {propertyId} and organization_id = {orgId} for update")
            .ToListAsync()).SingleOrDefault();
        if (property is null) return new(ImageError.NotFound);
        if (property.Images.Length >= MaxImages) return new(ImageError.TooMany);

        var path = $"{orgId}/{propertyId}/{Guid.NewGuid()}.{ext}";
        if (!await storage.UploadAsync(path, content, contentType)) return new(ImageError.StorageFailed);

        property.Images = [.. property.Images, path];
        await db.SaveChangesAsync();
        return new(ImageError.None, property.Images);
    }

    public async Task<ImageResult> RemoveAsync(Guid orgId, Guid propertyId, string path)
    {
        var property = await db.Properties
            .FirstOrDefaultAsync(p => p.OrganizationId == orgId && p.Id == propertyId);
        if (property is null || !property.Images.Contains(path)) return new(ImageError.NotFound);

        property.Images = property.Images.Where(x => x != path).ToArray();
        await db.SaveChangesAsync();
        if (!await storage.DeleteAsync(path)) return new(ImageError.StorageFailed);
        return new(ImageError.None, property.Images);
    }
}
