export function useRedirectWhenSignedIn(to: string) {
  const supabase = useSupabaseClient()

  onMounted(async () => {
    const { data, error } = await supabase.auth.getClaims()
    if (data?.claims.sub) await navigateTo(to)
    else if (error) await supabase.auth.signOut({ scope: 'local' })
  })
}
