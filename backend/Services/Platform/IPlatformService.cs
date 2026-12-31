using backend.Dtos;

namespace backend.Services;

public interface IPlatformService
{
    Task<List<AgencyDto>> ListAgenciesAsync(int skip, int take);

    Task<bool> SetSuspensionAsync(Guid tenantId, bool suspended);
}
