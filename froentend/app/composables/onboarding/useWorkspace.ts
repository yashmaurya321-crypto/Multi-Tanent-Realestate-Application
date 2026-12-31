import type { OnboardingRepository } from '~/types/ports'

export function useOnboardingStatus(repository: OnboardingRepository = useOnboardingRepository()) {
  return useAsyncData('onboarding-status', () => repository.status())
}

export function workspaceHome(membership: { tenantId: string, organizationId: string | null } | null | undefined) {
  return membership?.organizationId
    ? workspacePath(membership.tenantId, membership.organizationId, 'home')
    : null
}
