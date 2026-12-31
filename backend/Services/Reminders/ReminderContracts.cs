namespace backend.Services.Reminders;

public record VisitReminder(Guid VisitId, string Email, string LeadName, string LeadPhone,
    string PropertyTitle, string City, DateTime ScheduledAt);

public interface IVisitReminderStore
{
    Task<IReadOnlyList<VisitReminder>> ClaimDueAsync(TimeSpan ahead, CancellationToken ct);
    Task ReleaseAsync(Guid visitId, CancellationToken ct);
}

public interface IReminderSender
{
    Task SendAsync(VisitReminder reminder, CancellationToken ct);
}
