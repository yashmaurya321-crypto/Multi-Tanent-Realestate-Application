import type { BrokerRepository } from '~/types/ports'

export function useBrokers(orgId: string, repository: BrokerRepository = useBrokerRepository(orgId)) {
  const { data: brokers } = useAsyncData(`brokers-${orgId}`, () => repository.list(), { default: () => [] })
  return { brokers }
}
