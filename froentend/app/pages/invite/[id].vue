<script setup lang="ts">
definePageMeta({ layout: false })

const route = useRoute()
const id = String(route.params.id)
const query = { redirect: route.path }

const { state, invite, email, loadError, useAnotherAccount: signOut } = useInvitationPage(id)
const action = useAsyncAction()
const { busy, message } = action
const acceptInvitation = useAcceptInvitation(action)
const accept = () => acceptInvitation(id)
</script>

<template>
  <main class="card invite">
    <p v-if="state === 'loading'">Checking your invitation…</p>

    <template v-else-if="state === 'signed-out'">
      <h1>You’ve been invited to Realnest</h1>
      <p>Sign in or create an account using the email address that was invited.</p>
      <NuxtLink class="btn btn-primary" :to="{ path: '/register', query }">Create account</NuxtLink>
      <NuxtLink class="btn btn-outline" :to="{ path: '/login', query }">Sign in</NuxtLink>
    </template>

    <template v-else-if="state === 'ready' && invite">
      <h1>Join {{ invite.agencyName }}</h1>
      <p>You’re invited to the {{ invite.organizationName }} branch as {{ invite.role }}.</p>
      <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>
      <button type="button" class="btn btn-primary" :disabled="busy" @click="accept">
        {{ busy ? 'Joining…' : 'Accept invitation' }}
      </button>
      <NuxtLink to="/dashboard">Not now</NuxtLink>
    </template>

    <template v-else-if="state === 'unavailable'">
      <h1>Invitation not available</h1>
      <p>There is no open invitation here for {{ email }}. It may be for another email address, already used, revoked or expired.</p>
      <button type="button" class="btn btn-outline" @click="signOut">Use another account</button>
      <NuxtLink to="/dashboard">Go to my dashboard</NuxtLink>
    </template>

    <p v-else class="alert alert-danger" role="alert">{{ loadError }}</p>
  </main>
</template>

<style scoped>
.invite { display: flex; flex-direction: column; gap: 14px; max-width: 26rem; margin: 4rem auto; padding: 28px; text-align: center; }
h1 { font-size: 22px; }
</style>
