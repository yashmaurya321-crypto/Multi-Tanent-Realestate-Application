import type { Lead } from '~/types/api'
import type { LeadRepository, LeadWorkflow } from '~/types/ports'

export const blankLeadForm = () => ({
  contactName: '', contactPhone: '', contactEmail: '', requirement: '', budget: '' as number | '', source: '',
})
export type LeadForm = ReturnType<typeof blankLeadForm>

export function useLeadEditor(
  orgId: string,
  action: AsyncAction,
  repository: LeadRepository = useLeadRepository(orgId),
  workflow: LeadWorkflow = useLeadWorkflowRepository(orgId),
) {
  const form = reactive(blankLeadForm())
  const selected = ref<Lead | null>(null)
  const open = ref(false)

  function show(lead: Lead | null) {
    selected.value = lead
    Object.assign(form, blankLeadForm(), lead
      ? {
          contactName: lead.contactName, contactPhone: lead.contactPhone, contactEmail: lead.contactEmail ?? '',
          requirement: lead.requirement ?? '', budget: lead.budget ?? '', source: lead.source ?? '',
        }
      : {})
    action.reset()
    open.value = true
  }

  const close = () => { open.value = false }

  async function reload(id: string) {
    const fresh = await repository.get(id)
    if (selected.value?.id === id) selected.value = fresh
  }

  function save() {
    return action.run(async () => {
      const input = {
        ...form,
        contactEmail: form.contactEmail || null,
        requirement: form.requirement || null,
        budget: form.budget === '' ? null : form.budget,
        source: form.source || null,
      }
      selected.value = selected.value
        ? await repository.update(selected.value.id, input)
        : await repository.create(input)
    }, { done: 'Lead saved.' })
  }

  const act = (lead: Lead, done: string, change: () => Promise<unknown>) =>
    action.run(async () => {
      await change()
      await reload(lead.id)
    }, { done })

  const move = (lead: Lead, status: Lead['status']) =>
    act(lead, 'Stage updated.', () => workflow.setStatus(lead.id, status))
  const negotiate = (lead: Lead) =>
    action.run(async () => {
      try {
        await workflow.setStatus(lead.id, 'negotiation')
        if (!lead.customerId) await workflow.convert(lead.id)
      }
      finally {
        await reload(lead.id)
      }
    })
  const assign = (lead: Lead, brokerId: string | null) =>
    act(lead, brokerId ? 'Lead assigned.' : 'Lead unassigned.', () => workflow.assign(lead.id, brokerId))
  const convert = (lead: Lead) =>
    act(lead, 'Converted. The customer profile is ready.', () => workflow.convert(lead.id))

  function remove(lead: Lead) {
    return action.run(async () => {
      await repository.remove(lead.id)
      if (selected.value?.id === lead.id) close()
    })
  }

  return { form, selected, open, show, close, save, move, negotiate, assign, convert, remove }
}
