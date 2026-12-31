namespace backend.Services;

public class SupabaseStorage(IHttpClientFactory http, IConfiguration config, IHttpContextAccessor context)
    : IFileStorage
{
    private const string Bucket = "property-images";

    public Task<bool> UploadAsync(string path, Stream content, string contentType)
    {
        var body = new StreamContent(content);
        body.Headers.ContentType = new(contentType);
        return SendAsync(HttpMethod.Post, path, body);
    }

    public Task<bool> DeleteAsync(string path) => SendAsync(HttpMethod.Delete, path);

    private async Task<bool> SendAsync(HttpMethod method, string path, HttpContent? content = null)
    {
        var url = $"{config["Supabase:Url"]!.TrimEnd('/')}/storage/v1/object/{Bucket}/{path}";
        using var request = new HttpRequestMessage(method, url) { Content = content };
        request.Headers.TryAddWithoutValidation(
            "Authorization", context.HttpContext!.Request.Headers.Authorization.ToString());
        request.Headers.Add("apikey", config["Supabase:AnonKey"]
            ?? throw new InvalidOperationException("Supabase:AnonKey is not configured"));
        using var response = await http.CreateClient().SendAsync(request);
        return response.IsSuccessStatusCode;
    }
}
