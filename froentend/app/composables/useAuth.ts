
export const useAuth = () => {
  const supabase = useSupabaseClient()
  const user = useSupabaseUser()

  const register = async (
    fullName: string,
    email: string,
    password: string,
    emailRedirectTo?: string
  ) => {
    const { data, error } = await supabase.auth.signUp({
      email,
      password,
      options: {
        emailRedirectTo,
        data: {
          full_name: fullName
        }
      }
    })

    return { data, error }
  }

  const login = async (
    email: string,
    password: string
  ) => {
    const { data, error } = await supabase.auth.signInWithPassword({
      email,
      password
    })

    return { data, error }
  }

  const logout = async () => {
    const { error } = await supabase.auth.signOut()

    if (error) {
      throw error
    }

    return true
  }

  const getProfile = async (userId: string) => {
    const { data, error } = await supabase
      .from('profiles')
      .select('id, full_name, email, role, created_at')
      .eq('id', userId)
      

    return { data, error }
  }

  return {
    user,
    register,
    login,
    logout,
    getProfile
  }
}
