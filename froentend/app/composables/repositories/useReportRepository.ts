import type { Analytics, Dashboard, ReportType } from '~/types/api'

export function useReportRepository(orgId: string) {
  const { $api } = useNuxtApp()
  const base = `/api/orgs/${orgId}/reports`
  return {
    dashboard: () => $api<Dashboard>(`${base}/dashboard`),
    analytics: (months: number) => $api<Analytics>(`${base}/analytics`, { query: { months } }),
    exportCsv: (type: ReportType, months: number) =>
      $api<Blob>(`${base}/export`, { query: { type, months }, responseType: 'blob' as 'json' }),
  }
}
