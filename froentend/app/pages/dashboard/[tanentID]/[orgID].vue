<script setup lang="ts">
definePageMeta({ layout: 'dashboard' })

const { data: access, error } = useAccess()
const { signOut } = useSignOut('/login')
</script>

<template>
  <div class="pg">
    <div v-if="error" class="alert alert-danger" role="alert">
      <p>{{ error }}</p>
      <p><NuxtLink to="/dashboard">Try my workspace</NuxtLink> or <button type="button" class="link" @click="signOut">sign out</button></p>
    </div>
    <NuxtPage v-else-if="access" />
  </div>
</template>

<style scoped>
.link { padding: 0; font: inherit; color: var(--color-primary); background: none; border: 0; cursor: pointer; }
</style>
