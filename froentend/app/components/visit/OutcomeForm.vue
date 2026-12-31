<script setup lang="ts">
import type { SiteVisit, VisitStatus } from '~/types/api'

const props = defineProps<{ visit: SiteVisit, busy: boolean }>()
const emit = defineEmits<{ save: [] }>()
const outcome = defineModel<{ status: VisitStatus, feedback: string }>({ required: true })

const past = computed(() => new Date(props.visit.scheduledAt) <= new Date())
watchEffect(() => { if (!past.value) outcome.value.status = 'cancelled' })
</script>

<template>
  <form @submit.prevent="emit('save')">
    <fieldset class="ws-form" :disabled="busy">
      <label class="ws-wide">Outcome
        <select v-model="outcome.status" class="input" :disabled="visit.status === 'completed'">
          <option value="completed" :disabled="!past">Completed</option>
          <option value="no_show" :disabled="!past">Customer did not come</option>
          <option value="cancelled">Cancelled</option>
        </select>
      </label>
      <label class="ws-wide">Customer feedback
        <textarea v-model.trim="outcome.feedback" class="input" rows="4" maxlength="2000" placeholder="Liked the layout, wants a lower price" />
      </label>
      <button class="btn btn-primary ws-wide">Save outcome</button>
    </fieldset>
  </form>
</template>
