import type { Invitation, TeamMember } from '~/types/api'
import type { InvitationRepository, TeamRepository } from '~/types/ports'

export function useTeamRepository(orgId: string): TeamRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/team`
  return {
    list: () => $api<TeamMember[]>(base),
    update: async (id, body) => { await $api(`${base}/${id}`, { method: 'PATCH', body }) },
  }
}

export function useInvitationRepository(orgId: string): InvitationRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/invitations`
  return {
    list: () => $api<Invitation[]>(base),
    create: async (body) => { await $api(base, { method: 'POST', body }) },
    revoke: async (id) => { await $api(`${base}/${id}`, { method: 'DELETE' }) },
  }
}
