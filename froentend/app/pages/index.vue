<script setup lang="ts">
import { agencies, bars, chips, features, modules, plans, img, steps, testimonials } from '~/config/landing'

definePageMeta({ layout: false })

useHead({
  title: 'Realnest — The operating system for real estate agencies',
  meta: [
    { name: 'description', content: 'Properties, leads, brokers, site visits, sales and commissions in one private workspace for every agency.' }
  ]
})

const scrolled = ref(false)
const { billing, price } = usePricing()
const activeStep = ref(0)
const track = ref<HTMLElement | null>(null)

const initials = (name: string) => name.split(' ').map(n => n[0]).join('')

const slide = (dir: number) => {
  track.value?.scrollBy({ left: dir * 340, behavior: 'smooth' })
}

let io: IntersectionObserver | null = null
const vReveal = {
  mounted(el: HTMLElement) {
    if (!('IntersectionObserver' in window)) return
    const r = el.getBoundingClientRect()
    if (r.top < window.innerHeight && r.bottom > 0) return
    el.classList.add('reveal')
    io ??= new IntersectionObserver(
      (entries) => entries.forEach((e) => {
        if (e.isIntersecting) {
          e.target.classList.add('in')
          io?.unobserve(e.target)
        }
      }),
      { threshold: 0.12, rootMargin: '0px 0px -40px 0px' }
    )
    io.observe(el)
  },
  unmounted(el: HTMLElement) {
    io?.unobserve(el)
  }
}

const onScroll = () => { scrolled.value = window.scrollY > 40 }

onMounted(() => {
  onScroll()
  window.addEventListener('scroll', onScroll, { passive: true })
})

onBeforeUnmount(() => {
  window.removeEventListener('scroll', onScroll)
  io?.disconnect()
  io = null
})
</script>

