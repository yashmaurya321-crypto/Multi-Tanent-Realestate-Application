import type { CustomerRepository, Query } from '~/types/ports'

export function useCustomerList(orgId: string, repository: CustomerRepository = useCustomerRepository(orgId)) {
  const text = ref('')
  const query = ref<Query>({ q: '', page: 1 })
  const request = useAsyncData(`customers-${orgId}`, () => repository.search(query.value), { watch: [query] })
  const { data, error, refresh } = request
  const pagination = usePagination(query, data, 20)
  const search = () => { query.value = { q: text.value, page: 1 } }

  return { text, data, error, refresh, search, ...pagination, ready: request }
}
