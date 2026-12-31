<script setup lang="ts">
import type { BillingCycle, Plan } from '~/types/api'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const repo = useBillingRepository(orgId)
const openCheckout = useRazorpayCheckout()

const request = useAsyncData(`billing-${orgId}`, () => repo.get())
const { data, error, refresh } = request
const { busy, message, notice, run } = useAsyncAction(() => refresh())
await request

const cycle = ref<BillingCycle>(data.value?.cycle ?? 'monthly')
const rupees = (paise: number) => formatMoney(paise / 100)
const price = (p: Plan) => cycle.value === 'monthly' ? p.monthlyPaise : p.yearlyPaise
const planName = (code: string | null) => data.value?.plans.find(p => p.code === code)?.name ?? code
const features = (p: Plan) => [
  p.maxUsers ? `Up to ${p.maxUsers} users` : 'Unlimited users',
  p.maxListings ? `${p.maxListings} property listings` : 'Unlimited listings',
  p.maxOrganizations ? `Up to ${p.maxOrganizations} organizations` : 'Unlimited organizations',
  'Leads, customers and site visits',
  ...(p.brokerCommissions ? ['Broker commissions'] : []),
  ...(p.reports ? ['Reports, analytics and export'] : []),
]

const live = computed(() => ['active', 'authenticated'].includes(data.value?.status ?? '') && !data.value?.cancelAtPeriodEnd)
const paid = computed(() => !!data.value?.currentPeriodEnd && new Date(data.value.currentPeriodEnd) > new Date())
const isMine = (p: Plan) => live.value && data.value?.subscribedPlan === p.code && data.value.cycle === cycle.value
const canCancel = computed(() => !data.value?.cancelAtPeriodEnd
  && ['active', 'authenticated', 'pending', 'halted'].includes(data.value?.status ?? ''))

const summary = computed(() => {
  const b = data.value
  if (!b) return ''
  const name = planName(b.subscribedPlan)
  if (['pending', 'halted'].includes(b.status)) return 'The last renewal payment failed. Update your payment method with Razorpay, or choose a plan again.'
  if (paid.value) {
    return b.cancelAtPeriodEnd || b.status === 'cancelled'
      ? `${name} is cancelled. You keep access until ${formatDate(b.currentPeriodEnd!)}.`
      : `${name} (${b.cycle}) renews on ${formatDate(b.currentPeriodEnd!)}.`
  }
  if (new Date(b.trialEndsAt) > new Date()) {
    const after = b.status === 'authenticated' && !b.cancelAtPeriodEnd ? ` ${name} billing starts then.` : ''
    return `Free trial with Growth features until ${formatDate(b.trialEndsAt)}.${after}`
  }
  if (b.status === 'authenticated') return 'Your first payment is being processed.'
  return 'Your subscription has ended. The workspace is read-only until you choose a plan.'
})

function choose(plan: Plan) {
  if (paid.value && live.value && !window.confirm(
    `Switch to ${plan.name} (${cycle.value}) now? A new billing period starts today and unused time on the current plan is not refunded.`)) return
  let authorised = false
  return run(async () => {
    const result = await openCheckout(await repo.checkout(plan.code, cycle.value))
    if (!result) return
    await repo.verify(result)
    authorised = true
  }).then(() => {
    if (authorised) notice.value = 'Payment authorised. If the plan has not changed yet, refresh in a minute.'
  })
}
function cancel() {
  if (window.confirm('Cancel the subscription? Time you have already paid for stays available.')) run(() => repo.cancel())
}
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <h1>Subscription</h1>
      <div class="ws-seg" role="group" aria-label="Billing cycle">
        <button v-for="c in (['monthly', 'yearly'] as const)" :key="c" type="button" :class="{ active: cycle === c }" :aria-pressed="cycle === c" @click="cycle = c">{{ c === 'monthly' ? 'Monthly' : 'Yearly (2 months free)' }}</button>
      </div>
    </header>
    <p v-if="message || error" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>
    <p v-if="notice" class="alert alert-success" role="status">{{ notice }}</p>

    <template v-if="data">
      <section class="card box status">
        <p class="summary">{{ summary }}</p>
        <p class="text-muted">Using {{ data.users }} users, {{ data.listings }} property listings and {{ data.organizations }} organizations.</p>
        <button v-if="can('billing.write') && canCancel" type="button" class="ws-link-danger" :disabled="busy" @click="cancel">Cancel subscription</button>
      </section>

      <div class="plans">
        <section v-for="p in data.plans" :key="p.code" class="card box" :class="{ current: data.currentPlan === p.code }">
          <h2>{{ p.name }} <span v-if="data.currentPlan === p.code" class="badge badge-primary">Current</span></h2>
          <p class="price">
            <template v-if="price(p) !== null">{{ rupees(price(p)!) }}<small> / {{ cycle === 'monthly' ? 'month' : 'year' }}</small></template>
            <template v-else>Custom</template>
          </p>
          <ul><li v-for="f in features(p)" :key="f">{{ f }}</li></ul>
          <p v-if="price(p) === null" class="text-muted">Contact sales.</p>
          <button v-else-if="can('billing.write')" type="button" class="btn" :class="data.currentPlan === p.code ? 'btn-outline' : 'btn-primary'" :disabled="busy || isMine(p)" @click="choose(p)">{{ isMine(p) ? 'Your plan' : `Choose ${p.name}` }}</button>
        </section>
      </div>

      <section v-if="data.payments.length" class="card ws-table">
        <h2>Payments</h2>
        <table>
          <thead><tr><th>Date</th><th>Payment ID</th><th>Status</th><th class="num">Amount</th></tr></thead>
          <tbody>
            <tr v-for="x in data.payments" :key="x.id">
              <td>{{ formatDate(x.paidAt) }}</td><td>{{ x.id }}</td><td>{{ x.status }}</td><td class="num">{{ rupees(x.amountPaise) }}</td>
            </tr>
          </tbody>
        </table>
      </section>
    </template>
  </div>
</template>

<style scoped>
.box { display: flex; flex-direction: column; gap: 16px; padding: 24px; }
.status { gap: 4px; }
.status .ws-link-danger { align-self: flex-start; margin-top: 8px; padding-left: 0; }
.summary { font-size: 16px; font-weight: 500; color: var(--color-heading); }
.plans { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(260px, 100%), 1fr)); gap: 20px; }
.plans h2 { display: flex; justify-content: space-between; align-items: center; gap: 8px; min-height: 24px; }
.current { border-color: var(--color-primary); }
.price { font-size: 32px; font-weight: 600; line-height: 1.1; letter-spacing: -0.02em; color: var(--color-heading); }
.price small { font-size: 14px; font-weight: 400; letter-spacing: 0; color: var(--color-muted); }
ul { display: flex; flex: 1; flex-direction: column; gap: 10px; margin: 0; padding: 20px 0 8px; list-style: none; border-top: 1px solid var(--color-border); }
li { position: relative; padding-left: 26px; }
li::before { content: ""; position: absolute; top: 5px; left: 3px; width: 11px; height: 6px; border: solid var(--color-primary); border-width: 0 0 2px 2px; transform: rotate(-45deg); }
</style>