<template>
  <div class="lp">
    <header class="nav" :class="{ solid: scrolled }">
      <NuxtLink to="/" class="brand">
        <span class="brand-mark">
          <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M3 11l9-7 9 7M5 10v10h14V10M10 20v-5h4v5" />
          </svg>
        </span>
        <span>Realnest<small>agency cloud</small></span>
      </NuxtLink>

      <nav class="nav-pill">
        <a href="#modules">Modules</a>
        <a href="#process">How it works</a>
        <a href="#pricing">Pricing</a>
        <a href="#reviews">Reviews</a>
      </nav>

      <div class="nav-actions">
        <NuxtLink to="/login" class="nav-login">Login</NuxtLink>
        <NuxtLink to="/register" class="arrow-pill">
          <span>Get started</span>
          <i class="arrow-dot"><svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg></i>
        </NuxtLink>
      </div>
    </header>

    <section class="hero">
      <div class="hero-media" :style="{ backgroundImage: `url(${img('photo-1600585154340-be6161a56a0c', 2000)})` }" />
      <div class="hero-shade" />

      <div class="hero-content">
        <span class="hero-eyebrow fade-up" style="--d: .05s">
          <i class="live" /> Multi-tenant real estate CRM
        </span>
        <h1 class="fade-up" style="--d: .15s">
          The operating system <span>for modern real estate</span> agencies
        </h1>
        <p class="fade-up" style="--d: .3s">
          Properties, leads, brokers, site visits and commissions, in one private workspace for your whole team.
        </p>
        <div class="hero-ctas fade-up" style="--d: .45s">
          <NuxtLink to="/register" class="arrow-pill light">
            <span>Start free trial</span>
            <i class="arrow-dot"><svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg></i>
          </NuxtLink>
          <a href="#modules" class="glass-chip big">Explore modules</a>
        </div>
      </div>

      <div class="hero-bottom">
        <div class="hero-chips fade-up" style="--d: .6s">
          <span v-for="c in chips" :key="c" class="glass-chip">{{ c }}</span>
        </div>

        <div class="hero-cards fade-up" style="--d: .75s">
          <div class="hc-progress">
            <span>01</span>
            <i><b /></i>
            <span>02</span>
          </div>
          <div class="hc-row">
            <div class="glass-card">
              <img :src="img('photo-1512917774080-9991f1c4c750', 300)" alt="" />
              <div>
                <strong>Deal closed</strong>
                <small>3BHK Villa · ₹1.2 Cr</small>
                <em><i class="dot-ok" /> Commission calculated</em>
              </div>
            </div>
            <div class="glass-card">
              <img :src="img('photo-1600607687939-ce8a6c25118c', 300)" alt="" />
              <div>
                <strong>Site visit · 4:30 PM</strong>
                <small>Assigned to Priya</small>
                <em><i class="dot-info" /> Reminder sent</em>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="block">
      <div class="wrap split">
        <span v-reveal class="outline-pill">About the platform</span>
        <div>
          <h2 v-reveal class="two-tone" style="--d: .1s">
            <b>One platform</b> replaces your spreadsheets, WhatsApp groups and
            <b>scattered tools</b>, with every agency's data fully isolated.
          </h2>

          <div class="stats">
            <div v-reveal style="--d: .1s"><strong>500+</strong><span>agencies onboarded</span></div>
            <div v-reveal style="--d: .2s"><strong>40K+</strong><span>properties listed</span></div>
            <div v-reveal style="--d: .3s"><strong>₹850Cr</strong><span>deals tracked</span></div>
            <div v-reveal style="--d: .4s"><strong>99.9%</strong><span>platform uptime</span></div>
          </div>
        </div>
      </div>

      <div class="marquee">
        <div class="marquee-track">
          <span v-for="(a, i) in [...agencies, ...agencies]" :key="i" class="logo">
            <i />{{ a }}
          </span>
        </div>
      </div>
    </section>

    <section id="modules" class="block soft-frame">
      <div class="wrap">
        <div class="head-row">
          <h2 v-reveal class="title">Everything your<br />agency runs on</h2>
          <p v-reveal class="head-note" style="--d: .1s">
            Nine connected modules.<br /><span>One login, one source of truth.</span>
          </p>
        </div>

        <div ref="track" class="carousel">
          <article
            v-for="(m, i) in modules"
            :key="m.title"
            v-reveal
            class="m-card"
            :style="{ '--d': i * 0.08 + 's' }"
          >
            <img :src="m.img" :alt="m.title" loading="lazy" />
            <span class="m-tag">{{ m.tag }}</span>
            <div class="m-body">
              <strong>{{ m.title }}</strong>
              <small>{{ m.meta }}</small>
            </div>
          </article>
        </div>

        <div class="carousel-foot">
          <NuxtLink to="/register" class="dark-pill">Explore all modules <span>↘</span></NuxtLink>
          <div class="arrows">
            <button type="button" aria-label="Previous" @click="slide(-1)">
              <svg viewBox="0 0 24 24"><path d="M15 6l-6 6 6 6" /></svg>
            </button>
            <button type="button" class="filled" aria-label="Next" @click="slide(1)">
              <svg viewBox="0 0 24 24"><path d="M9 6l6 6-6 6" /></svg>
            </button>
          </div>
        </div>
      </div>
    </section>

    <section id="process" class="block">
      <div class="wrap">
        <div class="split">
          <span v-reveal class="outline-pill">Our process</span>
          <div>
            <h2 v-reveal class="two-tone" style="--d: .1s">
              <b>From sign-up to closed deals</b> through a simple,
              <b>four-step workflow</b>
            </h2>
            <p v-reveal class="sub" style="--d: .2s">Up and running in minutes</p>
          </div>
        </div>

        <div class="process">
          <ol class="steps">
            <li
              v-for="(s, i) in steps"
              :key="s.title"
              class="step"
              :class="{ active: activeStep === i }"
              @mouseenter="activeStep = i"
              @click="activeStep = i"
            >
              <span class="step-n">0{{ i + 1 }}</span>
              <div class="step-main">
                <span class="step-t">{{ s.title }}</span>
                <p class="step-desc">{{ s.text }}</p>
              </div>
              <i class="arrow-dot dark"><svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg></i>
            </li>
          </ol>

          <div class="step-visual">
            <div class="step-imgs">
              <img
                v-for="(s, i) in steps"
                :key="s.title"
                :src="s.img"
                :class="{ show: activeStep === i }"
                alt=""
              />
              <span class="step-count">0{{ activeStep + 1 }} / 04</span>
            </div>
            <div class="badge">
              <svg viewBox="0 0 120 120" class="badge-ring">
                <defs>
                  <path id="ring" d="M60,60 m-46,0 a46,46 0 1,1 92,0 a46,46 0 1,1 -92,0" />
                </defs>
                <text><textPath href="#ring">14-DAY FREE TRIAL • NO CARD NEEDED • </textPath></text>
              </svg>
              <span class="badge-core">
                <svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg>
              </span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <section class="dark-frame">
      <div class="wrap">
        <div class="split">
          <span v-reveal class="outline-pill on-dark">Insights</span>
          <div>
            <h2 v-reveal class="two-tone on-dark" style="--d: .1s">
              <b>See your whole business</b> at a glance, where data
              <b>meets decisions</b>
            </h2>
            <p v-reveal class="sub on-dark" style="--d: .2s">Live reports your team will actually read:</p>
          </div>
        </div>

        <div class="dark-grid">
          <div v-reveal class="dash">
            <div class="dash-head">
              <span class="dots"><i /><i /><i /></span>
              <small>realnest.app/dashboard</small>
            </div>
            <div class="kpis">
              <div><small>Properties</small><strong>1,284</strong><em>▲ 12%</em></div>
              <div><small>Active leads</small><strong>326</strong><em>▲ 32%</em></div>
              <div><small>Revenue</small><strong>₹4.8Cr</strong><em>▲ 18%</em></div>
            </div>
            <div class="chart">
              <div class="chart-head"><strong>Monthly sales</strong><span>2026</span></div>
              <div class="bars">
                <span
                  v-for="(h, i) in bars"
                  :key="i"
                  :style="{ '--h': h + '%', '--d': i * 0.07 + 's' }"
                />
              </div>
            </div>
          </div>

          <div class="feat-grid">
            <article
              v-for="(f, i) in features"
              :key="f.title"
              v-reveal
              class="feat"
              :class="{ light: !f.dark }"
              :style="{ '--d': i * 0.1 + 's' }"
            >
              <strong>{{ f.title }}</strong>
              <p>{{ f.text }}</p>
              <i class="arrow-dot" :class="f.dark ? 'white' : 'dark'">
                <svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg>
              </i>
            </article>
          </div>
        </div>
      </div>
    </section>

    <section id="pricing" class="block">
      <div class="wrap">
        <div class="head-row">
          <h2 v-reveal class="title">Simple plans<br />that grow with you</h2>
          <div v-reveal class="toggle" style="--d: .1s">
            <button :class="{ on: billing === 'monthly' }" @click="billing = 'monthly'">Monthly</button>
            <button :class="{ on: billing === 'yearly' }" @click="billing = 'yearly'">
              Yearly <em>2 months free</em>
            </button>
          </div>
        </div>

        <div class="plans">
          <article
            v-for="(p, i) in plans"
            :key="p.name"
            v-reveal
            class="plan"
            :class="{ hot: p.popular }"
            :style="{ '--d': i * 0.1 + 's' }"
          >
            <div class="plan-top">
              <strong>{{ p.name }}</strong>
              <span v-if="p.popular" class="hot-tag">Most popular</span>
            </div>
            <p class="plan-desc">{{ p.desc }}</p>
            <div class="plan-price">
              <Transition name="swap" mode="out-in">
                <b :key="billing + p.name">{{ price(p.monthly) }}</b>
              </Transition>
              <span v-if="p.monthly !== null">/ {{ billing === 'monthly' ? 'month' : 'year' }}</span>
            </div>
            <ul>
              <li v-for="f in p.features" :key="f">{{ f }}</li>
            </ul>
            <NuxtLink :to="p.monthly === null ? '/contact' : '/register'" class="arrow-pill" :class="p.popular ? 'amber' : 'outline'">
              <span>{{ p.monthly === null ? 'Contact sales' : 'Choose plan' }}</span>
              <i class="arrow-dot"><svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg></i>
            </NuxtLink>
          </article>
        </div>
        <p class="pay-note">Secure payments powered by Razorpay · Cancel anytime</p>
      </div>
    </section>

    <section id="reviews" class="block soft-frame">
      <div class="wrap">
        <div class="head-row">
          <h2 v-reveal class="title">What agencies<br />say about us</h2>
          <p v-reveal class="head-note" style="--d: .1s">Rated 4.9/5<br /><span>by agency owners across India</span></p>
        </div>
        <div class="quotes">
          <figure
            v-for="(t, i) in testimonials"
            :key="t.name"
            v-reveal
            class="quote"
            :style="{ '--d': i * 0.1 + 's' }"
          >
            <span class="stars">★★★★★</span>
            <blockquote>“{{ t.quote }}”</blockquote>
            <figcaption>
              <span class="avatar">{{ initials(t.name) }}</span>
              <div><strong>{{ t.name }}</strong><small>{{ t.role }}</small></div>
            </figcaption>
          </figure>
        </div>
      </div>
    </section>

    <section v-reveal class="cta-frame">
      <div class="cta-media" :style="{ backgroundImage: `url(${img('photo-1460317442991-0ec209397118', 2000)})` }" />
      <div class="cta-shade" />
      <div class="cta-inner">
        <h2>Let's grow your<br /><span>agency together</span></h2>
        <p>Start your 14-day free trial. No credit card required.</p>
        <div class="cta-btns">
          <NuxtLink to="/register" class="arrow-pill amber">
            <span>Create your workspace</span>
            <i class="arrow-dot"><svg viewBox="0 0 24 24"><path d="M7 17L17 7M8 7h9v9" /></svg></i>
          </NuxtLink>
          <NuxtLink to="/login" class="glass-chip big">I already have an account</NuxtLink>
        </div>
      </div>
    </section>

    <footer class="footer">
      <div class="wrap foot">
        <NuxtLink to="/" class="brand dark">
          <span class="brand-mark">
            <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M3 11l9-7 9 7M5 10v10h14V10M10 20v-5h4v5" />
            </svg>
          </span>
          <span>Realnest<small>agency cloud</small></span>
        </NuxtLink>
        <nav>
          <a href="#modules">Modules</a>
          <a href="#process">How it works</a>
          <a href="#pricing">Pricing</a>
          <NuxtLink to="/login">Login</NuxtLink>
          <NuxtLink to="/register">Register</NuxtLink>
        </nav>
        <small>© 2026 Realnest. All rights reserved.</small>
      </div>
    </footer>
  </div>
