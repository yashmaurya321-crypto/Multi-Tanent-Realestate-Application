import type { SiteVisit, VisitStatus } from '~/types/api'
import type { LeadRepository, PropertyRepository, VisitRepository } from '~/types/ports'

export interface Option { id: string, label: string }
const blank = () => ({ leadId: '', propertyId: '', assignedTo: '', when: '' })
export type VisitForm = ReturnType<typeof blank>

export function useVisitEditor(
  orgId: string,
  action: AsyncAction,
  visits: VisitRepository = useVisitRepository(orgId),
  leads: Pick<LeadRepository, 'search' | 'get'> = useLeadRepository(orgId),
  properties: Pick<PropertyRepository, 'search'> = usePropertyRepository(orgId),
) {
  const mode = ref<'closed' | 'schedule' | 'outcome'>('closed')
  const selected = ref<SiteVisit | null>(null)
  const form = reactive(blank())
  const outcome = reactive({ status: 'completed' as VisitStatus, feedback: '' })
  const leadOptions = ref<Option[]>([])
  const propertyOptions = ref<Option[]>([])

  const close = () => { mode.value = 'closed' }
  const include = (list: Option[], option: Option) => list.some(o => o.id === option.id) ? list : [option, ...list]

  async function loadOptions(leadId: string) {
    const [leadPage, propertyPage] = await Promise.all([
      leads.search({ pageSize: 100 }), properties.search({ pageSize: 100 }),
    ])
    leadOptions.value = leadPage.items
      .filter(l => l.status !== 'won' && l.status !== 'lost')
      .map(l => ({ id: l.id, label: `${l.contactName} (${l.contactPhone})` }))
    propertyOptions.value = propertyPage.items
      .filter(p => p.status === 'available' || p.status === 'on_hold')
      .map(p => ({ id: p.id, label: `${p.title}, ${p.city}` }))

    if (leadId && !leadOptions.value.some(o => o.id === leadId)) {
      const lead = await leads.get(leadId)
      leadOptions.value = include(leadOptions.value, { id: lead.id, label: `${lead.contactName} (${lead.contactPhone})` })
    }
  }

  function schedule(visit: SiteVisit | null, leadId = '') {
    selected.value = visit
    Object.assign(form, blank(), visit
      ? {
          leadId: visit.leadId, propertyId: visit.propertyId,
          assignedTo: visit.assignedTo ?? '', when: toLocalInput(visit.scheduledAt),
        }
      : { leadId })
    mode.value = 'schedule'
    action.run(async () => {
      await loadOptions(form.leadId)
      if (visit) {
        propertyOptions.value = include(propertyOptions.value,
          { id: visit.propertyId, label: visit.propertyTitle ?? 'Current property' })
      }
    })
  }

  function record(visit: SiteVisit) {
    selected.value = visit
    outcome.status = 'completed'
    outcome.feedback = visit.feedback ?? ''
    action.reset()
    mode.value = 'outcome'
  }

  function saveSchedule() {
    return action.run(async () => {
      const input = {
        leadId: form.leadId, propertyId: form.propertyId,
        assignedTo: form.assignedTo || null, scheduledAt: new Date(form.when).toISOString(),
      }
      if (selected.value) await visits.reschedule(selected.value.id, input)
      else await visits.schedule(input)
      close()
    }, { done: selected.value ? 'Visit rescheduled.' : 'Visit scheduled.' })
  }

  function saveOutcome() {
    return action.run(async () => {
      await visits.setStatus(selected.value!.id, outcome.status, outcome.feedback || null)
      close()
    }, { done: 'Visit updated.' })
  }

  const remove = (visit: SiteVisit) => action.run(() => visits.remove(visit.id), { done: 'Visit deleted.' })

  return { mode, selected, form, outcome, leadOptions, propertyOptions, schedule, record, saveSchedule, saveOutcome, remove, close }
}
