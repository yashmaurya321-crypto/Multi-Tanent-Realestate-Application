<script setup lang="ts">
interface Organization { id: string, tenantId: string, role: string, name: string, city: string | null, phone: string | null }

const { data: access } = useAccess()
const { organizationId: orgId, role } = access.value!
const { $api } = useNuxtApp()
const base = `/api/orgs/${orgId}/organizations`

const request = useAsyncData(`organizations-${orgId}`, () => $api<Organization[]>(base))
const { data, error, pending, refresh } = request

const form = reactive({ name: '', city: '', phone: '' })
const { busy, message, notice, run } = useAsyncAction()

const create = () => run(async () => {
  await $api(base, { method: 'POST', body: { ...form } })
  Object.assign(form, { name: '', city: '', phone: '' })
  await refresh()
}, { done: 'Organization created.' })

const ownsAgency = computed(() => data.value?.some(o => o.role === 'owner') ?? true)

const initials = (name: string) =>
  name.trim().split(/\s+/).slice(0, 2).map(word => word.charAt(0)).join('').toUpperCase()

await request
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
        <h1>Agency</h1>
        <p class="text-muted">Switch between your organizations<template v-if="role === 'owner'"> or add a new one</template>.</p>
      </div>
    </header>

    <p v-if="error || message" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>
    <p v-if="notice" class="alert alert-success" role="status">{{ notice }}</p>

    <div class="layout">
      <section class="card directory" aria-labelledby="org-list-title" :aria-busy="pending">
        <div class="panel-head">
          <h2 id="org-list-title">Organizations</h2>
          <span v-if="data" class="text-muted">{{ data.length }}</span>
        </div>

        <ul v-if="data?.length" class="rows">
          <li v-for="o in data" :key="o.id" class="ws-row" :class="{ current: o.id === orgId }">
            <span class="ws-avatar" aria-hidden="true">{{ initials(o.name) }}</span>
            <div class="identity">
              <strong>{{ o.name }}</strong>
              <span class="text-muted"><span class="role">{{ o.role }}</span> · {{ o.city || 'City not added' }}</span>
            </div>
            <span class="phone text-muted">{{ o.phone || '' }}</span>
            <div class="action">
              <span v-if="o.id === orgId" class="badge badge-primary">Current</span>
              <NuxtLink
                v-else
                class="btn btn-soft btn-sm"
                :to="workspacePath(o.tenantId, o.id, 'home')"
                :aria-label="`Open ${o.name}`"
              >
                Open
              </NuxtLink>
            </div>
          </li>
        </ul>

        <p v-else-if="pending" class="ws-empty text-muted">Loading organizations…</p>
        <p v-else-if="!error" class="ws-empty text-muted">No organizations yet.</p>
      </section>

      <form v-if="role === 'owner'" class="card create" @submit.prevent="create">
        <div class="panel-head">
          <h2>New organization</h2>
        </div>

        <fieldset class="fields" :disabled="busy">
          <label class="field">
            <span class="label">Name</span>
            <input v-model.trim="form.name" class="input" required minlength="2" maxlength="120" autocomplete="organization">
          </label>
          <label class="field">
            <span class="label">City <span class="optional">(optional)</span></span>
            <input v-model.trim="form.city" class="input" maxlength="100" autocomplete="address-level2">
          </label>
          <label class="field">
            <span class="label">Phone <span class="optional">(optional)</span></span>
            <input v-model.trim="form.phone" class="input" type="tel" maxlength="20" autocomplete="tel">
          </label>
          <button type="submit" class="btn btn-primary btn-block">
            {{ busy ? 'Creating…' : 'Create organization' }}
          </button>
        </fieldset>
      </form>

      <section v-else-if="!ownsAgency" class="card create">
        <div class="panel-head">
          <h2>Your own agency</h2>
        </div>
        <div class="fields">
          <p class="text-muted">Start an agency you own. You keep your current role here.</p>
          <NuxtLink class="btn btn-primary btn-block" :to="{ path: '/onboarding', query: { new: '1' } }">Create your own agency</NuxtLink>
        </div>
      </section>
    </div>
  </div>
</template>

<style scoped>
.layout { display: flex; flex-wrap: wrap; align-items: flex-start; gap: 20px; }
.directory { flex: 999 1 440px; min-width: 0; overflow: hidden; }
.create { flex: 1 1 300px; }

.panel-head { display: flex; justify-content: space-between; align-items: center; gap: 8px; padding: 18px 20px; border-bottom: 1px solid var(--color-border); }

.rows { margin: 0; padding: 0; list-style: none; }
.ws-row { grid-template-columns: 38px minmax(0, 1fr) auto 76px; }
.current .ws-avatar { color: #fff; background: var(--color-primary); }
.identity { display: flex; flex-direction: column; min-width: 0; }
.identity strong, .identity span { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.identity strong { font-weight: 600; color: var(--color-heading); }
.identity span { font-size: 13px; }
.role { text-transform: capitalize; }
.phone { font-variant-numeric: tabular-nums; }
.action { justify-self: end; }

.fields { display: flex; flex-direction: column; gap: 16px; min-width: 0; margin: 0; padding: 20px; border: 0; }
.field .label { margin-bottom: 6px; }
.optional { font-weight: 400; color: var(--color-muted); }

@media (max-width: 520px) {
  .ws-row { grid-template-columns: 38px minmax(0, 1fr) auto; }
  .phone { display: none; }
}
</style>
