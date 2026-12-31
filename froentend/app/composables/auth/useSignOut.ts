export function useSignOut(redirectTo: string, auth = useAuth()) {
  const signingOut = ref(false)

  async function signOut() {
    signingOut.value = true
    try {
      await auth.logout()
      await navigateTo(redirectTo)
    }
    finally {
      signingOut.value = false
    }
  }

  return { signingOut, signOut }
}