</template>

<style scoped>
.lp {
  --ease: cubic-bezier(0.22, 1, 0.36, 1);
  --frame: 14px;
  --r-xl: 32px;
  background: var(--color-bg);
  color: var(--color-text);
  overflow-x: hidden;
  padding-top: var(--frame);
}

.wrap {
  width: 100%;
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 32px;
}

.block {
  padding: 120px 0;
}

.split {
  display: grid;
  grid-template-columns: 1fr 2fr;
  gap: 40px;
  align-items: start;
}

.two-tone {
  font-size: clamp(26px, 3.2vw, 40px);
  line-height: 1.22;
  font-weight: 400;
  letter-spacing: -0.02em;
  color: var(--color-muted);
}

.two-tone b {
  font-weight: 600;
  color: var(--color-heading);
}

.two-tone.on-dark {
  color: rgba(226, 232, 240, 0.5);
}

.two-tone.on-dark b {
  color: var(--color-card);
}

.title {
  font-size: clamp(30px, 4vw, 50px);
  font-weight: 600;
  line-height: 1.08;
  letter-spacing: -0.03em;
}

.sub {
  margin-top: 22px;
  font-size: 17px;
  color: var(--color-text);
}

.sub.on-dark {
  color: var(--color-border);
}

.outline-pill {
  display: inline-flex;
  align-items: center;
  height: 34px;
  padding: 0 22px;
  font-size: 13px;
  color: var(--color-heading);
  border: 1px solid var(--color-heading);
  border-radius: var(--radius-pill);
  justify-self: start;
}

.outline-pill.on-dark {
  color: var(--color-card);
  border-color: rgba(255, 255, 255, 0.5);
}

.head-row {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 32px;
  margin-bottom: 48px;
}

.head-note {
  font-size: 14px;
  text-align: right;
  color: var(--color-heading);
}

.head-note span {
  color: var(--color-muted);
}

.arrow-pill {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 14px;
  font-weight: 500;
  color: var(--color-card);
}

.arrow-pill span {
  display: inline-flex;
  align-items: center;
  height: 46px;
  padding: 0 26px;
  border-radius: var(--radius-pill);
  background: var(--color-primary);
  transition: background 0.3s var(--ease), color 0.3s var(--ease);
}

.arrow-dot {
  width: 46px;
  height: 46px;
  flex-shrink: 0;
  display: grid;
  place-items: center;
  border-radius: 50%;
  background: var(--color-primary);
  color: var(--color-card);
  transition: transform 0.4s var(--ease), background 0.3s var(--ease), color 0.3s var(--ease);
}

