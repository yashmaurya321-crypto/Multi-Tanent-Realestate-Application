<script setup lang="ts">
import { STAGES } from '~/config/pipeline'
import type { Lead, LeadStatus } from '~/types/api'

const props = defineProps<{ lead: Lead, editable: boolean, busy: boolean }>()
const emit = defineEmits<{ open: [], move: [status: LeadStatus] }>()

const moves = computed(() => STAGES[props.lead.status].next)

function move(event: Event) {
  const select = event.target as HTMLSelectElement
  const status = select.value as LeadStatus
  select.value = ''
  emit('move', status)
}

function drag(event: DragEvent) {
  event.dataTransfer?.setData('text/plain', props.lead.id)
}
</script>

<template>
  <article class="lead" :draggable="editable" @dragstart="drag">
    <button type="button" class="name" @click="emit('open')">{{ lead.contactName }}</button>
    <a class="phone" :href="`tel:${lead.contactPhone}`">{{ lead.contactPhone }}</a>
    <p v-if="lead.requirement" class="req">{{ lead.requirement }}</p>
    <p v-if="lead.budget" class="budget">{{ formatMoney(lead.budget) }}</p>
    <footer>
      <span class="text-muted">{{ lead.assigneeName || (lead.assignedTo ? 'Another team member' : 'Unassigned') }}</span>
      <span v-if="lead.customerId" class="badge badge-primary">Customer</span>
    </footer>
    <select v-if="editable && moves.length" class="move" :disabled="busy" :aria-label="`Move ${lead.contactName}`" @change="move">
      <option value="">Move to…</option>
      <option v-for="s in moves" :key="s" :value="s">{{ STAGES[s].label }}</option>
    </select>
  </article>
</template>

<style scoped>
.lead { display: flex; flex-direction: column; gap: 6px; min-width: 0; padding: 14px; background: var(--color-card); border: 1px solid var(--color-border); border-radius: var(--radius-sm); overflow-wrap: anywhere; transition: border-color var(--transition), box-shadow var(--transition); }
.lead:hover { border-color: var(--color-placeholder); box-shadow: var(--shadow-sm); }
.lead[draggable="true"] { cursor: grab; }
.lead[draggable="true"]:active { cursor: grabbing; }
.name { padding: 0; font: inherit; font-size: 15px; font-weight: 600; line-height: 1.3; text-align: left; color: var(--color-heading); background: none; border: 0; cursor: pointer; }
.name:hover { color: var(--color-primary); }
.phone { align-self: flex-start; font-size: 13px; font-variant-numeric: tabular-nums; }
.req { display: -webkit-box; overflow: hidden; font-size: 13px; -webkit-line-clamp: 2; -webkit-box-orient: vertical; }
.budget { font-weight: 600; color: var(--color-heading); font-variant-numeric: tabular-nums; }
footer { display: flex; justify-content: space-between; align-items: center; gap: 8px; margin-top: 4px; padding-top: 10px; font-size: 13px; border-top: 1px solid var(--color-border); }
.move { width: 100%; height: 32px; margin-top: 4px; padding: 0 8px; font: inherit; font-size: 13px; color: var(--color-text); background: var(--color-bg); border: 1px solid var(--color-border); border-radius: var(--radius-sm); cursor: pointer; }
.move:hover:not(:disabled) { border-color: var(--color-primary); }
.move:focus-visible { outline: 2px solid var(--color-primary); outline-offset: 1px; }
</style>
