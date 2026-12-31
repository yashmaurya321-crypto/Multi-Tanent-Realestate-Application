import type { ProfileRepository } from '~/types/ports'

export function useIsSaasAdmin(repository: ProfileRepository = useProfileRepository()) {
  const { id } = useCurrentUser()
  const { data } = useAsyncData('saas-admin', async () => id.value ? repository.isSaasAdmin(id.value) : false, { watch: [id] })
  return data
}
