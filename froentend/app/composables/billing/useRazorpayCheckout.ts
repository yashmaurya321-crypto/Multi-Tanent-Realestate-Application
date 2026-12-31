import type { Checkout } from '~/types/api'

export interface CheckoutResult { paymentId: string, subscriptionId: string, signature: string }
interface RazorpayResponse { razorpay_payment_id: string, razorpay_signature: string }
type RazorpayConstructor = new (options: Record<string, unknown>) => { open: () => void }

const SCRIPT = 'https://checkout.razorpay.com/v1/checkout.js'
const constructor = () => (window as unknown as { Razorpay?: RazorpayConstructor }).Razorpay

function load() {
  return new Promise<RazorpayConstructor>((resolve, reject) => {
    const ready = constructor()
    if (ready) return resolve(ready)
    const script = document.createElement('script')
    script.src = SCRIPT
    script.onload = () => resolve(constructor()!)
    script.onerror = () => {
      script.remove()
      reject(new Error('Razorpay did not load'))
    }
    document.head.appendChild(script)
  })
}

export function useRazorpayCheckout() {
  return async (checkout: Checkout): Promise<CheckoutResult | null> => {
    const Razorpay = await load()
    return new Promise((resolve) => {
      new Razorpay({
        key: checkout.keyId,
        subscription_id: checkout.subscriptionId,
        name: 'Real Estate SaaS',
        description: `${checkout.planName} plan`,
        handler: (r: RazorpayResponse) => resolve({
          paymentId: r.razorpay_payment_id,
          subscriptionId: checkout.subscriptionId,
          signature: r.razorpay_signature,
        }),
        modal: { ondismiss: () => resolve(null) },
      }).open()
    })
  }
}
