import type { CreateAgencyResponse, MyInvitation, OnboardingStatus } from '~/types/api'
import type { MyInvitationRepository, OnboardingRepository } from '~/types/ports'

export function useOnboardingRepository(): OnboardingRepository {
  const { $api } = useNuxtApp()
  return {
    status: () => $api<OnboardingStatus>('/api/onboarding/status'),
    createAgency: body => $api<CreateAgencyResponse>('/api/onboarding/agency', { method: 'POST', body }),
  }
}

export function useMyInvitationRepository(): MyInvitationRepository {
  const { $api } = useNuxtApp()
  return {
    mine: () => $api<MyInvitation[]>('/api/invitations/mine'),
    accept: async (id) => { await $api(`/api/invitations/${id}/accept`, { method: 'POST' }) },
  }
}