.arrow-dot svg,
.badge-core svg {
  width: 18px;
  height: 18px;
  fill: none;
  stroke: currentColor;
  stroke-width: 2;
  stroke-linecap: round;
  stroke-linejoin: round;
}

.arrow-pill:hover {
  color: var(--color-card);
}

.arrow-pill:hover span,
.arrow-pill:hover .arrow-dot {
  background: var(--color-primary-dark);
}

.arrow-pill:hover .arrow-dot {
  transform: rotate(45deg);
}

.arrow-pill.light span,
.arrow-pill.light .arrow-dot {
  background: var(--color-card);
  color: var(--color-heading);
}

.arrow-pill.light:hover span,
.arrow-pill.light:hover .arrow-dot {
  background: var(--color-primary-light);
  color: var(--color-primary-dark);
}

.arrow-pill.amber span,
.arrow-pill.amber .arrow-dot {
  background: var(--color-accent);
  color: var(--color-navy);
}

.arrow-pill.amber:hover span,
.arrow-pill.amber:hover .arrow-dot {
  background: var(--color-card);
  color: var(--color-navy);
}

.arrow-pill.outline span,
.arrow-pill.outline .arrow-dot {
  background: transparent;
  color: var(--color-heading);
  border: 1px solid var(--color-border);
}

.arrow-pill.outline:hover span,
.arrow-pill.outline:hover .arrow-dot {
  background: var(--color-navy);
  color: var(--color-card);
  border-color: var(--color-navy);
}

.arrow-dot.dark {
  background: var(--color-navy);
  color: var(--color-card);
}

.arrow-dot.white {
  background: var(--color-card);
  color: var(--color-navy);
}

.dark-pill {
  display: inline-flex;
  align-items: center;
  gap: 14px;
  height: 48px;
  padding: 0 28px;
  font-size: 14px;
  color: var(--color-card);
  background: var(--color-navy);
  border-radius: var(--radius-pill);
  transition: background 0.3s var(--ease), gap 0.3s var(--ease);
}

.dark-pill:hover {
  color: var(--color-card);
  background: var(--color-primary);
  gap: 20px;
}

.nav {
  position: fixed;
  z-index: 60;
  top: calc(var(--frame) + 16px);
  left: calc(var(--frame) + 24px);
  right: calc(var(--frame) + 24px);
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24px;
  padding: 7px 7px 7px 14px;
  border: 1px solid transparent;
  border-radius: var(--radius-pill);
  transition: background 0.4s var(--ease), border-color 0.4s var(--ease), top 0.4s var(--ease);
}

.nav.solid {
  top: 10px;
  background: rgba(255, 255, 255, 0.92);
  backdrop-filter: blur(16px);
  border-color: var(--color-border);
}

.brand {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  color: var(--color-card);
  font-size: 19px;
  font-weight: 500;
  line-height: 1;
  transition: color 0.3s;
}

.brand:hover {
  color: inherit;
}

.brand small {
  display: block;
  margin-top: 3px;
  font-size: 9px;
  font-weight: 400;
  letter-spacing: 0.3em;
  text-transform: uppercase;
  opacity: 0.75;
}

.brand-mark {
  width: 38px;
  height: 38px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  border: 1.5px solid currentColor;
}

.nav.solid .brand,
.brand.dark {
  color: var(--color-heading);
}

.nav-pill {
  display: flex;
  gap: 2px;
  padding: 4px;
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.14);
  border: 1px solid rgba(255, 255, 255, 0.3);
  backdrop-filter: blur(12px);
}

.nav-pill a {
  padding: 8px 18px;
  font-size: 14px;
  color: var(--color-card);
  border-radius: var(--radius-pill);
  transition: background 0.3s, color 0.3s;
}

.nav-pill a:hover {
  background: rgba(255, 255, 255, 0.2);
  color: var(--color-card);
}

.nav.solid .nav-pill {
  background: var(--color-bg);
  border-color: var(--color-border);
}

.nav.solid .nav-pill a {
  color: var(--color-text);
}

.nav.solid .nav-pill a:hover {
  background: var(--color-primary-light);
  color: var(--color-primary-dark);
}

.nav-actions {
  display: flex;
  align-items: center;
  gap: 18px;
}

.nav-login {
  font-size: 14px;
  color: var(--color-card);
}

.nav-login:hover {
  color: var(--color-primary-light);
}

.nav.solid .nav-login {
  color: var(--color-heading);
}

.nav.solid .nav-login:hover {
  color: var(--color-primary);
}

.nav .arrow-pill span {
  height: 42px;
  padding: 0 22px;
}

.nav .arrow-pill .arrow-dot {
  width: 42px;
  height: 42px;
}

.hero {
  position: relative;
  margin: 0 var(--frame);
  min-height: max(680px, calc(100vh - var(--frame) * 2));
  display: flex;
  flex-direction: column;
  padding: 150px 56px 40px;
  border-radius: var(--r-xl);
  overflow: hidden;
  color: var(--color-card);
  isolation: isolate;
}

.hero-media {
  position: absolute;
  inset: 0;
  z-index: -2;
  background-size: cover;
  background-position: center 55%;
  animation: kenburns 22s ease-out forwards;
}

.hero-shade {
  position: absolute;
  inset: 0;
  z-index: -1;
  background:
    linear-gradient(90deg, rgba(15, 23, 42, 0.82) 0%, rgba(15, 23, 42, 0.55) 40%, rgba(15, 23, 42, 0.1) 75%),
    linear-gradient(180deg, rgba(15, 23, 42, 0.45) 0%, transparent 25%, transparent 70%, rgba(15, 23, 42, 0.6) 100%);
}

.hero-content {
  max-width: 680px;
}

