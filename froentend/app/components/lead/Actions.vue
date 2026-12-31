<script setup lang="ts">
import { STAGES } from '~/config/pipeline'
import type { Broker, Lead, LeadStatus, SiteVisit } from '~/types/api'

defineProps<{
  lead: Lead
  brokers: Broker[]
  visits: SiteVisit[]
  editable: boolean
  assignable: boolean
  busy: boolean
  visitsPath: string
  customersPath: string
}>()
const emit = defineEmits<{ move: [status: LeadStatus], assign: [brokerId: string | null], convert: [] }>()

const value = (e: Event) => (e.target as HTMLSelectElement).value
</script>

<template>
  <div class="ws-form">
    <label>Stage
      <select class="input" :value="lead.status" :disabled="!editable || busy || !STAGES[lead.status].next.length" @change="emit('move', value($event) as LeadStatus)">
        <option :value="lead.status">{{ STAGES[lead.status].label }}</option>
        <option v-for="s in STAGES[lead.status].next" :key="s" :value="s">{{ STAGES[s].label }}</option>
      </select>
    </label>
    <label v-if="assignable">Broker
      <select class="input" :value="lead.assignedTo ?? ''" :disabled="busy" @change="emit('assign', value($event) || null)">
        <option value="">Unassigned</option>
        <option v-if="lead.assignedTo && !brokers.some(b => b.id === lead.assignedTo)" :value="lead.assignedTo">Current assignee (not an active broker)</option>
        <option v-for="b in brokers" :key="b.id" :value="b.id">{{ b.name }}</option>
      </select>
    </label>
  </div>

  <div class="convert">
    <template v-if="lead.customerId">
      <p>Customer since {{ formatDate(lead.convertedAt!) }}.</p>
      <NuxtLink :to="customersPath">Open customers</NuxtLink>
    </template>
    <template v-else-if="editable && lead.status !== 'lost'">
      <p>Creates a customer profile, or links the one with this phone number.</p>
      <button type="button" class="btn btn-soft" :disabled="busy" @click="emit('convert')">Convert to customer</button>
    </template>
  </div>

  <section>
    <div class="ws-top">
      <h3>Site visits</h3>
      <NuxtLink v-if="editable && lead.status !== 'won' && lead.status !== 'lost'" :to="{ path: visitsPath, query: { lead: lead.id } }">Schedule a visit</NuxtLink>
    </div>
    <p v-if="!visits.length" class="text-muted">No visits yet.</p>
    <ul v-else>
      <li v-for="v in visits" :key="v.id">
        <strong>{{ formatDateTime(v.scheduledAt) }}</strong>, {{ humanize(v.status) }}
        <div>{{ v.propertyTitle }}</div>
        <p v-if="v.feedback" class="text-muted">{{ v.feedback }}</p>
      </li>
    </ul>
  </section>
</template>

<style scoped>
.convert { display: flex; flex-direction: column; align-items: flex-start; gap: 12px; padding: 16px; background: var(--color-bg); border: 1px solid var(--color-border); border-radius: var(--radius-md); }
ul { margin: 12px 0 0; padding: 0; list-style: none; }
li { padding: 12px 0; border-top: 1px solid var(--color-border); overflow-wrap: anywhere; }
li strong { font-weight: 600; color: var(--color-heading); }
</style>
