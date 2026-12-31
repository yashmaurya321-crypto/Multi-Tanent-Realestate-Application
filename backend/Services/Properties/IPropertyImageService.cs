namespace backend.Services;

public enum ImageError { None, InvalidFile, NotFound, TooMany, StorageFailed }

public record ImageResult(ImageError Error, string[]? Images = null);

public interface IPropertyImageService
{
    Task<ImageResult> AddAsync(Guid orgId, Guid propertyId, Stream content, string contentType, long length);

    Task<ImageResult> RemoveAsync(Guid orgId, Guid propertyId, string path);
}
