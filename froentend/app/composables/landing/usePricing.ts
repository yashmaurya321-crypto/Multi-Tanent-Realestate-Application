export function usePricing() {
  const billing = ref<'monthly' | 'yearly'>('monthly')

  const price = (monthly: number | null) => {
    if (monthly === null) return 'Custom'
    const value = billing.value === 'monthly' ? monthly : monthly * 10
    return '₹' + value.toLocaleString('en-IN')
  }

  return { billing, price }
}
