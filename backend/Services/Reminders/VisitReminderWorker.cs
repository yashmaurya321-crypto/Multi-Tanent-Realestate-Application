namespace backend.Services.Reminders;

public class VisitReminderWorker(IServiceScopeFactory scopes, ILogger<VisitReminderWorker> log) : BackgroundService
{
    private static readonly TimeSpan Every = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan Ahead = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(Every);
        do
        {
            try { await SendDueAsync(ct); }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogError(e, "Visit reminders failed; retrying later.");
            }
        } while (await timer.WaitForNextTickAsync(ct));
    }

    private async Task SendDueAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IVisitReminderStore>();
        var sender = scope.ServiceProvider.GetRequiredService<IReminderSender>();

        foreach (var reminder in await store.ClaimDueAsync(Ahead, ct))
        {
            try { await sender.SendAsync(reminder, ct); }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                log.LogWarning(e, "Reminder for visit {VisitId} not sent.", reminder.VisitId);
                await store.ReleaseAsync(reminder.VisitId, ct);
            }
        }
    }
}
