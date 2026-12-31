export const PROTECTED_PATH = /^\/(dashboard|onboarding|platform)(\/|$)/i

export const SECTION_PERMISSION: Record<string, string> = {
  'reports': 'payments.read',
  'properties': 'properties.read',
  'leads': 'leads.read',
  'customers': 'customers.read',
  'site-visits': 'visits.read',
  'sales': 'deals.read',
  'commissions': 'deals.read',
  'team': 'team.read',
  'subscription': 'billing.read',
}

export const PLACEHOLDER_SECTIONS = ['properties', 'customers', 'settings']
