using System.Globalization;
using System.Net;
using System.Net.Mail;

namespace backend.Services.Reminders;

public class SmtpOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
}

public class SmtpReminderSender(SmtpOptions options) : IReminderSender
{
    public async Task SendAsync(VisitReminder r, CancellationToken ct)
    {
        var india = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        var when = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(r.ScheduledAt, DateTimeKind.Utc), india)
            .ToString("ddd d MMM, h:mm tt", CultureInfo.InvariantCulture);

        using var client = new SmtpClient(options.Host, options.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(options.User, options.Password)
        };
        using var mail = new MailMessage(options.From, r.Email,
            $"Site visit reminder: {when}",
            $"You have a site visit on {when} (IST).\n\nProperty: {r.PropertyTitle}, {r.City}\n" +
            $"Meet: {r.LeadName}, {r.LeadPhone}\n");
        await client.SendMailAsync(mail, ct);
    }
}
