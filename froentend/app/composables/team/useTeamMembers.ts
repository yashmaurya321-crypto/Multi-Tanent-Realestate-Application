import type { MemberRole, TeamMember } from '~/types/api'
import type { MemberChanges, TeamRepository } from '~/types/ports'

export type RoleFilter = 'all' | MemberRole

export function useTeamMembers(orgId: string, repository: TeamRepository = useTeamRepository(orgId)) {
  const request = useAsyncData(`team-${orgId}`, () => repository.list())
  const { data: team, error, refresh } = request

  const filter = ref<RoleFilter>('all')
  const matching = (role: RoleFilter) => (team.value ?? []).filter(m => role === 'all' || m.role === role)
  const countOf = (role: RoleFilter) => matching(role).length
  const members = computed(() => matching(filter.value))
  const nameOf = (m: TeamMember) => m.fullName || m.email || 'this person'
  const update = (m: TeamMember, changes: MemberChanges) => repository.update(m.id, changes)

  return { error, refresh, filter, members, countOf, nameOf, update, ready: request }
}
