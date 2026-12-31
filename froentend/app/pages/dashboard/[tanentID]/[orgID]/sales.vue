<script setup lang="ts">
import type { Deal, DealStatus } from '~/types/api'
import type { Query } from '~/types/ports'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const repo = useDealRepository(orgId)

const query = ref<Query>({ status: 'negotiation', page: 1 })
const request = useAsyncData(`deals-${orgId}`, () => repo.search(query.value), { watch: [query] })
const { data, error, refresh } = request
const { page, pages, go } = usePagination(query, data, 20)

const drawer = ref<{ deal: Deal | null, leadId?: string } | null>(null)
const saved = async () => { drawer.value = null; await refresh() }
const tabs: [DealStatus, string][] = [['negotiation', 'Negotiating'], ['completed', 'Completed'], ['cancelled', 'Cancelled']]

const route = useRoute()
onMounted(async () => {
  const lead = route.query.lead
  if (!can('deals.write') || typeof lead !== 'string') return
  const open = await repo.search({ status: 'negotiation', pageSize: 100 })
  drawer.value = { deal: open.items.find(d => d.leadId === lead) ?? null, leadId: lead }
  await navigateTo({ query: {} }, { replace: true })
})

await request
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <h1>Sales</h1>
      <button v-if="can('deals.write')" type="button" class="btn btn-primary" @click="drawer = { deal: null }">New negotiation</button>
    </header>
    <div class="ws-seg" role="group" aria-label="Show deals">
      <button v-for="[key, label] in tabs" :key="key" type="button" :class="{ active: query.status === key }" :aria-pressed="query.status === key" @click="query = { status: key, page: 1 }">{{ label }}</button>
    </div>
    <p v-if="error" class="alert alert-danger" role="alert">{{ apiError(error) }}</p>

    <div v-if="data?.items.length" class="card ws-table">
      <table>
        <thead><tr><th>Buyer or tenant</th><th>Property</th><th>Broker</th><th class="num">Amount</th><th class="num">Agency commission</th><th /></tr></thead>
        <tbody>
          <tr v-for="d in data.items" :key="d.id">
            <td>{{ d.leadName ?? 'Hidden' }}</td>
            <td>{{ d.propertyTitle }}</td>
            <td>{{ d.assigneeName ?? 'None' }}</td>
            <td class="num">{{ formatMoney(d.amount) }}</td>
            <td class="num">{{ formatMoney(d.agencyCommission) }}</td>
            <td class="num"><button type="button" class="btn btn-soft btn-sm" @click="drawer = { deal: d }">Open</button></td>
          </tr>
        </tbody>
      </table>
    </div>
    <div v-else-if="!error" class="card ws-empty"><p class="text-muted">No {{ query.status }} deals.</p></div>

    <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
      <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="go(page - 1)">Previous</button>
      <span>Page {{ page }} of {{ pages }}</span>
      <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="go(page + 1)">Next</button>
    </nav>
    <DealDrawer v-if="drawer" :org-id="orgId" :deal="drawer.deal" :lead-id="drawer.leadId" @close="drawer = null" @saved="saved" />
  </div>
</template>
