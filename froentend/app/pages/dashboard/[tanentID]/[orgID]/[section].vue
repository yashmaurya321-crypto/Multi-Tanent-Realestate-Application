<script setup lang="ts">
import { PLACEHOLDER_SECTIONS } from '~/config/access'

definePageMeta({
  validate: route => PLACEHOLDER_SECTIONS.includes(String(route.params.section)),
})
const route = useRoute()
const title = computed(() => String(route.params.section).replace('-', ' '))
</script>

<template>
  <div class="ws-page">
    <h1>{{ title }}</h1>
    <div class="card ws-empty"><p class="text-muted">This section isn't available yet.</p></div>
  </div>
</template>

<style scoped>
h1 { text-transform: capitalize; }
</style>
