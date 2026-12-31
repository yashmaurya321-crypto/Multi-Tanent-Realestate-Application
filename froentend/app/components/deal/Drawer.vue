<script setup lang="ts">
import type { Deal, DealPayment } from '~/types/api'

const props = defineProps<{ orgId: string, deal: Deal | null, leadId?: string }>()
const emit = defineEmits<{ close: [], saved: [] }>()

const { can } = useAccess()
const canWrite = can('deals.write')
const canPay = can('payments.write')
const repo = useDealRepository(props.orgId)
const leadRepo = useLeadRepository(props.orgId)
const propertyRepo = usePropertyRepository(props.orgId)
const { brokers } = useBrokers(props.orgId)
const { busy, message, run } = useAsyncAction()

const d = props.deal
const open = !d || d.status === 'negotiation'
const form = reactive({
  leadId: d?.leadId ?? props.leadId ?? '', propertyId: d?.propertyId ?? '', assignedTo: d?.assignedTo ?? '',
  amount: d?.amount ?? 0, agencyCommission: d?.agencyCommission ?? 0,
})
const payment = reactive({ amount: 0, method: '' })
const payments = ref<DealPayment[]>([])
const leads = ref<{ id: string, label: string }[]>([])
const properties = ref<{ id: string, label: string }[]>([])

onMounted(() => run(async () => {
  if (!d) {
    const [l, p] = await Promise.all([leadRepo.search({ pageSize: 100 }), propertyRepo.search({ pageSize: 100 })])
    leads.value = l.items.filter(x => x.status !== 'won' && x.status !== 'lost')
      .map(x => ({ id: x.id, label: `${x.contactName} (${x.contactPhone})` }))
    properties.value = p.items.filter(x => x.status === 'available' || x.status === 'on_hold')
      .map(x => ({ id: x.id, label: `${x.title}, ${x.city}` }))
  }
  else if (can('payments.read')) payments.value = await repo.payments(d.id)
}))

const finish = (write: () => Promise<unknown>, question?: string) => {
  if (question && !confirm(question)) return
  return run(async () => { await write(); emit('saved') })
}
const save = () => finish(() => {
  const input = { ...form, assignedTo: form.assignedTo || null }
  return d ? repo.update(d.id, input) : repo.create(input)
})
</script>

<template>
  <AppDrawer :title="d ? `${d.leadName ?? 'Lead'}: ${d.propertyTitle ?? 'property'}` : 'New negotiation'" @close="emit('close')">
    <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>

    <form @submit.prevent="save">
      <fieldset class="ws-form" :disabled="busy || !canWrite || !open">
        <template v-if="!d">
          <label class="ws-wide">Lead
            <select v-model="form.leadId" class="input" required>
              <option value="" disabled>Choose a lead</option>
              <option v-for="o in leads" :key="o.id" :value="o.id">{{ o.label }}</option>
            </select>
          </label>
          <label class="ws-wide">Property
            <select v-model="form.propertyId" class="input" required>
              <option value="" disabled>Choose a property</option>
              <option v-for="o in properties" :key="o.id" :value="o.id">{{ o.label }}</option>
            </select>
          </label>
        </template>
        <label>Deal amount (₹)<input v-model.number="form.amount" class="input" type="number" min="1" step="0.01" required></label>
        <label>Agency commission (₹)<input v-model.number="form.agencyCommission" class="input" type="number" min="0" :max="form.amount" step="0.01" required></label>
        <label class="ws-wide">Broker
          <select v-model="form.assignedTo" class="input">
            <option value="">{{ d ? 'No broker' : "Use the lead's broker" }}</option>
            <option v-for="b in brokers" :key="b.id" :value="b.id">{{ b.name }}</option>
          </select>
        </label>
        <button v-if="canWrite && open" class="btn btn-primary ws-wide">{{ d ? 'Save changes' : 'Start negotiation' }}</button>
      </fieldset>
    </form>

    <template v-if="d && canPay">
      <h3>Payments: {{ formatMoney(d.received) }} of {{ formatMoney(d.amount) }}</h3>
      <p v-for="p in payments" :key="p.id" class="line">
        <span>{{ formatDate(p.paidAt) }}, {{ formatMoney(p.amount) }} {{ p.method }}</span>
        <button type="button" class="ws-link-danger" :disabled="busy" @click="finish(() => repo.removePayment(p.id), 'Delete this payment?')">Delete</button>
      </p>
      <form v-if="d.status !== 'cancelled' && d.received < d.amount" class="ws-form" @submit.prevent="finish(() => repo.addPayment(d!.id, payment.amount, payment.method))">
        <label>Amount received (₹)<input v-model.number="payment.amount" class="input" type="number" min="0.01" :max="d.amount - d.received" step="0.01" required></label>
        <label>Method<input v-model.trim="payment.method" class="input" maxlength="50" placeholder="Bank transfer"></label>
        <button class="btn btn-outline ws-wide" :disabled="busy">Record payment</button>
      </form>
    </template>

    <template v-if="d && canWrite && d.status !== 'completed'">
      <button v-if="open" type="button" class="btn btn-dark" :disabled="busy" @click="finish(() => repo.setStatus(d!.id, 'completed'), 'Complete this sale with the saved amounts? This cannot be undone.')">Complete sale</button>
      <button v-if="open" type="button" class="ws-link-danger" :disabled="busy" @click="finish(() => repo.setStatus(d!.id, 'cancelled'), 'Cancel this negotiation?')">Cancel negotiation</button>
      <button v-else type="button" class="ws-link-danger" :disabled="busy" @click="finish(() => repo.remove(d!.id), 'Delete this cancelled deal?')">Delete deal</button>
    </template>
  </AppDrawer>
</template>

<style scoped>
.line { display: flex; justify-content: space-between; align-items: center; gap: 12px; padding-bottom: 8px; border-bottom: 1px solid var(--color-border); }
</style>