.hero-eyebrow {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  height: 34px;
  padding: 0 16px;
  font-size: 13px;
  color: var(--color-primary-light);
  border-radius: var(--radius-pill);
  background: rgba(15, 118, 110, 0.35);
  border: 1px solid rgba(204, 251, 241, 0.35);
}

.live {
  position: relative;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--color-primary-light);
}

.live::after {
  content: '';
  position: absolute;
  inset: 0;
  border-radius: 50%;
  background: var(--color-primary-light);
  animation: ping 1.8s ease-out infinite;
}

.hero h1 {
  margin: 22px 0 0;
  font-size: clamp(36px, 4.8vw, 64px);
  font-weight: 600;
  line-height: 1.05;
  letter-spacing: -0.035em;
  color: var(--color-card);
}

.hero h1 span {
  font-weight: 400;
  color: var(--color-primary-light);
}

.hero-content p {
  max-width: 480px;
  margin: 22px 0 34px;
  font-size: 17px;
  line-height: 1.65;
  color: var(--color-border);
}

.hero-ctas {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 14px;
}

.hero-bottom {
  margin-top: auto;
  padding-top: 56px;
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 32px;
}

.glass-chip {
  display: inline-flex;
  align-items: center;
  height: 38px;
  padding: 0 18px;
  font-size: 13px;
  color: var(--color-card);
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.1);
  border: 1px solid rgba(255, 255, 255, 0.4);
  backdrop-filter: blur(10px);
  transition: background 0.3s, border-color 0.3s;
}

.glass-chip:hover {
  background: rgba(255, 255, 255, 0.22);
  border-color: var(--color-card);
  color: var(--color-card);
}

.glass-chip.big {
  height: 46px;
  padding: 0 24px;
  font-size: 14px;
}

.hero-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  max-width: 420px;
}

.hero-cards {
  width: 600px;
  flex-shrink: 0;
}

.hc-progress {
  display: flex;
  align-items: center;
  gap: 14px;
  padding: 0 4px 12px;
  font-size: 13px;
}

.hc-progress i {
  flex: 1;
  height: 1px;
  position: relative;
  overflow: hidden;
  background: rgba(255, 255, 255, 0.3);
}

.hc-progress b {
  position: absolute;
  inset: 0;
  background: var(--color-card);
  transform-origin: left;
  animation: progress 5s linear infinite;
}

.hc-row {
  display: flex;
  gap: 12px;
}

.glass-card {
  flex: 1;
  display: flex;
  gap: 14px;
  padding: 10px;
  border-radius: 18px;
  background: rgba(15, 23, 42, 0.35);
  border: 1px solid rgba(255, 255, 255, 0.25);
  backdrop-filter: blur(14px);
  transition: transform 0.4s var(--ease), background 0.3s;
}

.glass-card:hover {
  transform: translateY(-6px);
  background: rgba(15, 23, 42, 0.5);
}

.glass-card img {
  width: 86px;
  height: 86px;
  flex-shrink: 0;
  object-fit: cover;
  border-radius: 12px;
}

.glass-card div {
  display: flex;
  flex-direction: column;
  padding: 4px 0;
  min-width: 0;
}

.glass-card strong {
  font-size: 15px;
  font-weight: 500;
}

.glass-card small {
  font-size: 13px;
  color: var(--color-border);
}

.glass-card em {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  margin-top: auto;
  font-size: 11px;
  font-style: normal;
  color: var(--color-border);
}

.dot-ok,
.dot-info {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background: var(--color-success);
}

.dot-info {
  background: var(--color-info);
}

.stats {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 24px;
  margin-top: 64px;
  padding-top: 40px;
  border-top: 1px solid var(--color-border);
}

.stats strong {
  display: block;
  font-size: clamp(32px, 3.6vw, 48px);
  font-weight: 600;
  letter-spacing: -0.03em;
  color: var(--color-heading);
}

.stats span {
  font-size: 13px;
  color: var(--color-muted);
}

