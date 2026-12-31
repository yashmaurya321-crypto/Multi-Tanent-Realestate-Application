const TIME_ZONE = 'Asia/Kolkata'

export const formatMoney = (n: number) =>
  new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(n)
export const formatDate = (value: string) =>
  new Date(value).toLocaleDateString('en-IN', { dateStyle: 'medium', timeZone: TIME_ZONE })
export const formatDateTime = (value: string) =>
  new Date(value).toLocaleString('en-IN', { dateStyle: 'medium', timeStyle: 'short', timeZone: TIME_ZONE })
export const initialsOf = (name: string) =>
  name.trim().split(/\s+/).slice(0, 2).map(w => w.charAt(0)).join('').toUpperCase()
export const humanize = (value: string) => value.replace('_', ' ')
