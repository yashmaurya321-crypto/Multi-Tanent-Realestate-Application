import { PROTECTED_PATH, SECTION_PERMISSION } from '~/config/access'

export default defineNuxtRouteMiddleware(async (to) => {
  if (!PROTECTED_PATH.test(to.path)) return

  const supabase = useSupabaseClient()
  const access = useAccess()
  const profiles = useProfileRepository()
  const nuxtApp = useNuxtApp()

  const { data } = await supabase.auth.getClaims()
  const userId = data?.claims.sub
  if (!userId) return navigateTo({ path: '/login', query: { redirect: to.fullPath } })

  if (/^\/platform/i.test(to.path) && !(await profiles.isSaasAdmin(userId))) return navigateTo('/dashboard')

  const orgId = to.params.orgID
  if (!orgId) return

  if (!(import.meta.client && nuxtApp.isHydrating && access.data.value)) await access.load(String(orgId))

  const me = access.data.value
  if (!me) return

  const home = workspacePath(me.tenantId, me.organizationId, 'home')
  const section = to.path.split('/')[4]?.toLowerCase()
  if (to.params.tanentID !== me.tenantId || !section) return navigateTo(home)

  const needed = SECTION_PERMISSION[section]
  if (needed && !me.permissions.includes(needed)) return navigateTo(home)
})
