using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record CreateAgencyRequest(
    [Required, StringLength(120, MinimumLength = 2)] string AgencyName,
    [Required, StringLength(120, MinimumLength = 2)] string OrganizationName,
    [StringLength(100)] string? City,
    [StringLength(20)] string? Phone);

public record CreateAgencyResponse(Guid TenantId, Guid OrganizationId);

public record MembershipDto(Guid TenantId, Guid? OrganizationId, string Role, bool IsActive);

public record OnboardingStatusResponse(bool NeedsOnboarding, MembershipDto? Membership);
