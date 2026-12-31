export function useAsyncAction(after?: () => Promise<unknown>) {
  const busy = ref(false)
  const message = ref('')
  const notice = ref('')

  const reset = () => { message.value = notice.value = '' }

  async function run(action: () => Promise<unknown>, options: { done?: string, toMessage?: (e: unknown) => string } = {}) {
    busy.value = true
    reset()
    try {
      await action()
      notice.value = options.done ?? ''
    }
    catch (e) {
      message.value = (options.toMessage ?? apiError)(e)
    }
    finally {
      await after?.()
      busy.value = false
    }
  }

  return { busy, message, notice, reset, run }
}

export type AsyncAction = ReturnType<typeof useAsyncAction>
