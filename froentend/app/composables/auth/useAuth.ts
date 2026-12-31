import type { AuthService } from '~/types/ports'

export const useAuth = (): AuthService => {
  const supabase = useSupabaseClient()

  return {
    async login(email, password) {
      const { data, error } = await supabase.auth.signInWithPassword({ email, password })
      if (error) throw error
      return Boolean(data.session)
    },
    async register(fullName, email, password, emailRedirectTo) {
      const { data, error } = await supabase.auth.signUp({
        email,
        password,
        options: { emailRedirectTo, data: { full_name: fullName } },
      })
      if (error) throw error
      return Boolean(data.session)
    },
    async logout() {
      const { error } = await supabase.auth.signOut()
      if (error) throw error
    },
    async sessionEmail() {
      const { data } = await supabase.auth.getSession()
      return data.session ? data.session.user.email ?? '' : null
    },
  }
}