.marquee {
  margin-top: 90px;
  overflow: hidden;
  -webkit-mask-image: linear-gradient(90deg, transparent, #000 12%, #000 88%, transparent);
  mask-image: linear-gradient(90deg, transparent, #000 12%, #000 88%, transparent);
}

.marquee-track {
  display: flex;
  gap: 64px;
  width: max-content;
  animation: marquee 32s linear infinite;
}

.marquee:hover .marquee-track {
  animation-play-state: paused;
}

.logo {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  font-size: 20px;
  font-weight: 600;
  color: var(--color-muted);
  white-space: nowrap;
  transition: color 0.3s;
}

.logo:hover {
  color: var(--color-primary);
}

.logo i {
  width: 24px;
  height: 24px;
  border-radius: 7px;
  border: 5px solid currentColor;
}

.soft-frame {
  margin: 0 var(--frame);
  border-radius: var(--r-xl);
  background: var(--color-card);
  border: 1px solid var(--color-border);
}

.carousel {
  display: flex;
  gap: 18px;
  overflow-x: auto;
  scroll-snap-type: x mandatory;
  scrollbar-width: none;
}

.carousel::-webkit-scrollbar {
  display: none;
}

.m-card {
  position: relative;
  flex: 0 0 300px;
  height: 400px;
  border-radius: 22px;
  overflow: hidden;
  scroll-snap-align: start;
  cursor: pointer;
}

.m-card img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  transition: transform 1s var(--ease);
}

.m-card::after {
  content: '';
  position: absolute;
  inset: 0;
  background: linear-gradient(180deg, transparent 45%, rgba(15, 23, 42, 0.85) 100%);
}

.m-card:hover img {
  transform: scale(1.08);
}

.m-tag {
  position: absolute;
  z-index: 1;
  top: 16px;
  right: 16px;
  padding: 5px 14px;
  font-size: 12px;
  color: var(--color-card);
  border-radius: var(--radius-pill);
  border: 1px solid rgba(255, 255, 255, 0.6);
  background: rgba(15, 23, 42, 0.3);
  backdrop-filter: blur(6px);
}

.m-body {
  position: absolute;
  z-index: 1;
  left: 20px;
  right: 20px;
  bottom: 20px;
  color: var(--color-card);
  transition: transform 0.5s var(--ease);
}

.m-card:hover .m-body {
  transform: translateY(-6px);
}

.m-body strong {
  display: block;
  font-size: 19px;
  font-weight: 500;
}

.m-body small {
  font-size: 13px;
  color: var(--color-border);
}

.carousel-foot {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-top: 36px;
}

.arrows {
  display: flex;
  gap: 10px;
}

.arrows button {
  width: 48px;
  height: 48px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  border: 1px solid var(--color-border);
  background: var(--color-card);
  color: var(--color-heading);
  cursor: pointer;
  transition: transform 0.3s var(--ease), background 0.3s, color 0.3s;
}

.arrows button svg {
  width: 18px;
  height: 18px;
  fill: none;
  stroke: currentColor;
  stroke-width: 2;
}

.arrows button:hover {
  transform: scale(1.08);
  border-color: var(--color-primary);
  color: var(--color-primary);
}

.arrows button.filled {
  background: var(--color-navy);
  border-color: var(--color-navy);
  color: var(--color-card);
}

.arrows button.filled:hover {
  background: var(--color-primary);
  border-color: var(--color-primary);
}

.process {
  display: grid;
  grid-template-columns: 1.2fr 1fr;
  gap: 56px;
  margin-top: 64px;
  align-items: start;
}

.steps {
  list-style: none;
  margin: 0;
  padding: 0;
  border-top: 1px solid var(--color-border);
}

.step {
  display: flex;
  align-items: flex-start;
  gap: 28px;
  padding: 22px 18px;
  border-bottom: 1px solid var(--color-border);
  cursor: pointer;
  transition: background 0.4s var(--ease), border-radius 0.4s var(--ease);
}

.step:hover {
  background: var(--color-bg);
}

.step-n {
  padding-top: 10px;
  min-width: 28px;
  font-size: 16px;
  color: var(--color-muted);
  transition: color 0.3s;
}

.step-main {
  flex: 1;
  min-width: 0;
}

.step-t {
  display: block;
  padding-top: 8px;
  font-size: 20px;
  color: var(--color-heading);
  transition: transform 0.4s var(--ease);
}

.step-desc {
  max-height: 0;
  overflow: hidden;
  opacity: 0;
  font-size: 14px;
  line-height: 1.65;
  color: var(--color-muted);
  transition: max-height 0.5s var(--ease), opacity 0.4s var(--ease), margin 0.4s var(--ease);
}

.step .arrow-dot {
  width: 46px;
  height: 46px;
}

.step.active {
  background: var(--color-primary-light);
  border-radius: 16px;
  border-bottom-color: transparent;
}

.step.active .step-n {
  color: var(--color-primary-dark);
}

.step.active .step-t {
  transform: translateX(4px);
}

.step.active .step-desc {
  max-height: 120px;
  opacity: 1;
  margin-top: 8px;
}

.step.active .arrow-dot {
  background: var(--color-accent);
  color: var(--color-navy);
  transform: rotate(45deg);
}

.step-visual {
  position: relative;
  padding: 40px 28px 0 0;
}

.step-imgs {
  position: relative;
  aspect-ratio: 4 / 3.4;
  border-radius: 24px;
  overflow: hidden;
  background: var(--color-border);
}

.step-imgs img {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  opacity: 0;
  transform: scale(1.06);
  transition: opacity 0.7s var(--ease), transform 1.2s var(--ease);
}

.step-imgs img.show {
  opacity: 1;
  transform: none;
}

.step-count {
  position: absolute;
  left: 16px;
  bottom: 16px;
  padding: 6px 14px;
  font-size: 12px;
  color: var(--color-card);
  border-radius: var(--radius-pill);
  background: rgba(15, 23, 42, 0.45);
  backdrop-filter: blur(8px);
}

.badge {
  position: absolute;
  z-index: 2;
  top: 0;
  right: 0;
  width: 120px;
  height: 120px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  background: var(--color-primary);
  color: var(--color-card);
  border: 6px solid var(--color-bg);
}

.badge-ring {
  position: absolute;
  inset: 0;
  animation: spin 16s linear infinite;
}

.badge-ring text {
  font-size: 10px;
  letter-spacing: 0.18em;
  fill: var(--color-card);
}

.badge-core {
  width: 42px;
  height: 42px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  background: var(--color-accent);
  color: var(--color-navy);
}

.dark-frame {
  margin: 0 var(--frame);
  padding: 110px 0;
  border-radius: var(--r-xl);
  background: var(--color-navy);
  color: var(--color-border);
}

.dark-grid {
  display: grid;
  grid-template-columns: 1.15fr 1fr;
  gap: 20px;
  margin-top: 64px;
}

.dash {
  padding: 22px;
  border-radius: 24px;
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid rgba(255, 255, 255, 0.08);
}

.dash-head {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 20px;
}

.dash-head small {
  font-size: 12px;
  color: var(--color-muted);
}

.dots {
  display: flex;
  gap: 6px;
}

.dots i {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.15);
}

.kpis {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 12px;
}

.kpis div {
  padding: 16px;
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.05);
}

.kpis small {
  font-size: 12px;
  color: var(--color-muted);
}

.kpis strong {
  display: block;
  margin: 4px 0 2px;
  font-size: 24px;
  font-weight: 600;
  color: var(--color-card);
}

.kpis em {
  font-size: 12px;
  font-style: normal;
  color: var(--color-primary-light);
}

