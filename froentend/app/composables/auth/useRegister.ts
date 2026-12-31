export function useRegister(next: string, auth = useAuth()) {
  const form = reactive({ fullName: '', email: '', password: '' })
  const loading = ref(false)
  const errorMessage = ref('')
  const successMessage = ref('')

  function validate() {
    if (!form.fullName.trim()) return 'Full name is required.'
    if (form.password.length < 6) return 'Password must contain at least 6 characters.'
    return ''
  }

  async function submit() {
    successMessage.value = ''
    errorMessage.value = validate()
    if (errorMessage.value) return

    loading.value = true
    try {
      const signedIn = await auth.register(
        form.fullName.trim(),
        form.email,
        form.password,
        `${window.location.origin}/login?redirect=${encodeURIComponent(next)}`,
      )
      if (signedIn) await navigateTo(next)
      else successMessage.value = 'Registration successful. Please check your email to verify your account.'
    }
    catch (e) {
      errorMessage.value = (e as Error).message || 'Registration failed.'
    }
    finally {
      loading.value = false
    }
  }

  return { form, loading, errorMessage, successMessage, submit }
}
