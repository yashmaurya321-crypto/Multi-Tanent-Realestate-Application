import type { BrokerCommission, Deal, DealPayment, DealStatus, Paged } from '~/types/api'
import type { Query } from '~/types/ports'

export interface DealInput { leadId: string, propertyId: string, assignedTo: string | null, amount: number, agencyCommission: number }

export function useDealRepository(orgId: string) {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}`
  const send = async (path: string, method: 'POST' | 'PUT' | 'PATCH' | 'DELETE', body?: object) => {
    await $api(`${base}/${path}`, { method, body: body as Record<string, unknown> })
  }
  return {
    search: (query: Query) => $api<Paged<Deal>>(`${base}/deals/search`, { query }),
    commissions: (query: Query) => $api<BrokerCommission[]>(`${base}/deals/commissions`, { query }),
    create: (input: DealInput) => send('deals', 'POST', input),
    update: (id: string, input: DealInput) => send(`deals/${id}`, 'PUT', input),
    setStatus: (id: string, status: DealStatus) => send(`deals/${id}/status`, 'PATCH', { status }),
    setCommissionPaid: (id: string, paid: boolean) => send(`deals/${id}/commission`, 'PATCH', { paid }),
    remove: (id: string) => send(`deals/${id}`, 'DELETE'),
    payments: (dealId: string) => $api<DealPayment[]>(`${base}/deal-payments/by-deal/${dealId}`),
    addPayment: (dealId: string, amount: number, method: string) => send('deal-payments', 'POST', { dealId, amount, method }),
    removePayment: (id: string) => send(`deal-payments/${id}`, 'DELETE'),
  }
}
