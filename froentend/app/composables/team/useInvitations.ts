import type { Invitation, MemberRole } from '~/types/api'
import type { InvitationRepository } from '~/types/ports'

export function useInvitations(orgId: string, canManage: boolean, repository: InvitationRepository = useInvitationRepository(orgId)) {
  const request = useAsyncData(`invites-${orgId}`, async () => canManage ? await repository.list() : [])
  const { data: invites, error, refresh } = request
  const form = reactive({ email: '', role: 'broker' as MemberRole, commissionPct: 0 })

  async function create() {
    await repository.create({ ...form, commissionPct: form.role === 'broker' ? form.commissionPct || 0 : 0 })
    form.email = ''
  }
  const revoke = (i: Invitation) => repository.revoke(i.id)

  return { invites, error, refresh, form, create, revoke, ready: request }
}
