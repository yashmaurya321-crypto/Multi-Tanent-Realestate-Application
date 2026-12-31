<script setup lang="ts">
defineProps<{ title: string }>()
const emit = defineEmits<{ close: [] }>()
useEscapeKey(() => emit('close'))
</script>

<template>
  <Teleport to="body">
    <div class="ws-overlay" @mousedown.self="emit('close')">
      <section class="ws-drawer" role="dialog" aria-modal="true" :aria-label="title">
        <header>
          <h2>{{ title }}</h2>
          <button type="button" class="btn btn-outline btn-sm" @click="emit('close')">Close</button>
        </header>
        <slot />
      </section>
    </div>
  </Teleport>
</template>
