<script setup lang="ts">
import type { Broker } from '~/types/api'

defineProps<{ leads: Option[], properties: Option[], brokers: Broker[], rescheduling: boolean, assignable: boolean, busy: boolean }>()
const emit = defineEmits<{ save: [] }>()
const form = defineModel<VisitForm>({ required: true })

const earliest = toLocalInput(new Date().toISOString())
</script>

<template>
  <form @submit.prevent="emit('save')">
    <fieldset class="ws-form" :disabled="busy">
      <label class="ws-wide">Lead
        <select v-model="form.leadId" class="input" required :disabled="rescheduling">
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
      <label>Date and time<input v-model="form.when" class="input" type="datetime-local" required :min="rescheduling ? undefined : earliest"></label>
      <label v-if="assignable">Broker
        <select v-model="form.assignedTo" class="input">
          <option value="">{{ rescheduling ? 'No broker' : 'Same as the lead' }}</option>
          <option v-if="form.assignedTo && !brokers.some(b => b.id === form.assignedTo)" :value="form.assignedTo">Current assignee</option>
          <option v-for="b in brokers" :key="b.id" :value="b.id">{{ b.name }}</option>
        </select>
      </label>
      <button class="btn btn-primary ws-wide">{{ rescheduling ? 'Reschedule visit' : 'Schedule visit' }}</button>
    </fieldset>
  </form>
</template>
