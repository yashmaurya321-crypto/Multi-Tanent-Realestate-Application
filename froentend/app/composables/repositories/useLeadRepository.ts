import type { Broker, Lead, LeadSummary, Paged } from '~/types/api'
import type { BrokerRepository, LeadRepository, LeadWorkflow } from '~/types/ports'

export function useLeadRepository(orgId: string): LeadRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/leads`
  return {
    search: query => $api<Paged<Lead>>(`${base}/search`, { query }),
    summary: () => $api<LeadSummary>(`${base}/summary`),
    get: id => $api<Lead>(`${base}/${id}`),
    create: body => $api<Lead>(base, { method: 'POST', body }),
    update: (id, body) => $api<Lead>(`${base}/${id}`, { method: 'PUT', body }),
    remove: async (id) => { await $api(`${base}/${id}`, { method: 'DELETE' }) },
  }
}

export function useLeadWorkflowRepository(orgId: string): LeadWorkflow {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/leads`
  return {
    setStatus: async (id, status) => { await $api(`${base}/${id}/status`, { method: 'PATCH', body: { status } }) },
    assign: async (id, brokerId) => { await $api(`${base}/${id}/assignee`, { method: 'PATCH', body: { brokerId } }) },
    convert: id => $api<{ customerId: string, existingCustomer: boolean }>(`${base}/${id}/convert`, { method: 'POST' }),
  }
}

export function useBrokerRepository(orgId: string): BrokerRepository {
  const { $api } = useNuxtApp()
  return { list: () => $api<Broker[]>(`/api/orgs/${orgId}/brokers`) }
}
