export function useEscapeKey(handler: () => void) {
  const onKey = (e: KeyboardEvent) => { if (e.key === 'Escape') handler() }
  onMounted(() => window.addEventListener('keydown', onKey))
  onBeforeUnmount(() => window.removeEventListener('keydown', onKey))
}
