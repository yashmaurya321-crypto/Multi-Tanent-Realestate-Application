<script setup lang="ts">
import type { Customer } from '~/types/api'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const canWrite = can('customers.write')
const canDelete = can('customers.delete')

const list = useCustomerList(orgId)
const action = useAsyncAction(list.refresh)
const editor = useCustomerEditor(orgId, action)
const notes = useCustomerHistory(orgId, action)

const { text, data, error, search, page, pages, go } = list
const { busy, message } = action
const { form, selected, open, saved, close, save } = editor
const { history, note, addNote } = notes

function show(c: Customer | null) {
  editor.show(c)
  notes.open(c?.id ?? null)
}

watch(selected, (c) => { if (c) notes.track(c.id) })

function remove(c: Customer) {
  if (confirm(`Delete ${c.name}? Their history and leads are deleted too.`)) editor.remove(c)
}

useEscapeKey(close)
await list.ready
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
        <h1>Customers</h1>
        <p class="text-muted">{{ data?.total ?? 0 }} customers</p>
      </div>
      <button v-if="canWrite" type="button" class="btn btn-primary" @click="show(null)">Add customer</button>
    </header>

    <form class="ws-toolbar" @submit.prevent="search">
      <input v-model="text" class="input ws-search" aria-label="Search customers" placeholder="Search by name, phone, email or preference">
      <button class="btn btn-outline">Search</button>
    </form>

    <p v-if="!open && (message || error)" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>

    <section class="card list">
      <div v-if="data?.items.length" class="ws-row ws-row-head" aria-hidden="true">
        <span>Customer</span><span>Phone</span><span>Preferences</span><span />
      </div>
      <div v-for="c in data?.items" :key="c.id" class="ws-row">
        <div class="ws-who">
          <span class="ws-avatar" aria-hidden="true">{{ initialsOf(c.name) }}</span>
          <div class="clip">
            <button type="button" class="name clip" @click="show(c)">{{ c.name }}</button>
            <small class="text-muted">{{ c.email || 'No email' }}</small>
          </div>
        </div>
        <a :href="`tel:${c.phone}`">{{ c.phone }}</a>
        <span class="clip text-muted" :title="c.preferences ?? ''">{{ c.preferences || '–' }}</span>
        <div class="ws-row-actions">
          <button type="button" class="btn btn-soft btn-sm" @click="show(c)">Open</button>
          <button v-if="canDelete" type="button" class="ws-link-danger" :disabled="busy" @click="remove(c)">Delete</button>
        </div>
      </div>
      <div v-if="!data?.items.length && !error" class="ws-empty">
        <h2>No customers found</h2>
        <p class="text-muted">Try a different search or add a customer.</p>
      </div>
    </section>

    <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
      <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="go(page - 1)">Previous</button>
      <span>Page {{ page }} of {{ pages }}</span>
      <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="go(page + 1)">Next</button>
    </nav>

    <Teleport to="body">
      <div v-if="open" class="ws-overlay" @mousedown.self="close">
        <section class="ws-drawer" role="dialog" aria-modal="true" aria-labelledby="drawer-title">
          <header>
            <h2 id="drawer-title">{{ selected ? 'Customer profile' : 'New customer' }}</h2>
            <button type="button" class="btn btn-outline btn-sm" @click="close">Close</button>
          </header>
          <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>
          <p v-if="saved" class="alert alert-success" role="status">Customer saved.</p>

          <form @submit.prevent="save">
            <fieldset class="ws-form" :disabled="!canWrite">
              <label class="ws-wide">Name<input v-model.trim="form.name" class="input" required maxlength="120"></label>
              <label>Phone<input v-model.trim="form.phone" class="input" type="tel" required maxlength="20"></label>
              <label>Email<input v-model.trim="form.email" class="input" type="email" maxlength="254"></label>
              <label class="ws-wide">Property preferences<textarea v-model.trim="form.preferences" class="input" rows="3" maxlength="2000" placeholder="2 BHK in Virar, up to ₹45 lakh, near station" /></label>
              <button v-if="canWrite" class="btn btn-primary ws-wide" :disabled="busy">Save customer</button>
            </fieldset>
          </form>

          <template v-if="selected">
            <h2>Interaction history</h2>
            <form v-if="canWrite" class="note" @submit.prevent="addNote">
              <textarea v-model.trim="note" class="input" rows="3" required maxlength="4000" aria-label="New note" placeholder="Called, wants to visit on Sunday" />
              <button class="btn btn-soft" :disabled="busy">Add note</button>
            </form>
            <p v-if="!history.length" class="text-muted">{{ busy ? 'Loading…' : 'No notes yet.' }}</p>
            <ol v-else class="timeline">
              <li v-for="i in history" :key="i.id">
                <small class="text-muted">{{ formatDateTime(i.createdAt) }}</small>
                <p>{{ i.notes }}</p>
              </li>
            </ol>
          </template>
        </section>
      </div>
    </Teleport>
  </div>
</template>

<style scoped>
.list { overflow: hidden; }
.ws-row { grid-template-columns: minmax(0, 1.4fr) minmax(0, .8fr) minmax(0, 1.6fr) 150px; }
.ws-who small { display: block; overflow: hidden; text-overflow: ellipsis; }
.clip { min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.name { display: block; max-width: 100%; padding: 0; font-weight: 600; color: var(--color-heading); background: none; border: 0; cursor: pointer; }
.name:hover { color: var(--color-primary); }
.name:focus-visible { outline-offset: -2px; }

.note { display: flex; flex-direction: column; align-items: flex-end; gap: 10px; }
.timeline { margin: 0 0 0 5px; padding: 0 0 0 20px; list-style: none; border-left: 2px solid var(--color-border); }
.timeline li { position: relative; padding-bottom: 20px; }
.timeline li::before { content: ""; position: absolute; top: 5px; left: -26px; width: 10px; height: 10px; background: var(--color-primary); border-radius: 50%; box-shadow: 0 0 0 3px var(--color-card); }
.timeline p { white-space: pre-wrap; overflow-wrap: anywhere; }

@media (max-width: 720px) {
  .ws-row { grid-template-columns: minmax(0, 1fr); gap: 10px; }
}
</style>
