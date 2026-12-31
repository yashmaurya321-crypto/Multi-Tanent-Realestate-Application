import type { Property } from '~/types/api'
import type { PropertyInput } from '~/types/ports'

export const blankPropertyForm = () => ({ title: '', category: 'residential', listingType: 'sale', status: 'available', price: '', city: '', address: '', areaSqft: '', bedrooms: '', description: '', amenities: '' })
export type PropertyForm = ReturnType<typeof blankPropertyForm>

export function toPropertyForm(p: Property): PropertyForm {
  const form = blankPropertyForm()
  for (const key of Object.keys(form) as (keyof PropertyForm)[])
    form[key] = key === 'amenities' ? p.amenities.join(', ') : String(p[key] ?? '')
  return form
}

const optionalNumber = (v: string | number) => (v === '' ? null : Number(v))

export function toPropertyInput(form: PropertyForm): PropertyInput {
  return {
    ...form,
    price: Number(form.price),
    areaSqft: optionalNumber(form.areaSqft),
    bedrooms: optionalNumber(form.bedrooms),
    address: form.address || null,
    description: form.description || null,
    amenities: [...new Set(form.amenities.split(',').map(a => a.trim().toLowerCase()).filter(Boolean))],
  }
}
