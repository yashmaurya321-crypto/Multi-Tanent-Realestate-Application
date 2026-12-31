import { NAVIGATION, type Role } from '~/config/navigation'

export const useDashboardNav = () => {
  const route = useRoute()
  const { data: access } = useAccess()
  const isSaasAdmin = useIsSaasAdmin()

  const myRoles = computed<Role[]>(() => {
    const roles: Role[] = []
    if (route.params.orgID && access.value) roles.push(access.value.role)
    if (isSaasAdmin.value) roles.push('saas_admin')
    return roles
  })

  const basePath = computed(() => {
    const { tanentID, orgID } = route.params
    return tanentID && orgID ? workspacePath(String(tanentID), String(orgID)) : '/dashboard'
  })

  const groups = computed(() =>
    NAVIGATION
      .map(g => ({
        ...g,
        items: g.items
          .filter(i => i.roles.some(r => myRoles.value.includes(r)))
          .map(i => ({ ...i, to: i.to.startsWith('/') ? i.to : `${basePath.value}/${i.to}` })),
      }))
      .filter(g => g.items.length),
  )

  const isActive = (to: string) => route.path === to || route.path.startsWith(`${to}/`)
  const current = computed(() => groups.value.flatMap(g => g.items).find(i => isActive(i.to)))

  return { groups, basePath, isActive, current }
}
