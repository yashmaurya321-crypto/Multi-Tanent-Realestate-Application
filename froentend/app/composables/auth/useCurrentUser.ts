interface SessionUser {
  sub?: string
  id?: string
  email?: string
  user_metadata?: { full_name?: string }
}

export function useCurrentUser() {
  const user = useSupabaseUser()
  const current = computed(() => user.value as SessionUser | null)

  const id = computed(() => current.value?.sub ?? current.value?.id)
  const email = computed(() => current.value?.email ?? '')
  const name = computed(() => current.value?.user_metadata?.full_name || email.value.split('@')[0] || 'User')
  const initial = computed(() => name.value.charAt(0).toUpperCase())

  return { id, email, name, initial }
}
