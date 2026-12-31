<script setup lang="ts">
import type { Query } from '~/types/ports'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const repo = useDealRepository(orgId)

const month = ref('')
const page = ref(1)
function period(): Query {
  if (!month.value) return {}
  const [y, m] = month.value.split('-').map(Number) as [number, number]
  const start = (yy: number, mm: number) => `${yy}-${String(mm).padStart(2, '0')}-01T00:00:00+05:30`
  return { from: start(y, m), to: m === 12 ? start(y + 1, 1) : start(y, m + 1) }
}
const summary = useAsyncData(`commissions-${orgId}`, () => repo.commissions(period()), { watch: [month] })
const deals = useAsyncData(`commission-deals-${orgId}`, () => repo.search({ status: 'completed', page: page.value }), { watch: [page] })
const { busy, message, run } = useAsyncAction(() => Promise.all([summary.refresh(), deals.refresh()]))
const pages = computed(() => Math.ceil((deals.data.value?.total ?? 0) / 20))

await Promise.all([summary, deals])
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <h1>Commissions</h1>
      <label class="ws-field">Month of totals<input v-model="month" type="month" class="input"></label>
    </header>
    <p v-if="message || summary.error.value || deals.error.value" class="alert alert-danger" role="alert">{{ message || apiError(summary.error.value || deals.error.value) }}</p>

    <section class="card ws-table">
      <h2>By broker</h2>
      <table v-if="summary.data.value?.length">
        <thead><tr><th>Broker</th><th class="num">Sales</th><th class="num">Value</th><th class="num">Agency commission</th><th class="num">Broker share</th><th class="num">Unpaid</th></tr></thead>
        <tbody>
          <tr v-for="r in summary.data.value" :key="r.brokerId ?? 'none'">
            <td>{{ r.brokerName ?? 'No broker' }}</td>
            <td class="num">{{ r.deals }}</td>
            <td class="num">{{ formatMoney(r.sales) }}</td>
            <td class="num">{{ formatMoney(r.agencyCommission) }}</td>
            <td class="num">{{ formatMoney(r.earned) }}</td>
            <td class="num">{{ formatMoney(r.unpaid) }}</td>
          </tr>
        </tbody>
      </table>
      <p v-else class="text-muted">No completed sales in this period.</p>
    </section>

    <section v-if="deals.data.value?.items.length" class="card ws-table">
      <h2>Completed sales, all months</h2>
      <table>
        <thead><tr><th>Closed</th><th>Property</th><th>Broker</th><th class="num">Broker share</th><th>Payout</th></tr></thead>
        <tbody>
          <tr v-for="d in deals.data.value.items" :key="d.id">
            <td>{{ d.closedAt ? formatDate(d.closedAt) : '' }}</td>
            <td>{{ d.propertyTitle }}</td>
            <td>{{ d.assigneeName ?? 'None' }}</td>
            <td class="num">{{ formatMoney(d.brokerCommission ?? 0) }}</td>
            <td>
              <span v-if="!d.brokerCommission" class="text-muted">Nothing due</span>
              <button v-else-if="can('deals.write')" type="button" class="btn btn-sm" :class="d.commissionPaid ? 'btn-outline' : 'btn-soft'" :disabled="busy" @click="run(() => repo.setCommissionPaid(d.id, !d.commissionPaid))">{{ d.commissionPaid ? 'Paid. Undo' : 'Mark paid' }}</button>
              <span v-else class="badge" :class="d.commissionPaid ? 'badge-success' : 'badge-warning'">{{ d.commissionPaid ? 'Paid' : 'Due' }}</span>
            </td>
          </tr>
        </tbody>
      </table>
    </section>
    <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
      <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="page--">Previous</button>
      <span>Page {{ page }} of {{ pages }}</span>
      <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="page++">Next</button>
    </nav>
  </div>
</template>
