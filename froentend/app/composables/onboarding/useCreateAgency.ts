import type { CreateAgencyRequest } from '~/types/api'
import type { OnboardingRepository } from '~/types/ports'

export function useCreateAgency(action: AsyncAction, repository: OnboardingRepository = useOnboardingRepository()) {
  const form = reactive<CreateAgencyRequest>({ agencyName: '', organizationName: '', city: '', phone: '' })

  const submit = () => action.run(async () => {
    const res = await repository.createAgency(form)
    clearNuxtData()
    await navigateTo(workspacePath(res.tenantId, res.organizationId, 'home'))
  })

  return { form, submit }
}
