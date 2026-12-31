<script setup lang="ts">
definePageMeta({ layout: false })

const route = useRoute()
const next = safeRedirect(route.query.redirect)
const expired = route.query.expired === '1'
if (!expired) useRedirectWhenSignedIn(next)
const { form, loading, errorMessage, submit: handleLogin } = useLogin(next)

const supabase = useSupabaseClient()
onMounted(async () => {
  if (!expired) return
  await supabase.auth.signOut({ scope: 'local' })
  errorMessage.value = 'The server rejected your session. Please sign in again.'
})

const showPassword = ref(false)
</script>

<template>
  <main class="login">
    <section class="hero">
      <NuxtLink to="/" class="brand">
        <span class="brand-logo">
          <svg viewBox="0 0 24 24" width="20" height="20" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M3 11l9-7 9 7" />
            <path d="M5 10v10h14V10" />
            <path d="M10 20v-5h4v5" />
          </svg>
        </span>
        <span class="brand-name">Realnest</span>
      </NuxtLink>

      <div class="hero-copy">
        <h2>Find your sweet home</h2>
        <p>Schedule visits in just a few clicks</p>
        <div class="dots">
          <span class="dot active" />
          <span class="dot" />
          <span class="dot" />
        </div>
      </div>
    </section>

    <section class="panel">
      <div class="panel-top">
        <NuxtLink :to="{ path: '/register', query: route.query }" class="top-btn">Register</NuxtLink>
      </div>

      <div class="form-wrap">
        <h1>Welcome Back to Realnest!</h1>
        <p class="subtitle">Sign in to your account</p>

        <form @submit.prevent="handleLogin" class="form">
          <div class="field">
            <label for="email">Your Email</label>
            <input
              id="email"
              v-model="form.email"
              type="email"
              class="input"
              required
              autocomplete="email"
              placeholder="you@example.com"
            />
          </div>

          <div class="field">
            <label for="password">Password</label>
            <div class="input-icon">
              <input
                id="password"
                v-model="form.password"
                :type="showPassword ? 'text' : 'password'"
                class="input"
                required
                autocomplete="current-password"
                placeholder="••••••••"
              />
              <button
                type="button"
                class="eye"
                :aria-label="showPassword ? 'Hide password' : 'Show password'"
                @click="showPassword = !showPassword"
              >
                <svg v-if="!showPassword" viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.8">
                  <path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7S1 12 1 12z" />
                  <circle cx="12" cy="12" r="3" />
                </svg>
                <svg v-else viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.8">
                  <path d="M17.94 17.94A10.94 10.94 0 0 1 12 19c-7 0-11-7-11-7a20.3 20.3 0 0 1 5.06-5.94M9.9 4.24A10.4 10.4 0 0 1 12 4c7 0 11 7 11 7a20.6 20.6 0 0 1-3.17 4.19M1 1l22 22" />
                </svg>
              </button>
            </div>
          </div>

          <div class="row">
            <label class="remember">
              <input type="checkbox" />
              <span>Remember Me</span>
            </label>
            <NuxtLink to="/forgot-password" class="forgot">Forgot Password?</NuxtLink>
          </div>

          <p v-if="errorMessage" class="error">
            {{ errorMessage }}
          </p>

          <button type="submit" class="submit" :disabled="loading">
            {{ loading ? 'Logging in...' : 'Login' }}
          </button>
        </form>

        <div class="divider"><span>Instant Login</span></div>

        <div class="socials">
          <button type="button" class="social">
            <svg width="16" height="16" viewBox="0 0 48 48">
              <path fill="#FFC107" d="M43.6 20.5H42V20H24v8h11.3C33.7 32.7 29.2 36 24 36c-6.6 0-12-5.4-12-12s5.4-12 12-12c3.1 0 5.8 1.2 7.9 3.1l5.7-5.7C34 6.1 29.3 4 24 4 12.9 4 4 12.9 4 24s8.9 20 20 20 20-8.9 20-20c0-1.3-.1-2.4-.4-3.5z" />
              <path fill="#FF3D00" d="M6.3 14.7l6.6 4.8C14.7 15.1 19 12 24 12c3.1 0 5.8 1.2 7.9 3.1l5.7-5.7C34 6.1 29.3 4 24 4 16.3 4 9.7 8.3 6.3 14.7z" />
              <path fill="#4CAF50" d="M24 44c5.2 0 9.9-2 13.4-5.2l-6.2-5.2C29.2 35.1 26.7 36 24 36c-5.2 0-9.6-3.3-11.3-8l-6.5 5C9.5 39.6 16.2 44 24 44z" />
              <path fill="#1976D2" d="M43.6 20.5H42V20H24v8h11.3c-.8 2.2-2.2 4.2-4.1 5.6l6.2 5.2C37 39.2 44 34 44 24c0-1.3-.1-2.4-.4-3.5z" />
            </svg>
            Continue with Google
          </button>
          <button type="button" class="social">
            <svg width="16" height="16" viewBox="0 0 24 24">
              <rect width="24" height="24" rx="3" fill="#1877F2" />
              <path fill="#fff" d="M16.5 24v-9.3h3.1l.5-3.6h-3.6V8.8c0-1 .3-1.8 1.8-1.8h1.9V3.8c-.3 0-1.5-.1-2.8-.1-2.8 0-4.6 1.7-4.6 4.8v2.6H9.6v3.6h3.2V24h3.7z" />
            </svg>
            Continue with Facebook
          </button>
        </div>

        <p class="footer-text">
          Don't have an account?
          <NuxtLink :to="{ path: '/register', query: route.query }">Register</NuxtLink>
        </p>
      </div>
    </section>
  </main>
</template>

