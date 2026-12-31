export function apiError(error: unknown): string {
  const e = error as {
    status?: number
    statusCode?: number
    data?: { title?: string, detail?: string, errors?: Record<string, string[]> }
  }
  const fieldErrors = Object.values(e?.data?.errors ?? {}).flat()
  if (fieldErrors.length) return fieldErrors.join(' ')
  if (e?.data?.detail) return e.data.detail
  if (e?.data?.title) return e.data.title
  if ((e?.status ?? e?.statusCode) === 401) return 'Please sign in again.'
  return 'Could not reach the server. Please try again.'
}