import type { Membership } from '~/types/api'

export type Role = Membership['role'] | 'saas_admin'

export interface NavItem {
  label: string
  to: string
  icon: string
  roles: Role[]
}

export interface NavGroup {
  title: string
  items: NavItem[]
}

const ALL: Role[] = ['owner', 'admin', 'broker', 'employee']
const MANAGERS: Role[] = ['owner', 'admin']
const STAFF: Role[] = ['owner', 'admin', 'employee']
const DEAL_VIEWERS: Role[] = ['owner', 'admin', 'broker']

export const useDashboardNav = () => {
  const route = useRoute()
  const supabase = useSupabaseClient()
  const user = useSupabaseUser()

  const { data: access } = useAccess()

  const userId = computed(() => {
    const u = user.value as { sub?: string, id?: string } | null
    return u?.sub ?? u?.id
  })

  const { data: isSaasAdmin } = useAsyncData('saas-admin', async () => {
    if (!userId.value) return false
    const { data } = await supabase
      .from('profiles')
      .select('role')
      .eq('id', userId.value)
      .maybeSingle()
    return (data as { role?: string } | null)?.role === 'admin'
  }, { watch: [userId] })

  const myRoles = computed<Role[]>(() => {
    const roles: Role[] = []
    if (route.params.orgID && access.value) roles.push(access.value.role)
    if (isSaasAdmin.value) roles.push('saas_admin')
    return roles
  })

  const basePath = computed(() => {
    const tenantId = route.params.tanentID
    const orgId = route.params.orgID
    return tenantId && orgId ? `/dashboard/${tenantId}/${orgId}` : '/dashboard'
  })

  const allGroups = computed<NavGroup[]>(() => {
    const base = basePath.value

    return [
      {
        title: 'Platform',
        items: [
          { label: 'Agencies', to: '/platform/agencies', icon: 'M4 21V8l8-5 8 5v13M9 21v-6h6v6', roles: ['saas_admin'] }
        ]
      },
      {
        title: 'Main',
        items: [
          { label: 'Home', to: `${base}/home`, icon: 'M3 11l9-7 9 7M5 10v10h14V10M10 20v-5h4v5', roles: ALL },
          { label: 'Reports', to: `${base}/reports`, icon: 'M3 3v18h18M7 15l4-4 3 3 5-6', roles: MANAGERS }
        ]
      },
      {
        title: 'Business',
        items: [
          { label: 'Properties', to: `${base}/properties`, icon: 'M3 21h18M5 21V7l7-4 7 4v14M9 9h1M14 9h1M9 13h1M14 13h1M9 17h1M14 17h1', roles: ALL },
          { label: 'Leads', to: `${base}/leads`, icon: 'M12 21a9 9 0 1 0 0-18 9 9 0 0 0 0 18zM12 17a5 5 0 1 0 0-10 5 5 0 0 0 0 10zM12 13a1 1 0 1 0 0-2 1 1 0 0 0 0 2z', roles: ALL },
          { label: 'Customers', to: `${base}/customers`, icon: 'M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2M12 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8z', roles: ALL },
          { label: 'Site Visits', to: `${base}/site-visits`, icon: 'M3 6h18v15H3zM16 3v6M8 3v6M3 10h18', roles: ALL },
          { label: 'Sales', to: `${base}/sales`, icon: 'M12 1v22M17 5H9.5a3.5 3.5 0 0 0 0 7h5a3.5 3.5 0 0 1 0 7H6', roles: DEAL_VIEWERS },
          { label: 'Commissions', to: `${base}/commissions`, icon: 'M19 5L5 19M6.5 9a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5zM17.5 20a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5z', roles: DEAL_VIEWERS }
        ]
      },
      {
        title: 'Team',
        items: [
          { label: 'Team', to: `${base}/team`, icon: 'M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75', roles: STAFF }
        ]
      },
      {
        title: 'Account',
        items: [
          { label: 'Agency', to: `${base}/agency`, icon: 'M4 21V8l8-5 8 5v13M9 21v-6h6v6', roles: ALL },
          { label: 'Subscription', to: `${base}/subscription`, icon: 'M2 5h20v14H2zM2 10h20M6 15h4', roles: ['owner'] },
          { label: 'Settings', to: `${base}/settings`, icon: 'M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM19.4 15a1.7 1.7 0 0 0 .3 1.8l.1.1a2 2 0 1 1-2.8 2.8l-.1-.1a1.7 1.7 0 0 0-1.8-.3 1.7 1.7 0 0 0-1 1.5V21a2 2 0 1 1-4 0v-.1a1.7 1.7 0 0 0-1.1-1.5 1.7 1.7 0 0 0-1.8.3l-.1.1a2 2 0 1 1-2.8-2.8l.1-.1a1.7 1.7 0 0 0 .3-1.8 1.7 1.7 0 0 0-1.5-1H3a2 2 0 1 1 0-4h.1a1.7 1.7 0 0 0 1.5-1.1 1.7 1.7 0 0 0-.3-1.8l-.1-.1a2 2 0 1 1 2.8-2.8l.1.1a1.7 1.7 0 0 0 1.8.3H9a1.7 1.7 0 0 0 1-1.5V3a2 2 0 1 1 4 0v.1a1.7 1.7 0 0 0 1 1.5 1.7 1.7 0 0 0 1.8-.3l.1-.1a2 2 0 1 1 2.8 2.8l-.1.1a1.7 1.7 0 0 0-.3 1.8V9a1.7 1.7 0 0 0 1.5 1H21a2 2 0 1 1 0 4h-.1a1.7 1.7 0 0 0-1.5 1z', roles: ALL }
        ]
      }
    ]
  })

  const groups = computed(() =>
    allGroups.value
      .map(g => ({ ...g, items: g.items.filter(i => i.roles.some(r => myRoles.value.includes(r))) }))
      .filter(g => g.items.length)
  )

  const isActive = (to: string) =>
    route.path === to || route.path.startsWith(`${to}/`)

  const current = computed(() =>
    groups.value.flatMap(g => g.items).find(i => isActive(i.to))
  )

  return { groups, basePath, isActive, current }
}