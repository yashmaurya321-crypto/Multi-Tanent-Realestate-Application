export function workspacePath(tenantId: string, orgId: string, section?: string) {
  const base = `/dashboard/${tenantId}/${orgId}`
  return section ? `${base}/${section}` : base
}
