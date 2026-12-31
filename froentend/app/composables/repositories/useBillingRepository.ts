import type { Billing, BillingCycle, Checkout } from '~/types/api'

export function useBillingRepository(orgId: string) {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/billing`
  return {
    get: () => $api<Billing>(base),
    checkout: (plan: string, cycle: BillingCycle) =>
      $api<Checkout>(`${base}/checkout`, { method: 'POST', body: { plan, cycle } }),
    verify: async (body: { paymentId: string, subscriptionId: string, signature: string }) => {
      await $api(`${base}/verify`, { method: 'POST', body })
    },
    cancel: async () => { await $api(`${base}/cancel`, { method: 'POST' }) },
  }
}
