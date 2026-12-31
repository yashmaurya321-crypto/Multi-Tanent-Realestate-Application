<script setup lang="ts">
const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const reports = useReportRepository(orgId)
const link = (section: string) => workspacePath(access.value!.tenantId, orgId, section)

const stats = useAsyncData(`dashboard-${orgId}`, () => reports.dashboard())
const analytics = useAsyncData(`dashboard-brokers-${orgId}`,
  () => can('payments.read') ? reports.analytics(1) : Promise.resolve(null))
await Promise.all([stats, analytics])

const data = stats.data
const cards = computed(() => {
  const d = data.value
  if (!d) return []
  return [
    d.properties !== null && { label: 'Total properties', value: String(d.properties), hint: `${d.availableProperties} available` },
    d.activeLeads !== null && { label: 'Active leads', value: String(d.activeLeads), hint: 'Not yet won or lost' },
    d.completedDeals !== null && { label: 'Completed deals', value: String(d.completedDeals), hint: 'All time' },
    d.monthlySales !== null && { label: 'Sales this month', value: formatMoney(d.monthlySales), hint: `${d.monthlyDeals} deals closed` },
    d.revenue !== null && { label: 'Revenue (agency commission)', value: formatMoney(d.revenue), hint: `${formatMoney(d.monthlyRevenue ?? 0)} this month` },
  ].filter(c => !!c)
})
const pipeline = computed(() =>
  Object.entries(data.value?.leadsByStatus ?? {}).map(([label, value]) => ({ label, value })))
const brokers = computed(() => analytics.data.value?.brokers.slice(0, 5) ?? [])

const { name } = useCurrentUser()
const total = computed(() => pipeline.value.reduce((sum, p) => sum + p.value, 0))
const stages = computed(() => pipeline.value.map(p => ({ ...p, pct: total.value ? (p.value / total.value) * 100 : 0 })))

const trialDays = computed(() => {
  const d = data.value
  if (!d?.trialEndsAt || d.currentPeriodEnd) return null
  return Math.ceil((new Date(d.trialEndsAt).getTime() - Date.now()) / 86_400_000)
})
</script>

