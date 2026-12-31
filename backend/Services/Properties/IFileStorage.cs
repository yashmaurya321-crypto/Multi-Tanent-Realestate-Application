namespace backend.Services;

public interface IFileStorage
{
    Task<bool> UploadAsync(string path, Stream content, string contentType);
    Task<bool> DeleteAsync(string path);
}
