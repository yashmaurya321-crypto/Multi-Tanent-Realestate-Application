using backend.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Reminders;

public class VisitReminderStore(AppDbContext db) : IVisitReminderStore
{
    public async Task<IReadOnlyList<VisitReminder>> ClaimDueAsync(TimeSpan ahead, CancellationToken ct)
    {
        var until = DateTime.UtcNow.Add(ahead);
        return await db.Database.SqlQuery<VisitReminder>(
            $"""
             with due as (
               select v.id, p.email, l.contact_name, l.contact_phone, pr.title, pr.city
               from public.site_visits v
               join public.members m on m.id = v.assigned_to and m.is_active
               join public.profiles p on p.id = m.user_id and p.email is not null
               join public.leads l on l.id = v.lead_id
               join public.properties pr on pr.id = v.property_id
               join public.organizations o on o.id = v.organization_id
               join public.tenants t on t.id = o.tenant_id and t.suspended_at is null
               where v.status = 'scheduled' and v.reminder_sent_at is null
                 and v.scheduled_at > now() and v.scheduled_at <= {until}
               order by v.scheduled_at
               limit 50
               for update of v skip locked)
             update public.site_visits v set reminder_sent_at = now()
             from due where v.id = due.id
             returning v.id as "VisitId", due.email as "Email", due.contact_name as "LeadName",
               due.contact_phone as "LeadPhone", due.title as "PropertyTitle", due.city as "City",
               v.scheduled_at as "ScheduledAt"
             """).ToListAsync(ct);
    }

    public Task ReleaseAsync(Guid visitId, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync(
            $"update public.site_visits set reminder_sent_at = null where id = {visitId}", ct);
}
