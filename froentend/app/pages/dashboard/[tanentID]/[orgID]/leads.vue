<script setup lang="ts">
import { STAGES } from '~/config/pipeline'
import type { Lead, LeadStatus } from '~/types/api'

const { data: access, can } = useAccess()
const { tenantId, organizationId: orgId, memberId, role } = access.value!
const canWrite = can('leads.write')
const canDelete = can('leads.delete')
const isBroker = role === 'broker'
const editable = (lead: Lead) => canWrite && (!isBroker || lead.assignedTo === memberId)

const board = useLeadBoard(orgId)
const action = useAsyncAction(board.refresh)
const editor = useLeadEditor(orgId, action)
const { brokers } = useBrokers(orgId)
const { visits } = useLeadVisits(orgId, () => editor.open.value ? editor.selected.value?.id : undefined)

const { filters, data, error, columns, search, page, pages, go } = board
const { busy, message, notice } = action
const { form, selected, open, show, close, save } = editor

const conversionRate = computed(() => {
  const s = data.value?.summary
  return s?.total ? Math.round(s.converted / s.total * 100) : 0
})

const openSale = (lead: Lead) =>
  navigateTo({ path: workspacePath(tenantId, orgId, 'sales'), query: { lead: lead.id } })

async function move(lead: Lead, status: LeadStatus) {
  if (status === 'negotiation') {
    await editor.negotiate(lead)
    if (message.value) return
    if (can('deals.write')) return openSale(lead)
    message.value = 'Lead moved to Negotiation and converted to a customer. Ask your agency owner or admin to add the sale.'
    return
  }
  if (status !== 'won') return editor.move(lead, status)
  if (can('deals.write')) return openSale(lead)
  message.value = 'Ask your agency owner or admin to complete the sale on the Sales page.'
}

function drop(event: DragEvent, status: LeadStatus) {
  const id = event.dataTransfer?.getData('text/plain')
  const lead = data.value?.items.find(l => l.id === id)
  if (lead && !busy.value && editable(lead) && STAGES[lead.status].next.includes(status)) move(lead, status)
}

function remove(lead: Lead) {
  if (confirm(`Delete the lead for ${lead.contactName}? Its site visits are deleted too.`)) editor.remove(lead)
}

await board.ready
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
        <h1>Leads</h1>
        <p class="text-muted">{{ data?.summary.total ?? 0 }} leads, {{ conversionRate }}% converted to customers</p>
      </div>
      <button v-if="canWrite" type="button" class="btn btn-primary" @click="show(null)">Add lead</button>
    </header>

    <form class="ws-toolbar" @submit.prevent="search">
      <input v-model.trim="filters.q" class="input ws-search" aria-label="Search leads" placeholder="Search name, phone or requirement">
      <select v-if="!isBroker" v-model="filters.broker" class="input" aria-label="Filter by broker">
        <option value="">All brokers</option>
        <option value="unassigned">Unassigned</option>
        <option v-for="b in brokers" :key="b.id" :value="b.id">{{ b.name }}</option>
      </select>
      <button class="btn btn-outline">Search</button>
    </form>

    <p v-if="!open && (message || error)" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>

    <div class="board">
      <section v-for="col in columns" :key="col.status" class="column" :aria-label="STAGES[col.status].label" @dragover.prevent @drop.prevent="drop($event, col.status)">
        <h2><i class="ws-dot st" :class="`st-${col.status}`" aria-hidden="true" />{{ STAGES[col.status].label }} <span class="count">{{ data?.summary.byStatus[col.status] ?? 0 }}</span></h2>
        <LeadCard v-for="lead in col.leads" :key="lead.id" :lead="lead" :editable="editable(lead)" :busy="busy" @open="show(lead)" @move="move(lead, $event)" />
        <p v-if="!col.leads.length" class="text-muted none">No leads here.</p>
      </section>
    </div>

    <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
      <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="go(page - 1)">Newer</button>
      <span>Page {{ page }} of {{ pages }}</span>
      <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="go(page + 1)">Older</button>
    </nav>

    <AppDrawer v-if="open" :title="selected ? selected.contactName : 'New lead'" @close="close">
      <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>
      <p v-if="notice" class="alert alert-success" role="status">{{ notice }}</p>

      <LeadActions
        v-if="selected"
        :lead="selected" :brokers="brokers" :visits="visits" :busy="busy"
        :editable="editable(selected)" :assignable="canWrite && !isBroker"
        :visits-path="workspacePath(tenantId, orgId, 'site-visits')"
        :customers-path="workspacePath(tenantId, orgId, 'customers')"
        @move="move(selected!, $event)" @assign="editor.assign(selected!, $event)" @convert="editor.convert(selected!)"
      />

      <form @submit.prevent="save">
        <fieldset class="ws-form" :disabled="selected ? !editable(selected) : !canWrite">
          <label class="ws-wide">Name<input v-model.trim="form.contactName" class="input" required maxlength="120"></label>
          <label>Phone<input v-model.trim="form.contactPhone" class="input" type="tel" required maxlength="20"></label>
          <label>Email<input v-model.trim="form.contactEmail" class="input" type="email" maxlength="254"></label>
          <label>Budget (₹)<input v-model.number="form.budget" class="input" type="number" min="0"></label>
          <label>Source<input v-model.trim="form.source" class="input" maxlength="100" placeholder="Website, referral, walk-in"></label>
          <label class="ws-wide">Requirement<textarea v-model.trim="form.requirement" class="input" rows="3" maxlength="2000" placeholder="2 BHK in Virar, near the station" /></label>
          <button class="btn btn-primary ws-wide" :disabled="busy">{{ selected ? 'Save details' : 'Add lead' }}</button>
        </fieldset>
      </form>

      <button v-if="selected && canDelete" type="button" class="ws-link-danger" :disabled="busy" @click="remove(selected)">Delete lead</button>
    </AppDrawer>
  </div>
</template>

<style scoped>
.board { display: grid; grid-auto-flow: column; grid-auto-columns: minmax(248px, 1fr); gap: 14px; align-items: stretch; padding-bottom: 12px; overflow-x: auto; scrollbar-width: thin; }
.column { display: flex; flex-direction: column; gap: 10px; min-height: 420px; padding: 12px; background: var(--ws-sunken); border-radius: var(--radius-md); }
.column h2 { display: flex; align-items: center; gap: 8px; padding: 2px 4px 4px; font-size: 14px; }
.count { margin-left: auto; font-weight: 500; color: var(--color-muted); font-variant-numeric: tabular-nums; }
.none { padding: 20px 4px; font-size: 13px; text-align: center; }
</style>
