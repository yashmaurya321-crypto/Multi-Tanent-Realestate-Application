import type { Customer, Interaction, Paged } from '~/types/api'
import type { CustomerRepository, InteractionRepository } from '~/types/ports'

export function useCustomerRepository(orgId: string): CustomerRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/customers`
  return {
    search: query => $api<Paged<Customer>>(`${base}/search`, { query }),
    create: body => $api<Customer>(base, { method: 'POST', body }),
    update: (id, body) => $api<Customer>(`${base}/${id}`, { method: 'PUT', body }),
    remove: async (id) => { await $api(`${base}/${id}`, { method: 'DELETE' }) },
  }
}

export function useInteractionRepository(orgId: string): InteractionRepository {
  const { $api } = useNuxtApp()
  const org = `/api/orgs/${orgId}`
  return {
    list: customerId => $api<Interaction[]>(`${org}/customers/${customerId}/interactions`),
    add: async (customerId, notes) => {
      await $api(`${org}/interactions`, { method: 'POST', body: { customerId, notes } })
    },
  }
}
