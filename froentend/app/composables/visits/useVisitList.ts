import type { Query, VisitRepository } from '~/types/ports'

export type VisitView = 'upcoming' | 'overdue' | 'history'

export function useVisitList(orgId: string, repository: VisitRepository = useVisitRepository(orgId)) {
  const query = ref<Query>({ view: 'upcoming', page: 1 })
  const request = useAsyncData(`visits-${orgId}`, () => repository.search(query.value), { watch: [query] })
  const { data, error, refresh } = request
  const pagination = usePagination(query, data, 20)

  const view = computed(() => query.value.view as VisitView)
  const show = (next: VisitView) => { query.value = { view: next, page: 1 } }

  const days = computed(() => {
    const groups = new Map<string, NonNullable<typeof data.value>['items']>()
    for (const visit of data.value?.items ?? []) {
      const day = formatDate(visit.scheduledAt)
      groups.set(day, [...(groups.get(day) ?? []), visit])
    }
    return [...groups]
  })

  return { data, error, refresh, view, show, days, ...pagination, ready: request }
}
