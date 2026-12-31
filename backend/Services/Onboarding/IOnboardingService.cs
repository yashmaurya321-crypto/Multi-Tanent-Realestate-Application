using backend.Dtos;

namespace backend.Services;

public enum CreateAgencyError { None, NotRegistered, AlreadyMember, InvalidName }

public record CreateAgencyResult(CreateAgencyError Error, CreateAgencyResponse? Agency = null);

public interface IOnboardingService
{
    Task<OnboardingStatusResponse?> GetStatusAsync(Guid userId, CancellationToken ct);

    Task<CreateAgencyResult> CreateAgencyAsync(Guid userId, CreateAgencyRequest request, CancellationToken ct);
}
