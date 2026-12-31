<script setup lang="ts">
const { name, initial } = useCurrentUser()
const { current } = useDashboardNav()
const { open } = useSidebar()

const route = useRoute()
const { data: access } = useAccess()
const reminders = useVisitReminders()
const visitsPath = computed(() => route.params.orgID && access.value
  ? workspacePath(access.value.tenantId, access.value.organizationId, 'site-visits')
  : null)

onMounted(() => watch(
  () => [route.path, access.value?.organizationId],
  () => { if (visitsPath.value) reminders.load(access.value!.organizationId) },
  { immediate: true },
))
</script>

<template>
  <header class="tb">
    <button type="button" class="tb-icon tb-menu" aria-label="Open menu" @click="open = !open">
      <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round">
        <path d="M3 6h18M3 12h18M3 18h18" />
      </svg>
    </button>

    <nav class="tb-crumb">
      <span>Dashboard</span>
      <i>/</i>
      <strong>{{ current?.label ?? 'Home' }}</strong>
    </nav>

    <label class="tb-search">
      <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round">
        <circle cx="11" cy="11" r="7" />
        <path d="M21 21l-4.3-4.3" />
      </svg>
      <input type="search" placeholder="Search..." />
      <kbd>Ctrl K</kbd>
    </label>

    <div class="tb-right">
      <button type="button" class="tb-icon" aria-label="Help">
        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
          <circle cx="12" cy="12" r="9" />
          <path d="M9.1 9a3 3 0 0 1 5.8 1c0 2-3 3-3 3M12 17h.01" />
        </svg>
      </button>
      <NuxtLink v-if="visitsPath" :to="visitsPath" class="tb-icon" :aria-label="`Visit reminders: ${reminders.count.value}`" :title="reminders.summary.value">
        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
          <path d="M18 8a6 6 0 0 0-12 0c0 7-3 9-3 9h18s-3-2-3-9M13.7 21a2 2 0 0 1-3.4 0" />
        </svg>
        <span v-if="reminders.count.value" class="tb-badge">{{ reminders.count.value > 9 ? '9+' : reminders.count.value }}</span>
      </NuxtLink>

      <span class="tb-sep" />

      <ClientOnly>
        <button type="button" class="tb-user">
          <span class="tb-avatar">{{ initial }}</span>
          <span class="tb-name">{{ name }}</span>
          <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2"><path d="M6 9l6 6 6-6" /></svg>
        </button>
      </ClientOnly>
    </div>
  </header>
</template>

<style scoped>
.tb {
  position: sticky;
  top: 0;
  z-index: 30;
  display: flex;
  flex: none;
  align-items: center;
  gap: 16px;
  height: var(--bar);
  padding: 0 32px;
  background: var(--color-card);
  border-bottom: 1px solid var(--color-border);
}

.tb-crumb { display: flex; align-items: center; gap: 8px; color: var(--color-muted); white-space: nowrap; }
.tb-crumb i { font-style: normal; color: var(--color-placeholder); opacity: 0.6; }
.tb-crumb strong { font-weight: 500; color: var(--color-heading); }

.tb-search {
  display: flex;
  flex: 0 1 340px;
  align-items: center;
  gap: 10px;
  min-width: 0;
  height: 40px;
  margin-left: auto;
  padding: 0 8px 0 12px;
  color: var(--color-muted);
  background: var(--color-bg);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  transition: border-color var(--transition), box-shadow var(--transition), background var(--transition);
}
.tb-search svg { flex: none; }
.tb-search:focus-within { background: var(--color-card); border-color: var(--color-primary); box-shadow: 0 0 0 3px var(--color-primary-light); }
.tb-search input { flex: 1; min-width: 0; font-size: 14px; color: var(--color-heading); background: transparent; border: 0; outline: none; }
.tb-search input::placeholder { color: var(--color-placeholder); }
kbd { flex: none; padding: 2px 7px; font-family: inherit; font-size: 11px; color: var(--color-muted); background: var(--color-card); border: 1px solid var(--color-border); border-radius: 6px; }

.tb-right { display: flex; align-items: center; gap: 4px; }
.tb-icon {
  position: relative;
  display: grid;
  flex: none;
  place-items: center;
  width: 40px;
  height: 40px;
  color: var(--color-muted);
  background: transparent;
  border: 0;
  border-radius: var(--radius-sm);
  cursor: pointer;
  transition: background 0.15s, color 0.15s;
}
.tb-icon:hover, .tb-user:hover { color: var(--color-heading); background: var(--color-bg); }
.tb-menu { display: none; border: 1px solid var(--color-border); }
.tb-badge { position: absolute; top: 3px; right: 2px; min-width: 18px; padding: 0 4px; font-size: 11px; font-weight: 600; line-height: 18px; text-align: center; color: var(--color-navy); background: var(--color-accent); border-radius: var(--radius-pill); box-shadow: 0 0 0 2px var(--color-card); }
.tb-sep { width: 1px; height: 24px; margin: 0 8px; background: var(--color-border); }

.tb-user { display: flex; align-items: center; gap: 10px; height: 44px; padding: 0 8px 0 4px; font-family: inherit; font-size: 14px; font-weight: 500; color: var(--color-heading); background: transparent; border: 0; border-radius: var(--radius-sm); cursor: pointer; transition: background 0.15s; }
.tb-user svg { color: var(--color-muted); }
.tb-avatar { display: grid; flex: none; place-items: center; width: 34px; height: 34px; font-size: 13px; font-weight: 600; color: #fff; background: var(--color-primary); border-radius: 50%; }
.tb-name { max-width: 150px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; text-transform: capitalize; }

@media (max-width: 1024px) {
  .tb { padding: 0 16px; }
  .tb-menu { display: grid; }
}

@media (max-width: 760px) {
  .tb-search, .tb-name, .tb-crumb span, .tb-crumb i { display: none; }
  .tb-right { margin-left: auto; }
}
</style>