.chart {
  margin-top: 12px;
  padding: 18px;
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.05);
}

.chart-head {
  display: flex;
  justify-content: space-between;
  margin-bottom: 18px;
  font-size: 14px;
  color: var(--color-card);
}

.chart-head span {
  font-size: 12px;
  color: var(--color-muted);
}

.bars {
  height: 180px;
  display: flex;
  align-items: flex-end;
  gap: 12px;
}

.bars span {
  flex: 1;
  height: 0;
  border-radius: 8px 8px 3px 3px;
  background: var(--color-primary);
  transition: height 1s var(--ease);
  transition-delay: calc(var(--d) + 0.3s);
}

.bars span:last-child {
  background: var(--color-accent);
}

.dash:not(.reveal) .bars span,
.dash.in .bars span {
  height: var(--h);
}

.feat-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
}

.feat {
  display: flex;
  flex-direction: column;
  min-height: 220px;
  padding: 24px;
  border-radius: 22px;
  background: rgba(255, 255, 255, 0.06);
  border: 1px solid rgba(255, 255, 255, 0.1);
  transition: transform 0.4s var(--ease), background 0.3s;
}

.feat:hover {
  transform: translateY(-6px);
}

.feat strong {
  font-size: 17px;
  font-weight: 500;
  color: var(--color-card);
}

.feat p {
  margin-top: 10px;
  font-size: 13px;
  line-height: 1.6;
  color: rgba(226, 232, 240, 0.7);
}

.feat .arrow-dot {
  margin-top: auto;
  align-self: flex-end;
  width: 38px;
  height: 38px;
}

.feat:hover .arrow-dot {
  transform: rotate(45deg);
}

.feat.light {
  background: var(--color-card);
  border-color: var(--color-card);
}

.feat.light strong {
  color: var(--color-heading);
}

.feat.light p {
  color: var(--color-muted);
}

.feat.light .arrow-dot.dark {
  background: var(--color-primary);
}

.toggle {
  display: inline-flex;
  gap: 4px;
  padding: 5px;
  border-radius: var(--radius-pill);
  background: var(--color-card);
  border: 1px solid var(--color-border);
}

.toggle button {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  height: 40px;
  padding: 0 22px;
  font-size: 14px;
  border: 0;
  border-radius: var(--radius-pill);
  background: transparent;
  color: var(--color-muted);
  cursor: pointer;
  transition: background 0.3s, color 0.3s;
}

.toggle button.on {
  background: var(--color-primary);
  color: var(--color-card);
}

.toggle em {
  font-style: normal;
  font-size: 11px;
  padding: 2px 8px;
  border-radius: var(--radius-pill);
  background: var(--color-accent);
  color: var(--color-navy);
}

.plans {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 18px;
}

.plan {
  display: flex;
  flex-direction: column;
  padding: 32px;
  border-radius: 26px;
  background: var(--color-card);
  border: 1px solid var(--color-border);
  transition: transform 0.4s var(--ease), border-color 0.4s var(--ease);
}

.plan:hover {
  transform: translateY(-8px);
  border-color: var(--color-primary);
}

.plan-top {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.plan-top strong {
  font-size: 20px;
  font-weight: 500;
  color: var(--color-heading);
}

.hot-tag {
  padding: 4px 12px;
  font-size: 12px;
  border-radius: var(--radius-pill);
  background: var(--color-accent);
  color: var(--color-navy);
}

.plan-desc {
  margin-top: 8px;
  font-size: 14px;
  color: var(--color-muted);
}

.plan-price {
  display: flex;
  align-items: baseline;
  gap: 8px;
  margin: 28px 0;
  padding-bottom: 28px;
  border-bottom: 1px solid var(--color-border);
}

.plan-price b {
  display: inline-block;
  font-size: 46px;
  font-weight: 600;
  letter-spacing: -0.03em;
  color: var(--color-heading);
}

.plan-price span {
  font-size: 14px;
  color: var(--color-muted);
}

.plan ul {
  list-style: none;
  margin: 0 0 32px;
  padding: 0;
  display: grid;
  gap: 14px;
}

.plan li {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 14px;
}

.plan li::before {
  content: '';
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--color-primary);
  box-shadow: 0 0 0 4px var(--color-primary-light);
}

.plan .arrow-pill {
  margin-top: auto;
}

.plan .arrow-pill span {
  flex: 1;
  justify-content: center;
}

.plan.hot {
  background: var(--color-navy);
  border-color: var(--color-navy);
  color: var(--color-border);
}

.plan.hot:hover {
  border-color: var(--color-accent);
}

.plan.hot .plan-top strong,
.plan.hot .plan-price b {
  color: var(--color-card);
}

.plan.hot .plan-desc,
.plan.hot .plan-price span {
  color: var(--color-muted);
}

.plan.hot .plan-price {
  border-color: rgba(255, 255, 255, 0.1);
}

.plan.hot li::before {
  background: var(--color-accent);
  box-shadow: 0 0 0 4px rgba(245, 158, 11, 0.2);
}

.pay-note {
  margin-top: 28px;
  text-align: center;
  font-size: 13px;
  color: var(--color-muted);
}

.quotes {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 18px;
}

.quote {
  display: flex;
  flex-direction: column;
  margin: 0;
  padding: 30px;
  border-radius: 24px;
  background: var(--color-bg);
  border: 1px solid var(--color-border);
  transition: transform 0.4s var(--ease), border-color 0.4s var(--ease);
}

.quote:hover {
  transform: translateY(-6px);
  border-color: var(--color-primary);
}

.stars {
  font-size: 14px;
  letter-spacing: 3px;
  color: var(--color-accent);
}

.quote blockquote {
  margin: 16px 0 28px;
  font-size: 16px;
  line-height: 1.65;
  color: var(--color-heading);
}

.quote figcaption {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-top: auto;
}

