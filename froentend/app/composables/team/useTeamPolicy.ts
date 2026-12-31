import type { Access, MemberRole, TeamMember } from '~/types/api'

const MANAGEABLE: Partial<Record<MemberRole, MemberRole[]>> = {
  owner: ['admin', 'broker', 'employee'],
  admin: ['broker', 'employee'],
}

export function useTeamPolicy(access: Access, canManage: boolean) {
  const assignableRoles = MANAGEABLE[access.role] ?? []
  const isEditable = (m: TeamMember) => canManage && m.id !== access.memberId && assignableRoles.includes(m.role)
  return { canManage, assignableRoles, isEditable }
}
