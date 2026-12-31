export default defineNuxtPlugin((nuxtApp) => {
  const config = useRuntimeConfig()
  const supabase = useSupabaseClient()

  const api = $fetch.create({
    baseURL: config.public.apiBase as string,
    timeout: 15000,

    async onRequest({ options }) {
      const { data } = await supabase.auth.getSession()
      const token = data.session?.access_token
      if (token) options.headers.set('Authorization', `Bearer ${token}`)
    },

    async onResponseError({ response }) {
      if (response.status !== 401) return
      if (import.meta.client) await supabase.auth.signOut({ scope: 'local' })
      await nuxtApp.runWithContext(() => navigateTo({ path: '/login', query: { expired: '1' } }))
    },
  })

  return { provide: { api } }
})