.avatar {
  width: 44px;
  height: 44px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  font-size: 14px;
  font-weight: 600;
  background: var(--color-primary);
  color: var(--color-card);
}

.quote strong {
  display: block;
  font-size: 14px;
  color: var(--color-heading);
}

.quote small {
  font-size: 12px;
  color: var(--color-muted);
}

.cta-frame {
  position: relative;
  margin: 120px var(--frame) var(--frame);
  min-height: 520px;
  display: flex;
  align-items: center;
  border-radius: var(--r-xl);
  overflow: hidden;
  isolation: isolate;
}

.cta-media {
  position: absolute;
  inset: 0;
  z-index: -2;
  background-size: cover;
  background-position: center;
  transform: scale(1.1);
  transition: transform 2s var(--ease);
}

.cta-frame.in .cta-media,
.cta-frame:not(.reveal) .cta-media {
  transform: scale(1);
}

.cta-shade {
  position: absolute;
  inset: 0;
  z-index: -1;
  background: linear-gradient(90deg, rgba(15, 23, 42, 0.92) 0%, rgba(15, 23, 42, 0.65) 55%, rgba(15, 118, 110, 0.45) 100%);
}

.cta-inner {
  padding: 80px 64px;
  color: var(--color-card);
}

.cta-inner h2 {
  font-size: clamp(34px, 5vw, 64px);
  font-weight: 600;
  line-height: 1.04;
  letter-spacing: -0.035em;
  color: var(--color-card);
}

.cta-inner h2 span {
  font-weight: 400;
  color: var(--color-primary-light);
}

.cta-inner p {
  margin: 20px 0 36px;
  font-size: 17px;
  color: var(--color-border);
}

.cta-btns {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 14px;
}

.footer {
  padding: 40px 0 48px;
}

.foot {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 24px;
}

.foot nav {
  display: flex;
  flex-wrap: wrap;
  gap: 28px;
}

.foot nav a {
  font-size: 14px;
  color: var(--color-muted);
}

.foot nav a:hover {
  color: var(--color-primary);
}

.foot > small {
  font-size: 13px;
  color: var(--color-muted);
}

.fade-up {
  opacity: 0;
  animation: fadeUp 1s var(--ease) forwards;
  animation-delay: var(--d, 0s);
}

.reveal {
  opacity: 0;
  transform: translateY(40px);
  transition: opacity 0.9s var(--ease), transform 0.9s var(--ease);
  transition-delay: var(--d, 0s);
}

.reveal.in {
  opacity: 1;
  transform: none;
}

.m-card.reveal.in:hover,
.feat.reveal.in:hover,
.quote.reveal.in:hover {
  transform: translateY(-6px);
  transition-delay: 0s;
}

.plan.reveal.in:hover {
  transform: translateY(-8px);
  transition-delay: 0s;
}

.swap-enter-active,
.swap-leave-active {
  transition: opacity 0.3s var(--ease), transform 0.3s var(--ease);
}

.swap-enter-from {
  opacity: 0;
  transform: translateY(10px);
}

.swap-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}

@keyframes fadeUp {
  from { opacity: 0; transform: translateY(32px); }
  to   { opacity: 1; transform: none; }
}

@keyframes kenburns {
  from { transform: scale(1.15); }
  to   { transform: scale(1); }
}

@keyframes progress {
  from { transform: scaleX(0); }
  to   { transform: scaleX(1); }
}

@keyframes marquee {
  to { transform: translateX(-50%); }
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

@keyframes ping {
  0%   { transform: scale(1); opacity: 0.7; }
  100% { transform: scale(2.6); opacity: 0; }
}

@media (prefers-reduced-motion: reduce) {
  .fade-up,
  .reveal {
    opacity: 1;
    transform: none;
    animation: none;
    transition: none;
  }
  .hero-media,
  .hc-progress b,
  .marquee-track,
  .badge-ring,
  .live::after {
    animation: none;
  }
  .bars span {
    height: var(--h);
    transition: none;
  }
}

@media (max-width: 1180px) {
  .hero-cards {
    display: none;
  }

  .dark-grid,
  .process {
    grid-template-columns: 1fr;
  }

  .step-visual {
    max-width: 560px;
  }
}

@media (max-width: 900px) {
  .lp {
    --frame: 8px;
  }

  .nav-pill,
  .nav-login {
    display: none;
  }

  .nav {
    left: calc(var(--frame) + 10px);
    right: calc(var(--frame) + 10px);
  }

  .hero {
    padding: 120px 24px 28px;
    min-height: 620px;
  }

  .hero-shade {
    background: linear-gradient(180deg, rgba(15, 23, 42, 0.7) 0%, rgba(15, 23, 42, 0.55) 60%, rgba(15, 23, 42, 0.75) 100%);
  }

  .block,
  .dark-frame {
    padding: 80px 0;
  }

  .wrap {
    padding: 0 20px;
  }

  .split {
    grid-template-columns: 1fr;
    gap: 20px;
  }

  .stats {
    grid-template-columns: repeat(2, 1fr);
  }

  .plans,
  .quotes {
    grid-template-columns: 1fr;
  }

  .head-row {
    flex-direction: column;
    align-items: flex-start;
  }

  .head-note {
    text-align: left;
  }

  .cta-inner {
    padding: 56px 24px;
  }
}

@media (max-width: 560px) {
  .feat-grid,
  .kpis {
    grid-template-columns: 1fr;
  }

  .m-card {
    flex-basis: 260px;
    height: 340px;
  }

  .step {
    gap: 14px;
    padding: 18px 12px;
  }

  .step-t {
    font-size: 17px;
  }

  .badge {
    width: 96px;
    height: 96px;
  }

  .nav .arrow-pill span {
    padding: 0 16px;
  }
}
</style>