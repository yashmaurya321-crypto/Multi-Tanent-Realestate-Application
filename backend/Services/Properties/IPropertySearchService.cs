using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface IPropertySearchService
{
    Task<PagedResult<Property>> SearchAsync(Guid orgId, PropertyFilter filter);
}
