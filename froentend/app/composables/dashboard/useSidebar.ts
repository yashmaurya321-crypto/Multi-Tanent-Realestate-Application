export const useSidebar = () => ({
  open: useState('sidebar-open', () => false),
  collapsed: useState('sidebar-collapsed', () => false),
})
