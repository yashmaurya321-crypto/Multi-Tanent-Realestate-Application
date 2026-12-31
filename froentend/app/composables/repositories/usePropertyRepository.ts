import type { Paged, Property } from '~/types/api'
import type { PropertyImageRepository, PropertyRepository } from '~/types/ports'

export function usePropertyRepository(orgId: string): PropertyRepository {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/properties`
  return {
    search: query => $api<Paged<Property>>(`${base}/search`, { query }),
    create: body => $api<Property>(base, { method: 'POST', body }),
    update: (id, body) => $api<Property>(`${base}/${id}`, { method: 'PUT', body }),
    remove: async (id) => { await $api(`${base}/${id}`, { method: 'DELETE' }) },
  }
}

export function usePropertyImageRepository(orgId: string): PropertyImageRepository {
  const { $api } = useNuxtApp()
  const url = (id: string) => `/api/orgs/${orgId}/properties/${id}/images`
  return {
    upload: (id, file) => {
      const body = new FormData()
      body.append('file', file)
      return $api<string[]>(url(id), { method: 'POST', body, timeout: 60000 })
    },
    remove: (id, path) => $api<string[]>(url(id), { method: 'DELETE', query: { path } }),
  }
}

export function usePropertyImageUrl() {
  const supabase = useSupabaseClient()
  return (path: string) => supabase.storage.from('property-images').getPublicUrl(path).data.publicUrl
}
