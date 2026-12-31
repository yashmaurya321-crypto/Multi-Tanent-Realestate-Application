import type { Access } from '~/types/api'

export const useAccess = () => {
  const { $api } = useNuxtApp()
  const data = useState<Access | null>('access', () => null)
  const error = useState<string>('access-error', () => '')

  const can = (permission: string) => data.value?.permissions.includes(permission) ?? false

  async function load(orgId: string) {
    try {
      data.value = await $api<Access>(`/api/orgs/${orgId}/me`)
      error.value = ''
    }
    catch (e) {
      data.value = null
      error.value = (e as { status?: number }).status === 404
        ? 'You no longer have access to this workspace. Ask your agency owner or admin.'
        : apiError(e)
    }
  }

  return { data, error, can, load }
}
