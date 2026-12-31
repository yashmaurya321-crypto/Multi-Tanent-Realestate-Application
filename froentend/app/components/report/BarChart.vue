<script setup lang="ts">
const props = defineProps<{
  title: string
  rows: { label: string, value: number }[]
  format?: (n: number) => string
}>()
const max = computed(() => Math.max(1, ...props.rows.map(r => r.value)))
const show = (n: number) => props.format?.(n) ?? String(n)
</script>

<template>
  <section class="card chart">
    <h2>{{ title }}</h2>
    <ul>
      <li v-for="r in rows" :key="r.label">
        <span class="value">{{ show(r.value) }}</span>
        <span class="track" aria-hidden="true"><span :style="{ height: `${(r.value / max) * 100}%` }" /></span>
        <span class="label">{{ r.label }}</span>
      </li>
    </ul>
  </section>
</template>

<style scoped>
.chart { min-width: 0; padding: 20px; }
h2 { margin-bottom: 24px; }
ul { display: flex; gap: 12px; margin: 0; padding: 0; overflow-x: auto; list-style: none; }
li { display: flex; flex: 1 0 auto; flex-direction: column; align-items: center; min-width: 52px; }
.track { display: flex; align-items: flex-end; justify-content: center; width: calc(100% + 12px); height: 168px; margin-top: 8px; border-bottom: 1px solid var(--color-border); }
.track span { width: 32px; background: var(--color-primary); border-radius: 4px 4px 0 0; transition: background var(--transition); }
li:hover .track span { background: var(--color-primary-dark); }
.value { font-size: 13px; font-weight: 500; white-space: nowrap; font-variant-numeric: tabular-nums; color: var(--color-heading); }
.label { margin-top: 10px; font-size: 13px; text-transform: capitalize; color: var(--color-muted); }
</style>
