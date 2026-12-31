<script setup lang="ts">
const action = useAsyncAction()
const { busy: saving, message } = action
const { form, submit } = useCreateAgency(action)
const accept = useAcceptInvitation(action)

const statusRequest = useOnboardingStatus()
const invitationsRequest = useMyInvitations()
const { data: status, error } = await statusRequest

const home = workspaceHome(status.value?.membership)
if (home && !useRoute().query.new) await navigateTo(home)

const { data: invitations } = await invitationsRequest
</script>

<template>
  <main class="onboarding">
    <div v-if="error">
      <p class="error" role="alert">{{ apiError(error) }}</p>
    </div>

    <form v-else @submit.prevent="submit">
      <section v-if="invitations?.length">
        <h2>You’ve been invited</h2>
        <p v-for="invite in invitations" :key="invite.id">
          {{ invite.agencyName }}, {{ invite.organizationName }} ({{ invite.role }})
          <button type="button" :disabled="saving" @click="accept(invite.id)">Accept</button>
        </p>
      </section>

      <h1>Set up your agency</h1>

      <label>
        Agency name
        <input v-model="form.agencyName" required minlength="2" maxlength="120" autocomplete="organization">
      </label>

      <label>
        Branch name
        <input v-model="form.organizationName" required minlength="2" maxlength="120">
      </label>

      <label>
        City (optional)
        <input v-model="form.city" maxlength="100" autocomplete="address-level2">
      </label>

      <label>
        Phone (optional)
        <input v-model="form.phone" type="tel" maxlength="20" autocomplete="tel">
      </label>

      <p v-if="message" class="error" role="alert">{{ message }}</p>

      <button type="submit" :disabled="saving">
        {{ saving ? 'Creating…' : 'Create agency' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.onboarding {
  max-width: 24rem;
  margin: 3rem auto;
  padding: 0 1rem;
  font-family: system-ui, sans-serif;
}
form, label {
  display: flex;
  flex-direction: column;
}
form { gap: 1rem; }
label { gap: 0.25rem; }
input, button {
  padding: 0.6rem;
  font: inherit;
  border: 1px solid #ccc;
  border-radius: 6px;
}
button {
  background: #166534;
  color: #fff;
  border: none;
  cursor: pointer;
}
button:disabled { opacity: 0.6; cursor: wait; }
.error { color: #b91c1c; }
</style>