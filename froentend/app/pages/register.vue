<script setup lang="ts">
definePageMeta({ layout: false })

const route = useRoute()
const next = safeRedirect(route.query.redirect)
useRedirectWhenSignedIn(next)
const { form, loading, errorMessage, successMessage, submit: handleRegister } = useRegister(next)

const showPassword = ref(false)
</script>

<template>
  <main class="auth">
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
        <h2>Start your home journey</h2>
        <p>Create an account and book property visits in just a few clicks</p>
        <div class="dots">
          <span class="dot" />
          <span class="dot active" />
          <span class="dot" />
        </div>
      </div>
    </section>

    <section class="panel">
      <div class="panel-top">
        <NuxtLink :to="{ path: '/login', query: route.query }" class="top-btn">Login</NuxtLink>
      </div>

      <div class="form-wrap">
        <h1>Create your Realnest account</h1>
        <p class="subtitle">It only takes a minute</p>

        <form @submit.prevent="handleRegister" class="form">
          <div class="field">
            <label for="fullName">Full Name</label>
            <input
              id="fullName"
              v-model="form.fullName"
              type="text"
              class="input"
              required
              autocomplete="name"
              placeholder="John Doe"
            />
          </div>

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
                minlength="6"
                autocomplete="new-password"
                placeholder="At least 6 characters"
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

          <p v-if="errorMessage" class="msg msg-error">
            {{ errorMessage }}
          </p>

          <p v-if="successMessage" class="msg msg-success">
            {{ successMessage }}
          </p>

          <button type="submit" class="submit" :disabled="loading">
            {{ loading ? 'Registering...' : 'Register' }}
          </button>
        </form>

        <p class="footer-text">
          Already have an account?
          <NuxtLink :to="{ path: '/login', query: route.query }">Login</NuxtLink>
        </p>

        <NuxtLink to="/" class="back">← Back to home</NuxtLink>
      </div>
    </section>
  </main>
</template>

<style scoped>
.auth {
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
  max-width: 300px;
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
  margin-bottom: 36px;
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

.msg {
  padding: 10px 12px;
  font-size: 13px;
  line-height: 1.5;
  background: var(--color-card);
  border: 1px solid currentColor;
  border-radius: var(--radius-sm);
}

.msg-error {
  color: var(--color-danger);
}

.msg-success {
  color: var(--color-success);
}

.submit {
  height: 42px;
  margin-top: 8px;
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

.footer-text {
  margin-top: 40px;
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

.back {
  display: block;
  margin-top: 10px;
  text-align: center;
  font-size: 13px;
  color: var(--color-muted);
}

.back:hover {
  color: var(--color-primary);
}

@media (max-width: 860px) {
  .auth {
    grid-template-columns: 1fr;
  }

  .hero {
    position: relative;
    height: 260px;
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