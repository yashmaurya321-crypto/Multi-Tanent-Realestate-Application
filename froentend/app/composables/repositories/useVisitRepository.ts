import type { Paged, SiteVisit, VisitReminders } from '~/types/api'
import type { VisitReminderRepository, VisitRepository } from '~/types/ports'

export function useVisitRepository(orgId: string): VisitRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/site-visits`
  return {
    search: query => $api<Paged<SiteVisit>>(`${base}/search`, { query }),
    schedule: async (body) => { await $api(base, { method: 'POST', body }) },
    reschedule: async (id, body) => { await $api(`${base}/${id}`, { method: 'PUT', body }) },
    setStatus: async (id, status, feedback) => {
      await $api(`${base}/${id}/status`, { method: 'PATCH', body: { status, feedback } })
    },
    remove: async (id) => { await $api(`${base}/${id}`, { method: 'DELETE' }) },
  }
}

export function useVisitReminderRepository(): (orgId: string) => VisitReminderRepository {
  const { $api } = useNuxtApp()
  return orgId => ({ get: () => $api<VisitReminders>(`/api/orgs/${orgId}/site-visits/reminders`) })
}
