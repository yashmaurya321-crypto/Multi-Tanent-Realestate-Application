<script setup lang="ts">
import type { SiteVisit } from '~/types/api'

const props = defineProps<{ visit: SiteVisit, editable: boolean, deletable: boolean, busy: boolean }>()
const emit = defineEmits<{ reschedule: [], record: [], remove: [] }>()

const time = computed(() => new Date(props.visit.scheduledAt)
  .toLocaleTimeString('en-IN', { timeStyle: 'short', timeZone: 'Asia/Kolkata' }))
const upcoming = computed(() => props.visit.status === 'scheduled' && new Date(props.visit.scheduledAt) > new Date())
const reminder = computed(() => whatsappLink(props.visit.leadPhone ?? '',
  `Hello ${props.visit.leadName}, a reminder of your visit to ${props.visit.propertyTitle} on ${formatDateTime(props.visit.scheduledAt)}.`))
</script>

<template>
  <article class="visit">
    <strong class="time">{{ time }}</strong>
    <div class="info">
      <p class="title">{{ visit.propertyTitle }}<span class="text-muted">, {{ visit.propertyCity }}</span></p>
      <p class="person">{{ visit.leadName }} <a v-if="visit.leadPhone" :href="`tel:${visit.leadPhone}`">{{ visit.leadPhone }}</a></p>
      <p class="text-muted">{{ visit.assigneeName || (visit.assignedTo ? 'Another team member' : 'No broker yet') }}</p>
      <p v-if="visit.feedback" class="feedback">{{ visit.feedback }}</p>
    </div>
    <div class="side">
      <span class="badge status" :class="visit.status">{{ humanize(visit.status) }}</span>
      <a v-if="upcoming && visit.leadPhone" class="btn btn-outline btn-sm" :href="reminder" target="_blank" rel="noopener">Send WhatsApp reminder</a>
      <button v-if="editable && visit.status === 'scheduled'" type="button" class="btn btn-outline btn-sm" :disabled="busy" @click="emit('reschedule')">Reschedule</button>
      <button v-if="editable && (visit.status === 'scheduled' || visit.status === 'completed')" type="button" class="btn btn-soft btn-sm" :disabled="busy" @click="emit('record')">
        {{ visit.status === 'completed' ? 'Edit feedback' : 'Record outcome' }}
      </button>
      <button v-if="deletable" type="button" class="ws-link-danger" :disabled="busy" @click="emit('remove')">Delete</button>
    </div>
  </article>
</template>

<style scoped>
.visit { display: grid; grid-template-columns: 92px minmax(0, 1fr) auto; gap: 20px; align-items: center; padding: 18px 20px; border-top: 1px solid var(--color-border); transition: background var(--transition); }
.visit:hover { background: var(--color-bg); }
.time { align-self: start; font-size: 16px; font-weight: 600; line-height: 1.4; white-space: nowrap; color: var(--color-heading); font-variant-numeric: tabular-nums; }
.info { display: flex; flex-direction: column; gap: 2px; min-width: 0; overflow-wrap: anywhere; }
.title { font-size: 15px; font-weight: 600; color: var(--color-heading); }
.title span { font-weight: 400; }
.person a { margin-left: 6px; }
.feedback { margin-top: 8px; padding-left: 12px; white-space: pre-wrap; border-left: 2px solid var(--color-border); }
.side { display: flex; flex-wrap: wrap; justify-content: flex-end; align-items: center; gap: 8px; }
.status { margin-right: 6px; text-transform: capitalize; }
.scheduled { color: var(--color-info); background: var(--color-info-bg); }
.completed { color: var(--color-success); background: var(--color-success-bg); }
.cancelled, .no_show { color: var(--color-muted); background: var(--ws-sunken); }
@media (max-width: 960px) {
  .visit { grid-template-columns: minmax(0, 1fr); gap: 10px; }
  .side { justify-content: flex-start; }
}
</style>
