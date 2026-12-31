<script setup lang="ts">
const { open, collapsed } = useSidebar()
const route = useRoute()

watch(() => route.path, () => { open.value = false })

useHead({
  link: [
    { rel: 'preconnect', href: 'https://fonts.googleapis.com' },
    { rel: 'stylesheet', href: 'https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap' }
  ]
})
</script>

<template>
  <div class="shell" :class="{ collapsed }">
    <AppSidebar />
    <div v-if="open" class="overlay" @click="open = false" />

    <div class="main">
      <AppTopbar />
      <main class="content">
        <slot />
      </main>
    </div>
  </div>
</template>

<style scoped>
.shell {
  --sb: 248px;
  --bar: 64px;
  min-height: 100vh;
  font-family: var(--font-sans);
  font-size: 14px;
  color: var(--color-text);
  background: var(--color-bg);
}

.shell.collapsed { --sb: 72px; }

.main {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  margin-left: var(--sb);
  transition: margin-left 0.2s ease;
}

.content { flex: 1; min-width: 0; padding: 28px 32px 48px; }
.overlay { display: none; }

@media (max-width: 1024px) {
  .main { margin-left: 0; }
  .content { padding: 20px 16px 32px; }
  .overlay { display: block; position: fixed; inset: 0; z-index: 35; background: rgba(15, 23, 42, 0.45); }
}
</style>
