import { STAGE_KEYS } from '~/config/pipeline'
import type { LeadRepository, Query } from '~/types/ports'

export function useLeadBoard(orgId: string, repository: LeadRepository = useLeadRepository(orgId)) {
  const filters = reactive({ q: '', broker: '' })
  const query = ref<Query>({ page: 1, pageSize: 100 })
  const request = useAsyncData(`leads-${orgId}`, async () => {
    const [list, summary] = await Promise.all([repository.search(query.value), repository.summary()])
    return { ...list, summary }
  }, { watch: [query] })
  const { data, error, refresh } = request
  const pagination = usePagination(query, data, 100)

  const columns = computed(() => STAGE_KEYS.map(status => ({
    status,
    leads: data.value?.items.filter(l => l.status === status) ?? [],
  })))

  function search() {
    const next: Query = { page: 1, pageSize: 100 }
    if (filters.q) next.q = filters.q
    if (filters.broker === 'unassigned') next.unassigned = 'true'
    else if (filters.broker) next.assignedTo = filters.broker
    query.value = next
  }

  return { filters, data, error, refresh, columns, search, ...pagination, ready: request }
}
