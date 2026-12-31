export const img = (id: string, w = 1200) =>
  `https://images.unsplash.com/${id}?auto=format&fit=crop&w=${w}&q=80`

export const chips = ['Properties', 'Leads', 'Brokers', 'Site Visits', 'Commissions']

export const agencies = ['Skyline Realty', 'UrbanNest', 'Prime Estates', 'BlueKey Homes', 'Metro Brokers', 'Crest Properties', 'Haven & Co.', 'Northgate Realty']

export const modules = [
  { title: 'Property Management', meta: 'Sale & rent listings', tag: 'Listings', img: img('photo-1600596542815-ffad4c1539a9', 800) },
  { title: 'Lead Management', meta: 'Capture → assign → convert', tag: 'CRM', img: img('photo-1556761175-5973dc0f32e7', 800) },
  { title: 'Site Visits', meta: 'Schedule & collect feedback', tag: 'Scheduling', img: img('photo-1613490493576-7fde63acd811', 800) },
  { title: 'Broker Performance', meta: 'Targets & commissions', tag: 'Teams', img: img('photo-1600880292203-757bb62b4baf', 800) },
  { title: 'Commercial Spaces', meta: 'Offices, retail, warehouses', tag: 'Listings', img: img('photo-1486406146926-c627a92ad1ab', 800) },
  { title: 'Reports & Analytics', meta: 'Revenue, deals, pipeline', tag: 'Insights', img: img('photo-1551288049-bebda4e38f71', 800) }
]

export const steps = [
  { title: 'Register your agency', text: 'Sign up and get a private, fully isolated workspace for your organization in under a minute.', img: img('photo-1497366216548-37526070297c') },
  { title: 'Invite your team', text: 'Add admins, brokers and employees. Role-based access means everyone sees exactly what they should.', img: img('photo-1600880292203-757bb62b4baf') },
  { title: 'List properties & capture leads', text: 'Publish residential and commercial listings, then capture and assign leads to the right broker.', img: img('photo-1600585154340-be6161a56a0c') },
  { title: 'Close deals & track commissions', text: 'Follow negotiations to closed deals. Commissions are calculated automatically for every broker.', img: img('photo-1560518883-ce09059eeffa') }
]

export const features = [
  { title: 'Agency workspace', text: 'Your own private organization with isolated data, settings and team.', dark: false },
  { title: 'Role-based access', text: 'Granular permissions for owners, admins, brokers and employees.', dark: true },
  { title: 'Customer profiles', text: 'Preferences, contact info and full interaction history in one place.', dark: true },
  { title: 'Razorpay billing', text: 'Monthly and yearly plans with secure, automated payments.', dark: false }
]

export const plans = [
  { name: 'Starter', monthly: 999, desc: 'For independent brokers getting organised.', features: ['Up to 3 users', '100 property listings', 'Up to 2 organizations', 'Leads & customers', 'Site visit scheduling'] },
  { name: 'Growth', monthly: 2499, desc: 'For growing agencies with active teams.', popular: true, features: ['Up to 15 users', 'Unlimited listings', 'Up to 10 organizations', 'Broker commissions', 'Reports & analytics', 'Role-based access'] },
  { name: 'Enterprise', monthly: null, desc: 'For large and multi-branch agencies.', features: ['Unlimited users', 'Unlimited organizations', 'Everything in Growth', 'Custom roles', 'Dedicated onboarding'] }
]

export const testimonials = [
  { quote: 'We moved 12 brokers off spreadsheets in a weekend. I finally know exactly where every deal stands.', name: 'Arjun Kapoor', role: 'Founder, Skyline Realty' },
  { quote: 'Site visits used to be chaos on WhatsApp. Now every visit is scheduled, assigned and followed up.', name: 'Neha Sharma', role: 'Operations Head, UrbanNest' },
  { quote: 'Commission calculations alone save us two days every month. The team actually enjoys using it.', name: 'Rahul Mehta', role: 'Director, Prime Estates' }
]

export const bars = [42, 58, 50, 72, 64, 85, 78, 92]
