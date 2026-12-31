import type { VisitReminders } from '~/types/api'
import type { VisitReminderRepository } from '~/types/ports'

export function useVisitReminders(repositoryFor: (orgId: string) => VisitReminderRepository = useVisitReminderRepository()) {
  const data = useState<VisitReminders | null>('visit-reminders', () => null)

  async function load(orgId: string) {
    data.value = await repositoryFor(orgId).get().catch(() => null)
  }

  const count = computed(() => (data.value?.dueSoon.length ?? 0) + (data.value?.overdueCount ?? 0))
  const summary = computed(() => data.value
    ? `${data.value.dueSoon.length} in the next 24 hours, ${data.value.overdueCount} waiting for an outcome`
    : 'Visit reminders')

  return { data, count, summary, load }
}
