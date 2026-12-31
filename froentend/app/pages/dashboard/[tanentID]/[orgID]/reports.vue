<script setup lang="ts">
import type { ReportType } from '~/types/api'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const repo = useReportRepository(orgId)

const months = ref(6)
const request = useAsyncData(`analytics-${orgId}`, () => repo.analytics(months.value), { watch: [months] })
const { data, error } = request
const { busy, message, run } = useAsyncAction()
await request

const monthName = (m: string) =>
  new Date(`${m}-15T00:00:00Z`).toLocaleDateString('en-IN', { month: 'short', year: '2-digit', timeZone: 'UTC' })
const rows = (key: 'sales' | 'revenue' | 'leads' | 'deals') =>
  data.value?.months.map(m => ({ label: monthName(m.month), value: m[key] })) ?? []
const conversion = (won: number, leads: number) => leads ? `${Math.round((won / leads) * 100)}%` : '–'
const upgrade = computed(() => (error.value as { statusCode?: number } | null | undefined)?.statusCode === 402)

const exports: [ReportType, string][] = [['sales', 'Sales'], ['brokers', 'Brokers'], ['monthly', 'Monthly totals']]
function download(type: ReportType) {
  return run(async () => {
    const url = URL.createObjectURL(await repo.exportCsv(type, months.value))
    const a = Object.assign(document.createElement('a'), { href: url, download: `${type}-${months.value}-months.csv` })
    a.click()
    setTimeout(() => URL.revokeObjectURL(url), 1000)
  })
}
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <h1>Reports</h1>
      <label class="ws-field period">Period
        <select v-model.number="months" class="input">
          <option :value="1">This month</option>
          <option :value="3">Last 3 months</option>
          <option :value="6">Last 6 months</option>
          <option :value="12">Last 12 months</option>
        </select>
      </label>
    </header>
    <p v-if="message || error" class="alert alert-danger" role="alert">
      {{ message || apiError(error) }}
      <NuxtLink v-if="upgrade && can('billing.read')" :to="workspacePath(access!.tenantId, orgId, 'subscription')">Upgrade plan</NuxtLink>
    </p>

    <template v-if="data && !error">
      <div class="ws-toolbar" role="group" aria-label="Export to CSV">
        <button v-for="[type, label] in exports" :key="type" type="button" class="btn btn-outline btn-sm" :disabled="busy" @click="download(type)">Export {{ label.toLowerCase() }} (CSV)</button>
      </div>
      <div class="grid">
        <ReportBarChart title="Sales value" :rows="rows('sales')" :format="formatMoney" />
        <ReportBarChart title="Revenue (agency commission)" :rows="rows('revenue')" :format="formatMoney" />
        <ReportBarChart title="Completed deals" :rows="rows('deals')" />
        <ReportBarChart title="New leads" :rows="rows('leads')" />
      </div>

      <section class="card ws-table">
        <h2>Broker performance</h2>
        <table v-if="data.brokers.length">
          <thead>
            <tr><th>Broker</th><th class="num">Leads</th><th class="num">Won</th><th class="num">Conversion</th><th class="num">Visits done</th><th class="num">Deals</th><th class="num">Sales value</th><th class="num">Agency commission</th><th class="num">Broker share</th><th class="num">Unpaid</th></tr>
          </thead>
          <tbody>
            <tr v-for="b in data.brokers" :key="b.brokerId">
              <td>{{ b.name }}</td>
              <td class="num">{{ b.leads }}</td>
              <td class="num">{{ b.won }}</td>
              <td class="num">{{ conversion(b.won, b.leads) }}</td>
              <td class="num">{{ b.visits }}</td>
              <td class="num">{{ b.deals }}</td>
              <td class="num">{{ formatMoney(b.sales) }}</td>
              <td class="num">{{ formatMoney(b.agencyCommission) }}</td>
              <td class="num">{{ formatMoney(b.earned) }}</td>
              <td class="num">{{ formatMoney(b.unpaid) }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="text-muted">No brokers yet.</p>
      </section>
    </template>
  </div>
</template>

<style scoped>
.period { flex-direction: row; align-items: center; gap: 12px; }
.period .input { width: 180px; }
.grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(380px, 100%), 1fr)); gap: 20px; }
</style>
