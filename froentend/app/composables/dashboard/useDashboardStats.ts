const STATS = [
  { label: 'Total properties', hint: 'No properties added yet', needs: 'properties.read' },
  { label: 'Active leads', hint: 'No leads yet', needs: 'leads.read' },
  { label: 'Completed deals', hint: 'No deals closed yet', needs: 'deals.read' },
  { label: 'Monthly sales', hint: 'No sales this month', needs: 'deals.read' },
  { label: 'Revenue', hint: 'No payments recorded yet', needs: 'payments.read' },
]

export function useDashboardStats(can: (permission: string) => boolean) {
  return computed(() => STATS.filter(s => can(s.needs)))
}
