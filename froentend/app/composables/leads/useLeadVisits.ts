import type { SiteVisit } from '~/types/api'
import type { VisitRepository } from '~/types/ports'

export function useLeadVisits(orgId: string, leadId: () => string | undefined, repository: Pick<VisitRepository, 'search'> = useVisitRepository(orgId)) {
  const visits = ref<SiteVisit[]>([])

  watch(leadId, async (id) => {
    visits.value = []
    if (!id) return
    const page = await repository.search({ leadId: id, pageSize: 20 }).catch(() => null)
    if (leadId() === id) visits.value = page?.items ?? []
  }, { immediate: true })

  return { visits }
}
