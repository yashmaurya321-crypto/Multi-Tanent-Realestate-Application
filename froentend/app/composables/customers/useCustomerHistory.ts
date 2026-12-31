import type { Interaction } from '~/types/api'
import type { InteractionRepository } from '~/types/ports'

export function useCustomerHistory(orgId: string, action: AsyncAction, repository: InteractionRepository = useInteractionRepository(orgId)) {
  const history = ref<Interaction[]>([])
  const note = ref('')
  let currentId: string | null = null

  async function load(customerId: string) {
    const rows = await repository.list(customerId)
    if (currentId === customerId) history.value = rows
  }

  function open(customerId: string | null) {
    currentId = customerId
    history.value = []
    note.value = ''
    if (customerId) action.run(() => load(customerId))
  }

  const track = (customerId: string) => { currentId = customerId }

  function addNote() {
    const customerId = currentId
    if (!customerId) return
    action.run(async () => {
      await repository.add(customerId, note.value)
      note.value = ''
      await load(customerId)
    })
  }

  return { history, note, open, track, addNote }
}
