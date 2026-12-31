import type { Customer } from '~/types/api'
import type { CustomerRepository } from '~/types/ports'

const blank = () => ({ name: '', phone: '', email: '', preferences: '' })

export function useCustomerEditor(orgId: string, action: AsyncAction, repository: CustomerRepository = useCustomerRepository(orgId)) {
  const form = reactive(blank())
  const selected = ref<Customer | null>(null)
  const open = ref(false)
  const saved = ref(false)

  function show(c: Customer | null) {
    selected.value = c
    Object.assign(form, blank(), c ? { name: c.name, phone: c.phone, email: c.email ?? '', preferences: c.preferences ?? '' } : {})
    action.reset()
    saved.value = false
    open.value = true
  }

  const close = () => { open.value = false }

  function save() {
    saved.value = false
    return action.run(async () => {
      const input = { ...form, email: form.email || null, preferences: form.preferences || null }
      selected.value = selected.value
        ? await repository.update(selected.value.id, input)
        : await repository.create(input)
      saved.value = true
    })
  }

  function remove(c: Customer) {
    return action.run(async () => {
      await repository.remove(c.id)
      if (selected.value?.id === c.id) close()
    })
  }

  return { form, selected, open, saved, show, close, save, remove }
}
