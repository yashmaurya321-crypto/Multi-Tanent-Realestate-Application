export function safeRedirect(value: unknown, fallback = '/onboarding'): string {
  return typeof value === 'string' && /^\/(?![/\\])[^\s\\]*$/.test(value) ? value : fallback
}
