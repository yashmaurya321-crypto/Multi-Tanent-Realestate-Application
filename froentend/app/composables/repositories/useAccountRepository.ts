import type { Access } from '~/types/api'
import type { AccessRepository, ProfileRepository } from '~/types/ports'

export function useAccessRepository(): AccessRepository {
  const { $api } = useNuxtApp()
  return { get: orgId => $api<Access>(`/api/orgs/${orgId}/me`) }
}

export function useProfileRepository(): ProfileRepository {
  const supabase = useSupabaseClient()
  return {
    isSaasAdmin: async (userId) => {
      const { data } = await supabase.from('profiles').select('role').eq('id', userId).maybeSingle()
      return (data as { role?: string } | null)?.role === 'admin'
    },
  }
}
