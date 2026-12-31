<script setup lang="ts">
import type { Invitation, MemberRole, TeamMember } from '~/types/api'
import type { MemberChanges } from '~/types/ports'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const { canManage, assignableRoles: roles, isEditable: editable } = useTeamPolicy(access.value!, can('team.write'))

const team = useTeamMembers(orgId)
const invitations = useInvitations(orgId, canManage)
const action = useAsyncAction(() => Promise.all([team.refresh(), invitations.refresh()]))
const { mailFor, isExpired: expired, copy } = useInvitationLinks(action)

const { error: teamError, filter, members, countOf, nameOf } = team
const { invites, error: invitesError, form } = invitations
const { busy, message, notice } = action

const tabs = [['all', 'All'], ['owner', 'Owners'], ['admin', 'Admins'], ['broker', 'Brokers'], ['employee', 'Employees']] as const

const patch = (m: TeamMember, changes: MemberChanges, done: string) =>
  action.run(() => team.update(m, changes), { done })

function changeRole(m: TeamMember, event: Event) {
  const select = event.target as HTMLSelectElement
  if (!confirm(`Change ${nameOf(m)} from ${m.role} to ${select.value}?`)) {
    select.value = m.role
    return
  }
  patch(m, { role: select.value as MemberRole }, 'Role changed.')
}

function changeCommission(m: TeamMember, event: Event) {
  const input = event.target as HTMLInputElement
  const value = input.valueAsNumber
  if (!(value >= 0 && value <= 100)) {
    input.value = String(m.commissionPct)
    return
  }
  patch(m, { commissionPct: value }, 'Commission saved.')
}

function toggleActive(m: TeamMember) {
  if (m.isActive && !confirm(`Deactivate ${nameOf(m)}? They lose access to this workspace immediately.`)) return
  patch(m, { isActive: !m.isActive }, m.isActive ? 'User deactivated.' : 'User reactivated.')
}

const invite = () => action.run(invitations.create, { done: 'Invitation created. Send the person their link from the list below.' })

function revoke(i: Invitation) {
  if (confirm(`Revoke the invitation for ${i.email}?`))
    action.run(() => invitations.revoke(i), { done: 'Invitation revoked.' })
}

