export function useLogin(next: string, auth = useAuth()) {
  const form = reactive({ email: '', password: '' })
  const loading = ref(false)
  const errorMessage = ref('')

  async function submit() {
    errorMessage.value = ''
    if (!form.email || !form.password) {
      errorMessage.value = 'Email and password are required.'
      return
    }

    loading.value = true
    try {
      if (await auth.login(form.email, form.password)) await navigateTo(next)
    }
    catch (e) {
      errorMessage.value = (e as Error).message || 'Login failed.'
    }
    finally {
      loading.value = false
    }
  }

  return { form, loading, errorMessage, submit }
}
