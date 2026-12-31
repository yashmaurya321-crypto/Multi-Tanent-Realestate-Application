using backend.Dtos;

namespace backend.Services;

public interface IMyInvitationService
{
    Task<List<MyInvitationDto>> ListAsync();
    Task AcceptAsync(Guid id);
}
