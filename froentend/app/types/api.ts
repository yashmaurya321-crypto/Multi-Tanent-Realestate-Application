export interface Membership {
  tenantId: string
  organizationId: string | null
  role: 'owner' | 'admin' | 'broker' | 'employee'
  isActive: boolean
}
export interface OnboardingStatus {
  needsOnboarding: boolean
  membership: Membership | null
}
export interface CreateAgencyRequest {
  agencyName: string
  organizationName: string
  city?: string
  phone?: string
}
export interface CreateAgencyResponse {
  tenantId: string
  organizationId: string
}

export type MemberRole = Membership['role']
export interface TeamMember {
  id: string
  userId: string
  fullName: string | null
  email: string | null
  role: MemberRole
  commissionPct: number
  isActive: boolean
}
export interface Invitation {
  id: string
  email: string
  role: MemberRole
  expiresAt: string
}
export interface Access {
  tenantId: string
  organizationId: string
  memberId: string
  role: Membership['role']
  permissions: string[]
}
export interface MyInvitation {
  id: string
  agencyName: string
  organizationName: string
  role: Membership['role']
  expiresAt: string
}


export interface Paged<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
}
export interface Property {
  id: string
  title: string
  category: 'residential' | 'commercial'
  listingType: 'sale' | 'rent'
  status: 'available' | 'on_hold' | 'sold' | 'rented'
  price: number
  city: string
  address: string | null
  areaSqft: number | null
  bedrooms: number | null
  description: string | null
  amenities: string[]
  images: string[]
}
export interface Customer {
  id: string
  name: string
  phone: string
  email: string | null
  preferences: string | null
}
export interface Interaction {
  id: string
  customerId: string
  notes: string
  createdAt: string
}


export type LeadStatus = 'new' | 'contacted' | 'visit' | 'negotiation' | 'won' | 'lost'
export interface Lead {
  id: string
  contactName: string
  contactPhone: string
  contactEmail: string | null
  requirement: string | null
  budget: number | null
  source: string | null
  status: LeadStatus
  assignedTo: string | null
  assigneeName?: string | null
  customerId: string | null
  convertedAt: string | null
  createdAt: string
}
export interface LeadSummary {
  byStatus: Record<LeadStatus, number>
  total: number
  converted: number
}
export interface Broker {
  id: string
  name: string
}
export type VisitStatus = 'scheduled' | 'completed' | 'cancelled' | 'no_show'
export interface SiteVisit {
  id: string
  leadId: string
  propertyId: string
  assignedTo: string | null
  scheduledAt: string
  status: VisitStatus
  feedback: string | null
  reminderSentAt: string | null
  leadName: string | null
  leadPhone: string | null
  propertyTitle: string | null
  propertyCity: string | null
  assigneeName: string | null
}
export interface VisitReminders {
  dueSoon: SiteVisit[]
  overdueCount: number
}

export type DealStatus = 'negotiation' | 'completed' | 'cancelled'
export interface Deal {
  id: string
  leadId: string
  propertyId: string
  assignedTo: string | null
  status: DealStatus
  amount: number
  agencyCommission: number
  brokerCommission: number | null
  commissionPaid: boolean
  closedAt: string | null
  createdAt: string
  leadName: string | null
  propertyTitle: string | null
  assigneeName: string | null
  received: number
}
export interface DealPayment { id: string, amount: number, method: string | null, paidAt: string }
export interface BrokerCommission {
  brokerId: string | null
  brokerName: string | null
  deals: number
  sales: number
  agencyCommission: number
  earned: number
  unpaid: number
}

export type BillingCycle = 'monthly' | 'yearly'
export interface Plan {
  code: string
  name: string
  monthlyPaise: number | null
  yearlyPaise: number | null
  maxUsers: number | null
  maxListings: number | null
  maxOrganizations: number | null
  brokerCommissions: boolean
  reports: boolean
}
export interface Billing {
  currentPlan: string
  subscribedPlan: string | null
  cycle: BillingCycle | null
  status: string
  trialEndsAt: string
  currentPeriodEnd: string | null
  cancelAtPeriodEnd: boolean
  users: number
  listings: number
  organizations: number
  plans: Plan[]
  payments: { id: string, amountPaise: number, status: string, paidAt: string }[]
}
export interface Checkout { keyId: string, subscriptionId: string, planName: string, startsAt: string | null }
export interface Dashboard {
  properties: number | null
  availableProperties: number | null
  activeLeads: number | null
  completedDeals: number | null
  monthlyDeals: number | null
  monthlySales: number | null
  revenue: number | null
  monthlyRevenue: number | null
  leadsByStatus: Record<string, number> | null
  trialEndsAt: string | null
  currentPeriodEnd: string | null
}
export interface MonthStats { month: string, deals: number, sales: number, revenue: number, leads: number }
export interface BrokerPerformance {
  brokerId: string
  name: string
  leads: number
  won: number
  visits: number
  deals: number
  sales: number
  agencyCommission: number
  earned: number
  unpaid: number
}
export interface Analytics { months: MonthStats[], brokers: BrokerPerformance[] }
export type ReportType = 'sales' | 'brokers' | 'monthly'
