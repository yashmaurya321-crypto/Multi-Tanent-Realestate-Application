import type { MyInvitation } from '~/types/api'
import type { MyInvitationRepository } from '~/types/ports'

export function useInvitationPage(
  id: string,
  auth = useAuth(),
  repository: MyInvitationRepository = useMyInvitationRepository(),
) {
  const state = ref<'loading' | 'signed-out' | 'ready' | 'unavailable' | 'error'>('loading')
  const invite = ref<MyInvitation>()
  const email = ref('')
  const loadError = ref('')

  onMounted(async () => {
    const sessionEmail = await auth.sessionEmail()
    if (sessionEmail === null) {
      state.value = 'signed-out'
      return
    }
    email.value = sessionEmail
    try {
      invite.value = (await repository.mine()).find(i => i.id === id)
      state.value = invite.value ? 'ready' : 'unavailable'
    }
    catch (e) {
      loadError.value = apiError(e)
      state.value = 'error'
    }
  })

  async function useAnotherAccount() {
    await auth.logout().catch(() => {})
    state.value = 'signed-out'
  }

  return { state, invite, email, loadError, useAnotherAccount }
}
