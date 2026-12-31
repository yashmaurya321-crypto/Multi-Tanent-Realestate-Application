using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record SiteVisitDto(Guid Id, Guid LeadId, Guid PropertyId, Guid? AssignedTo, DateTimeOffset ScheduledAt,
    string Status, string? Feedback, DateTimeOffset? ReminderSentAt, string? LeadName, string? LeadPhone,
    string? PropertyTitle, string? PropertyCity, string? AssigneeName);

public record VisitFilter(string? View, Guid? AssignedTo, Guid? LeadId, int Page = 1, int PageSize = 20);

public record VisitRemindersDto(IReadOnlyList<SiteVisitDto> DueSoon, int OverdueCount);

public record VisitStatusRequest([Required] string Status, [StringLength(2000)] string? Feedback);
