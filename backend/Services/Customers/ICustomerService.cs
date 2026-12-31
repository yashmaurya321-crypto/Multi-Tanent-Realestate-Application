using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ICustomerService
{
    Task<PagedResult<Customer>> SearchAsync(Guid orgId, string? q, int page, int pageSize);

    Task<List<Interaction>?> GetHistoryAsync(Guid orgId, Guid customerId);
}
