import type { PropertyRepository, Query } from '~/types/ports'

const emptyFilters = () => ({ q: '', city: '', category: '', listingType: '', status: '', minPrice: '', maxPrice: '', bedrooms: '', amenity: '', sort: '' })
const PANEL_FILTERS = ['city', 'category', 'listingType', 'minPrice', 'maxPrice', 'bedrooms', 'amenity']

export function usePropertySearch(orgId: string, repository: PropertyRepository = usePropertyRepository(orgId)) {
  const filters = reactive(emptyFilters())
  const query = ref<Query>({ page: 1 })
  const request = useAsyncData(`properties-${orgId}`, () => repository.search(query.value), { watch: [query] })
  const { data, error, refresh } = request
  const pagination = usePagination(query, data, 12)

  const activeStatus = computed(() => query.value.status ?? '')
  const activeCount = computed(() => PANEL_FILTERS.filter(k => k in query.value).length)

  function search() {
    const used = Object.entries(filters).filter(([, v]) => v !== '' && v != null)
    query.value = { ...Object.fromEntries(used), page: 1 }
  }
  function setStatus(status: string) {
    filters.status = status
    search()
  }
  function reset() {
    Object.assign(filters, emptyFilters())
    search()
  }

  return { filters, query, data, error, refresh, activeStatus, activeCount, search, setStatus, reset, ...pagination, ready: request }
}
