using backend.Auth;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[Route("api/orgs/{orgId:guid}/properties"), Resource(Resource.Properties)]
public class PropertiesController(
    ICrudService<Property> crud, IPropertySearchService search, IPropertyImageService images)
    : OrgCrudController<Property>(crud)
{
    [HttpGet("search"), OrgAccess]
    public async Task<IActionResult> Search(Guid orgId, [FromQuery] PropertyFilter f) =>
        Ok(await search.SearchAsync(orgId, f));

    [HttpPost("{id:guid}/images"), OrgAccess(Act.Write), RequestSizeLimit(6_000_000)]
    public async Task<IActionResult> Upload(Guid orgId, Guid id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var result = await images.AddAsync(orgId, id, stream, file.ContentType, file.Length);
        return ToResponse(result, "Image upload failed. Check the storage setup.");
    }

    [HttpDelete("{id:guid}/images"), OrgAccess(Act.Write)]
    public async Task<IActionResult> RemoveImage(Guid orgId, Guid id, [FromQuery] string path) =>
        ToResponse(await images.RemoveAsync(orgId, id, path), "Image delete failed.");

    private IActionResult ToResponse(ImageResult result, string storageMessage) => result.Error switch
    {
        ImageError.None => Ok(result.Images),
        ImageError.InvalidFile => Problem("Use a JPG, PNG or WebP image under 5 MB.", statusCode: 400),
        ImageError.NotFound => NotFound(),
        ImageError.TooMany => Problem(
            $"A property can have at most {PropertyImageService.MaxImages} images.", statusCode: 400),
        ImageError.StorageFailed => Problem(storageMessage, statusCode: 502),
        _ => Problem(statusCode: 500)
    };
}
