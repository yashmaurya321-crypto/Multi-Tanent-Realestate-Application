<script setup lang="ts">
import type { SiteVisit } from '~/types/api'
import type { VisitView } from '~/composables/visits/useVisitList'

const { data: access, can } = useAccess()
const { organizationId: orgId, role } = access.value!
const canWrite = can('visits.write')
const canDelete = can('visits.delete')

const list = useVisitList(orgId)
const reminders = useVisitReminders()
const action = useAsyncAction(() => Promise.all([list.refresh(), reminders.load(orgId)]))
const editor = useVisitEditor(orgId, action)
const { brokers } = useBrokers(orgId)

const { data, error, view, days, page, pages, go } = list
const { busy, message, notice } = action
const { mode, selected, form, outcome, leadOptions, propertyOptions, schedule, record, close } = editor

const tabs: [VisitView, string][] = [['upcoming', 'Upcoming'], ['overdue', 'Needs outcome'], ['history', 'History']]
const empty: Record<VisitView, string> = {
  upcoming: 'No visits are scheduled.',
  overdue: 'Every past visit has an outcome.',
  history: 'Finished and cancelled visits appear here.',
}

function remove(visit: SiteVisit) {
  if (confirm('Delete this visit and its feedback?')) editor.remove(visit)
}

const route = useRoute()
onMounted(() => {
  const lead = route.query.lead
  if (canWrite && typeof lead === 'string') {
    schedule(null, lead)
    navigateTo({ query: {} }, { replace: true })
  }
})

await list.ready
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
        <h1>Site visits</h1>
        <p class="text-muted">{{ reminders.summary.value }}</p>
      </div>
      <button v-if="canWrite" type="button" class="btn btn-primary" @click="schedule(null)">Schedule visit</button>
    </header>

    <div class="ws-seg" role="group" aria-label="Show visits">
      <button v-for="[key, label] in tabs" :key="key" type="button" :class="{ active: view === key }" :aria-pressed="view === key" @click="list.show(key)">
        {{ label }}<template v-if="key === 'overdue' && reminders.data.value?.overdueCount"> ({{ reminders.data.value.overdueCount }})</template>
      </button>
    </div>

    <p v-if="mode === 'closed' && (message || error)" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>
    <p v-if="mode === 'closed' && notice" class="alert alert-success" role="status">{{ notice }}</p>

    <section v-for="[day, visits] in days" :key="day" class="card">
      <h2>{{ day }}</h2>
      <VisitRow
        v-for="v in visits" :key="v.id" :visit="v" :editable="canWrite" :deletable="canDelete" :busy="busy"
        @reschedule="schedule(v)" @record="record(v)" @remove="remove(v)"
      />
    </section>
    <div v-if="!days.length && !error" class="card ws-empty">
      <p class="text-muted">{{ empty[view] }}</p>
    </div>

    <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
      <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="go(page - 1)">Previous</button>
      <span>Page {{ page }} of {{ pages }}</span>
      <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="go(page + 1)">Next</button>
    </nav>

    <AppDrawer v-if="mode !== 'closed'" :title="mode === 'outcome' ? 'Visit outcome' : selected ? 'Reschedule visit' : 'New visit'" @close="close">
      <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>
      <VisitScheduleForm
        v-if="mode === 'schedule'" v-model="form" :leads="leadOptions" :properties="propertyOptions" :brokers="brokers"
        :rescheduling="!!selected" :assignable="role !== 'broker'" :busy="busy" @save="editor.saveSchedule"
      />
      <VisitOutcomeForm v-else v-model="outcome" :visit="selected!" :busy="busy" @save="editor.saveOutcome" />
    </AppDrawer>
  </div>
</template>

<style scoped>
.card { overflow: hidden; }
.card > h2 { padding: 14px 20px; font-size: 15px; background: var(--color-bg); }
</style>
