using backend.Auth;
using backend.Data;
using backend.Models;

namespace backend.Services;

public class PropertyCrudService(AppDbContext db, IFileStorage storage) : CrudService<Property>(db)
{
    protected override void Prepare(Property property, OrgAccess access) => property.Images = [];

    protected override async Task AfterDeleteAsync(Property property)
    {
        foreach (var path in property.Images) await storage.DeleteAsync(path);
    }
}
