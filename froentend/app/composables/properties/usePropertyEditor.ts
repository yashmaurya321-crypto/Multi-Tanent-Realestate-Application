import type { Property } from '~/types/api'
import type { PropertyRepository } from '~/types/ports'

export function usePropertyEditor(orgId: string, action: AsyncAction, repository: PropertyRepository = usePropertyRepository(orgId)) {
  const form = reactive(blankPropertyForm())
  const editing = ref<Property | null>(null)
  const open = ref(false)
  const saved = ref(false)

  function edit(p: Property | null) {
    editing.value = p
    Object.assign(form, p ? toPropertyForm(p) : blankPropertyForm())
    action.reset()
    saved.value = false
    open.value = true
  }

  const close = () => { open.value = false }

  function save() {
    saved.value = false
    return action.run(async () => {
      const input = toPropertyInput(form)
      editing.value = editing.value
        ? await repository.update(editing.value.id, input)
        : await repository.create(input)
      saved.value = true
    })
  }

  function remove(p: Property) {
    return action.run(async () => {
      await repository.remove(p.id)
      if (editing.value?.id === p.id) close()
    })
  }

  return { form, editing, open, saved, edit, close, save, remove }
}
