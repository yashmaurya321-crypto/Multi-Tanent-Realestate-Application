using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record AccessResponse(Guid TenantId, Guid OrganizationId, Guid MemberId, string Role, string[] Permissions);

public record TeamMemberDto(Guid Id, Guid UserId, string? FullName, string? Email, string Role,
    decimal CommissionPct, bool IsActive);

public record UpdateMemberRequest(string? Role, bool? IsActive, [Range(0, 100)] decimal? CommissionPct);

public record InviteRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required] string Role,
    [Range(0, 100)] decimal CommissionPct);

public record InvitationDto(Guid Id, string Email, string Role, DateTime ExpiresAt);

public record MyInvitationDto(Guid Id, string AgencyName, string OrganizationName, string Role, DateTime ExpiresAt);

public record AgencyDto(Guid Id, string Name, string SubscriptionStatus, DateTimeOffset TrialEndsAt,
    DateTimeOffset? CurrentPeriodEnd, DateTimeOffset? SuspendedAt, int Branches, int ActiveMembers);

public record SuspensionRequest([Required] bool? Suspended);
