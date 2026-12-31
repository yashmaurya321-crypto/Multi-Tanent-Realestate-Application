<script setup lang="ts">
const { data: status, error } = await useOnboardingStatus()
if (!error.value) {
  await navigateTo(workspaceHome(status.value?.membership) ?? '/onboarding', { replace: true })
}
</script>

<template>
  <p v-if="error" class="alert alert-danger" role="alert">{{ apiError(error) }}</p>
</template>
