import type { MyInvitationRepository } from '~/types/ports'

export function useMyInvitations(repository: MyInvitationRepository = useMyInvitationRepository()) {
  return useAsyncData('my-invitations', () => repository.mine())
}
