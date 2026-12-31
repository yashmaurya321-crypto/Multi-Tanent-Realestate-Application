import type { Query } from '~/types/ports'

export function usePagination(
  query: Ref<Query>,
  result: Ref<{ total: number, pageSize: number } | null | undefined>,
  defaultPageSize: number,
) {
  const page = computed(() => Number(query.value.page))
  const pages = computed(() => Math.max(1, Math.ceil((result.value?.total ?? 0) / (result.value?.pageSize ?? defaultPageSize))))
  const go = (next: number) => { query.value = { ...query.value, page: next } }

  watch(pages, (total) => { if (result.value && page.value > total) go(total) })

  return { page, pages, go }
}
