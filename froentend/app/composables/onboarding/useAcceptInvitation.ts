import type { MyInvitationRepository, OnboardingRepository } from '~/types/ports'

const toMessage = (e: unknown) => (e as { status?: number }).status === 409
  ? 'You already work for an agency, so you cannot join this one with this account.'
  : apiError(e)

export function useAcceptInvitation(
  action: AsyncAction,
  invitations: MyInvitationRepository = useMyInvitationRepository(),
  onboarding: OnboardingRepository = useOnboardingRepository(),
) {
  return (id: string) => action.run(async () => {
    await invitations.accept(id)
    const { membership } = await onboarding.status()
    clearNuxtData()
    await navigateTo(workspaceHome(membership) ?? '/dashboard')
  }, { toMessage })
}