<style scoped>
.login {
  min-height: 100vh;
  display: grid;
  grid-template-columns: 1fr 1fr;
  background: var(--color-card);
  color: var(--color-text);
}

.hero {
  position: sticky;
  top: 0;
  height: 100vh;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: 40px 56px 56px;
  color: var(--color-card);
  background:
    linear-gradient(to bottom, rgba(15, 23, 42, 0) 50%, rgba(15, 23, 42, 0.6) 100%),
    url('https://images.unsplash.com/photo-1600585154340-be6161a56a0c?auto=format&fit=crop&w=1400&q=80') center / cover no-repeat;
}

.brand {
  display: inline-flex;
  align-items: center;
  gap: 14px;
  align-self: flex-start;
}

.brand-logo {
  width: 42px;
  height: 42px;
  border-radius: 50%;
  background: var(--color-card);
  display: grid;
  place-items: center;
  color: var(--color-primary);
}

.brand-name {
  font-size: 18px;
  font-weight: 500;
  color: var(--color-card);
  text-shadow: 0 1px 8px rgba(15, 23, 42, 0.35);
}

.hero-copy h2 {
  font-size: 36px;
  font-weight: 600;
  color: var(--color-card);
  margin-bottom: 16px;
}

.hero-copy p {
  font-size: 15px;
  line-height: 1.6;
  max-width: 280px;
  color: var(--color-card);
  opacity: 0.9;
}

.dots {
  display: flex;
  align-items: center;
  gap: 6px;
  margin-top: 32px;
}

.dot {
  width: 5px;
  height: 5px;
  border-radius: var(--radius-pill);
  background: var(--color-card);
  opacity: 0.6;
}

.dot.active {
  width: 36px;
  height: 4px;
  opacity: 1;
}

.panel {
  display: flex;
  flex-direction: column;
  padding: 32px 36px 40px;
  background: var(--color-card);
}

.panel-top {
  display: flex;
  justify-content: flex-end;
}

.top-btn {
  display: inline-flex;
  align-items: center;
  height: 38px;
  padding: 0 34px;
  border-radius: var(--radius-pill);
  background: var(--color-primary);
  color: var(--color-card);
  font-size: 14px;
  font-weight: 500;
  transition: background var(--transition);
}

.top-btn:hover {
  background: var(--color-primary-dark);
  color: var(--color-card);
}

.form-wrap {
  width: 100%;
  max-width: 340px;
  margin: auto;
  padding: 32px 0;
}

h1 {
  font-size: 26px;
  font-weight: 600;
  color: var(--color-heading);
  margin-bottom: 10px;
}

.subtitle {
  font-size: 13px;
  color: var(--color-muted);
  margin-bottom: 40px;
}

.form {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.field label {
  display: block;
  font-size: 13px;
  font-weight: 500;
  color: var(--color-heading);
  margin-bottom: 8px;
}

.input {
  height: 42px;
  font-size: 14px;
  color: var(--color-heading);
  background: var(--color-card);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
}

.input:focus {
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-light);
}

.input-icon {
  position: relative;
}

.input-icon .input {
  padding-right: 42px;
}

.eye {
  position: absolute;
  right: 10px;
  top: 50%;
  transform: translateY(-50%);
  border: 0;
  background: transparent;
  color: var(--color-muted);
  cursor: pointer;
  padding: 4px;
  display: grid;
  place-items: center;
}

.eye:hover {
  color: var(--color-primary);
}

.row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-top: -6px;
  font-size: 12px;
}

.remember {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  color: var(--color-text);
  cursor: pointer;
}

.remember input {
  width: 14px;
  height: 14px;
  margin: 0;
  accent-color: var(--color-primary);
  cursor: pointer;
}

.forgot {
  color: var(--color-primary);
}

.forgot:hover {
  color: var(--color-primary-dark);
}

.error {
  padding: 10px 12px;
  font-size: 13px;
  color: var(--color-danger);
  background: var(--color-card);
  border: 1px solid var(--color-danger);
  border-radius: var(--radius-sm);
}

.submit {
  height: 42px;
  margin-top: 16px;
  border: 0;
  border-radius: var(--radius-sm);
  background: var(--color-primary);
  color: var(--color-card);
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: background var(--transition);
}

.submit:hover:not(:disabled) {
  background: var(--color-primary-dark);
}

.submit:focus-visible {
  outline: none;
  box-shadow: 0 0 0 3px var(--color-primary-light);
}

.submit:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.divider {
  display: flex;
  align-items: center;
  gap: 12px;
  margin: 32px 0 24px;
  font-size: 12px;
  color: var(--color-muted);
}

.divider::before,
.divider::after {
  content: '';
  flex: 1;
  height: 1px;
  background: var(--color-border);
}

.socials {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}

.social {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  height: 40px;
  padding: 0 10px;
  background: var(--color-card);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  font-size: 12px;
  color: var(--color-text);
  cursor: pointer;
  white-space: nowrap;
  transition: border-color var(--transition), background var(--transition);
}

.social:hover {
  border-color: var(--color-primary);
  background: var(--color-primary-light);
}

.footer-text {
  margin-top: 56px;
  text-align: center;
  font-size: 13px;
  color: var(--color-muted);
}

.footer-text a {
  color: var(--color-primary);
  font-weight: 600;
}

.footer-text a:hover {
  color: var(--color-primary-dark);
}

@media (max-width: 860px) {
  .login {
    grid-template-columns: 1fr;
  }

  .hero {
    position: relative;
    height: 280px;
    padding: 24px 28px 32px;
  }

  .hero-copy h2 {
    font-size: 26px;
  }

  .panel {
    padding: 24px;
  }
}
</style>