<template>
  <div class="ws-page">
    <p v-if="trialDays !== null && can('billing.read')" class="alert" :class="trialDays > 0 ? 'alert-info' : 'alert-warning'">
      {{ trialDays > 0 ? `Your free trial ends in ${trialDays} day(s).` : 'Your free trial has ended.' }}
      <NuxtLink :to="link('subscription')">See plans</NuxtLink>
    </p>
    <p v-if="stats.error.value" class="alert alert-danger" role="alert">{{ apiError(stats.error.value) }}</p>

    <section class="hero">
      <header>
        <div>
          <p class="hello"><ClientOnly>Welcome back, {{ name }}</ClientOnly></p>
          <h1>Here’s your agency overview</h1>
          <p>You are signed in as {{ access?.role }}.</p>
        </div>
        <svg class="skyline" viewBox="0 0 320 96" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
          <path d="M8 96V56h32M40 96V30l20-14 20 14v66M54 42h12M54 56h12M54 70h12M90 96V66l24-20 24 20v30M107 96V78h14v18M148 96V8h40v88M168 8V1M160 24h16M160 38h16M160 52h16M160 66h16M188 40h34v56M200 54h10M200 68h10M232 96V68l22-18 22 18v28M248 96V80h12v16M286 96V34h28v62M296 48h8M296 62h8M296 76h8" />
        </svg>
      </header>
      <ul v-if="cards.length" class="stats">
        <li v-for="s in cards" :key="s.label">
          <span>{{ s.label }}</span>
          <strong>{{ s.value }}</strong>
          <small>{{ s.hint }}</small>
        </li>
      </ul>
    </section>

    <div class="grid">
      <section v-if="pipeline.length" class="card panel">
        <div class="panel-head"><h2>Lead pipeline</h2><span class="text-muted">{{ total }} leads</span></div>
        <div v-if="total" class="bar" aria-hidden="true">
          <span v-for="p in stages" v-show="p.value" :key="p.label" class="st" :class="`st-${p.label}`" :style="{ flexGrow: p.value }" />
        </div>
        <ul class="stages">
          <li v-for="p in stages" :key="p.label">
            <i class="ws-dot st" :class="`st-${p.label}`" aria-hidden="true" /><span>{{ p.label }}</span>
            <b>{{ p.value }}</b><small class="text-muted">{{ Math.round(p.pct) }}%</small>
          </li>
        </ul>
      </section>

      <section v-if="can('payments.read')" class="card ws-table">
        <div class="panel-head">
          <h2>Top brokers this month</h2>
          <NuxtLink :to="link(analytics.error.value && can('billing.read') ? 'subscription' : 'reports')">
            {{ analytics.error.value && can('billing.read') ? 'Upgrade plan' : 'Open reports' }}
          </NuxtLink>
        </div>
        <p v-if="analytics.error.value" class="text-muted">{{ apiError(analytics.error.value) }}</p>
        <table v-else-if="brokers.length">
          <thead><tr><th>Broker</th><th class="num">Deals</th><th class="num">Sales</th></tr></thead>
          <tbody>
            <tr v-for="b in brokers" :key="b.brokerId">
              <td>{{ b.name }}</td><td class="num">{{ b.deals }}</td><td class="num">{{ formatMoney(b.sales) }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="text-muted">No brokers yet.</p>
      </section>
    </div>
  </div>
</template>

<style scoped>
.hero { overflow: hidden; color: var(--color-border); background: var(--color-navy); border-radius: var(--radius-lg); }
.hero header { position: relative; padding: 32px 32px 36px; }
.hero header p { position: relative; }
.hero h1 { position: relative; margin: 4px 0 8px; font-size: 30px; color: #fff; }
.hello { min-height: 1.5em; text-transform: capitalize; }

.skyline { position: absolute; right: 32px; bottom: 0; height: 112px; color: var(--color-primary-light); opacity: 0.4; }

.stats { display: flex; flex-wrap: wrap; gap: 1px; margin: 0; padding: 1px 0 0; list-style: none; background: color-mix(in srgb, var(--color-primary-light) 22%, var(--color-navy)); }
.stats li { display: flex; flex: 1 1 190px; flex-direction: column; gap: 4px; min-width: 0; padding: 22px 24px 24px 32px; background: var(--color-navy); }
.stats strong { margin-top: auto; padding-top: 6px; font-size: 28px; font-weight: 600; line-height: 1.2; letter-spacing: -0.02em; color: #fff; overflow-wrap: anywhere; }
.stats small { font-size: 13px; color: color-mix(in srgb, var(--color-border) 75%, var(--color-navy)); }

.grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(400px, 100%), 1fr)); gap: 20px; align-items: start; }
.panel { padding-bottom: 8px; }
.panel-head { display: flex; justify-content: space-between; align-items: center; gap: 12px; padding: 18px 20px; }
.bar { display: flex; gap: 2px; height: 12px; margin: 2px 20px 12px; overflow: hidden; border-radius: var(--radius-pill); }
.bar span { flex: 0 1 0; min-width: 4px; background: var(--st); }
.stages { margin: 0; padding: 0 20px; list-style: none; }
.stages li { display: grid; grid-template-columns: 8px 1fr auto 44px; align-items: center; gap: 12px; padding: 11px 0; text-transform: capitalize; font-variant-numeric: tabular-nums; }
.stages li + li { border-top: 1px solid var(--color-border); }
.stages b { font-weight: 600; color: var(--color-heading); }
.stages small { font-size: 13px; text-align: right; }

@media (max-width: 760px) {
  .skyline { display: none; }
  .hero header { padding: 24px 20px; }
  .hero h1 { font-size: 24px; }
  .stats li { flex-basis: 150px; padding: 18px 20px; }
}
</style>