await Promise.all([team.ready, invitations.ready])
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
      <h1>Team</h1>
      <p class="text-muted">{{ countOf('all') }} members<template v-if="canManage">, {{ invites?.length ?? 0 }} pending invitations</template></p>
      </div>
    </header>

    <p v-if="message || teamError || invitesError" class="alert alert-danger" role="alert">{{ message || apiError(teamError || invitesError) }}</p>
    <p v-if="notice" class="alert alert-success" role="status">{{ notice }}</p>

    <form v-if="canManage" class="card invite" @submit.prevent="invite">
      <div class="intro">
        <h2>Invite a teammate</h2>
        <p class="text-muted">They join with the role you choose.</p>
      </div>
      <label class="email">Email<input v-model.trim="form.email" class="input" type="email" required maxlength="254" placeholder="name@company.com"></label>
      <label>Role<select v-model="form.role" class="input"><option v-for="r in roles" :key="r" :value="r">{{ r }}</option></select></label>
      <label v-if="form.role === 'broker'">Commission %<input v-model.number="form.commissionPct" class="input" type="number" min="0" max="100" step="0.01"></label>
      <button class="btn btn-primary" :disabled="busy">Send invite</button>
    </form>

    <nav class="ws-seg" aria-label="Filter by role">
      <button v-for="[value, text] in tabs" :key="value" type="button" :class="{ active: filter === value }" :aria-pressed="filter === value" @click="filter = value">{{ text }} <span>{{ countOf(value) }}</span></button>
    </nav>

    <section class="card list">
      <div class="ws-row ws-row-head member" aria-hidden="true">
        <span>Member</span><span>Role</span><span>Commission %</span><span>Status</span><span />
      </div>
      <div v-for="m in members" :key="m.id" class="ws-row member">
        <div class="ws-who">
          <span class="ws-avatar" aria-hidden="true">{{ initialsOf(nameOf(m)) }}</span>
          <div class="clip">
            <strong>{{ m.fullName || '–' }}</strong>
            <small class="text-muted">{{ m.email }}</small>
          </div>
        </div>
        <div data-label="Role">
          <select v-if="editable(m)" class="input input-sm" :value="m.role" :disabled="busy" :aria-label="`Role of ${nameOf(m)}`" @change="changeRole(m, $event)">
            <option v-for="r in roles" :key="r" :value="r">{{ r }}</option>
          </select>
          <span v-else class="cap">{{ m.role }}</span>
        </div>
        <div data-label="Commission %">
          <input v-if="editable(m) && m.role === 'broker'" class="input input-sm" type="number" min="0" max="100" step="0.01" :value="m.commissionPct" :disabled="busy" :aria-label="`Commission of ${nameOf(m)}`" @change="changeCommission(m, $event)">
          <span v-else>{{ m.role === 'broker' ? m.commissionPct : '–' }}</span>
        </div>
        <div><span class="badge" :class="m.isActive ? 'badge-success' : 'badge-danger'">{{ m.isActive ? 'Active' : 'Deactivated' }}</span></div>
        <div class="ws-row-actions">
          <button v-if="editable(m)" type="button" class="btn btn-outline btn-sm" :disabled="busy" @click="toggleActive(m)">{{ m.isActive ? 'Deactivate' : 'Reactivate' }}</button>
        </div>
      </div>
      <p v-if="!members.length" class="ws-empty text-muted">No one with this role yet.</p>
    </section>

    <template v-if="canManage">
      <h2>Pending invitations</h2>
      <section class="card list">
        <p v-if="!invites?.length" class="ws-empty text-muted">No pending invitations.</p>
        <div v-for="i in invites" :key="i.id" class="ws-row invitation">
          <div class="clip">
            <strong>{{ i.email }}</strong>
            <small class="text-muted"><span class="cap">{{ i.role }}</span>. {{ expired(i) ? 'Expired, invite again to renew' : `Expires ${formatDate(i.expiresAt)}` }}</small>
          </div>
          <div class="ws-row-actions">
            <template v-if="!expired(i)">
              <button type="button" class="btn btn-outline btn-sm" @click="copy(i)">Copy link</button>
              <a class="btn btn-outline btn-sm" :href="mailFor(i)">Email</a>
            </template>
            <button type="button" class="ws-link-danger" :disabled="busy" @click="revoke(i)">Revoke</button>
          </div>
        </div>
      </section>
    </template>
  </div>
</template>

<style scoped>
.invite { display: flex; flex-wrap: wrap; align-items: flex-end; gap: 16px; padding: 20px; }
.intro { flex: 1 1 100%; }
.intro p { margin-top: 2px; }
.invite label { display: flex; flex: 1 1 150px; flex-direction: column; gap: 6px; font-size: 13px; font-weight: 500; color: var(--color-heading); }
.invite label.email { flex: 3 1 240px; }
.invite .input { font-weight: 400; }
select { text-transform: capitalize; }

.list { overflow: hidden; }
.member { grid-template-columns: minmax(0, 2fr) minmax(0, 1fr) minmax(0, .8fr) minmax(0, .8fr) 120px; }
.invitation { grid-template-columns: minmax(0, 1fr) auto; }
.input-sm { max-width: 140px; }
.clip { min-width: 0; }
.clip strong, .clip small { display: block; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; }
.clip strong { font-weight: 600; color: var(--color-heading); }
.cap { text-transform: capitalize; }

@media (max-width: 720px) {
  .member, .invitation { grid-template-columns: minmax(0, 1fr); gap: 10px; }
  [data-label]::before { content: attr(data-label); display: block; margin-bottom: 2px; font-size: 13px; color: var(--color-muted); }
}
</style>
