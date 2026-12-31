import type {
  Access, CreateAgencyRequest, CreateAgencyResponse, Customer, Interaction, Invitation,
  MemberRole, MyInvitation, OnboardingStatus, Paged, Property, TeamMember,
  Broker, Lead, LeadStatus, LeadSummary, SiteVisit, VisitReminders, VisitStatus,
} from '~/types/api'

export type Query = Record<string, string | number>

export interface CustomerInput {
  name: string
  phone: string
  email: string | null
  preferences: string | null
}
export interface CustomerRepository {
  search(query: Query): Promise<Paged<Customer>>
  create(input: CustomerInput): Promise<Customer>
  update(id: string, input: CustomerInput): Promise<Customer>
  remove(id: string): Promise<void>
}
export interface InteractionRepository {
  list(customerId: string): Promise<Interaction[]>
  add(customerId: string, notes: string): Promise<void>
}

export type PropertyInput = Omit<Property, 'id' | 'images' | 'category' | 'listingType' | 'status'> & {
  category: string
  listingType: string
  status: string
}
export interface PropertyRepository {
  search(query: Query): Promise<Paged<Property>>
  create(input: PropertyInput): Promise<Property>
  update(id: string, input: PropertyInput): Promise<Property>
  remove(id: string): Promise<void>
}
export interface PropertyImageRepository {
  upload(propertyId: string, file: File): Promise<string[]>
  remove(propertyId: string, path: string): Promise<string[]>
}

export interface MemberChanges {
  role?: MemberRole
  commissionPct?: number
  isActive?: boolean
}
export interface TeamRepository {
  list(): Promise<TeamMember[]>
  update(memberId: string, changes: MemberChanges): Promise<void>
}
export interface NewInvitation {
  email: string
  role: MemberRole
  commissionPct: number
}
export interface InvitationRepository {
  list(): Promise<Invitation[]>
  create(input: NewInvitation): Promise<void>
  revoke(id: string): Promise<void>
}

export interface OnboardingRepository {
  status(): Promise<OnboardingStatus>
  createAgency(input: CreateAgencyRequest): Promise<CreateAgencyResponse>
}
export interface MyInvitationRepository {
  mine(): Promise<MyInvitation[]>
  accept(id: string): Promise<void>
}

export interface AccessRepository {
  get(orgId: string): Promise<Access>
}
export interface ProfileRepository {
  isSaasAdmin(userId: string): Promise<boolean>
}

export interface AuthService {
  login(email: string, password: string): Promise<boolean>
  register(fullName: string, email: string, password: string, emailRedirectTo?: string): Promise<boolean>
  logout(): Promise<void>
  sessionEmail(): Promise<string | null>
}

export interface LeadInput {
  contactName: string
  contactPhone: string
  contactEmail: string | null
  requirement: string | null
  budget: number | null
  source: string | null
}
export interface LeadRepository {
  search(query: Query): Promise<Paged<Lead>>
  summary(): Promise<LeadSummary>
  get(id: string): Promise<Lead>
  create(input: LeadInput): Promise<Lead>
  update(id: string, input: LeadInput): Promise<Lead>
  remove(id: string): Promise<void>
}
export interface LeadWorkflow {
  setStatus(id: string, status: LeadStatus): Promise<void>
  assign(id: string, brokerId: string | null): Promise<void>
  convert(id: string): Promise<{ customerId: string, existingCustomer: boolean }>
}
export interface BrokerRepository {
  list(): Promise<Broker[]>
}

export interface VisitInput {
  leadId: string
  propertyId: string
  assignedTo: string | null
  scheduledAt: string
}
export interface VisitRepository {
  search(query: Query): Promise<Paged<SiteVisit>>
  schedule(input: VisitInput): Promise<void>
  reschedule(id: string, input: VisitInput): Promise<void>
  setStatus(id: string, status: VisitStatus, feedback: string | null): Promise<void>
  remove(id: string): Promise<void>
}
export interface VisitReminderRepository {
  get(): Promise<VisitReminders>
}
