import type { LeadStatus } from '~/types/api'

export const STAGES: Record<LeadStatus, { label: string, next: LeadStatus[] }> = {
  new: { label: 'New', next: ['contacted', 'visit', 'negotiation', 'lost'] },
  contacted: { label: 'Contacted', next: ['new', 'visit', 'negotiation', 'lost'] },
  visit: { label: 'Visit', next: ['contacted', 'negotiation', 'lost'] },
  negotiation: { label: 'Negotiation', next: ['contacted', 'visit', 'won', 'lost'] },
  won: { label: 'Won', next: [] },
  lost: { label: 'Lost', next: ['contacted'] },
}

export const STAGE_KEYS = Object.keys(STAGES) as LeadStatus[]
