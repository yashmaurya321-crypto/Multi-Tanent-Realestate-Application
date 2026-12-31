<script setup lang="ts">
const { groups, isActive } = useDashboardNav()
const { open, collapsed } = useSidebar()
const { signingOut: loggingOut, signOut: handleLogout } = useSignOut('/')
</script>

<template>
  <aside class="sb" :class="{ open, collapsed }">
    <div class="sb-head">
      <NuxtLink to="/dashboard" class="sb-ws">
        <span class="sb-logo">
          <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M3 11l9-7 9 7M5 10v10h14V10M10 20v-5h4v5" />
          </svg>
        </span>
        <span class="sb-ws-text">
          <strong>Realnest</strong>
          <small>Agency workspace</small>
        </span>
      </NuxtLink>
    </div>

    <nav class="sb-nav">
      <div v-for="g in groups" :key="g.title" class="sb-group">
        <p class="sb-group-title">{{ g.title }}</p>
        <NuxtLink
          v-for="item in g.items"
          :key="item.to"
          :to="item.to"
          class="sb-link"
          :class="{ active: isActive(item.to) }"
          :title="collapsed ? item.label : undefined"
        >
          <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
            <path :d="item.icon" />
          </svg>
          <span class="sb-text">{{ item.label }}</span>
        </NuxtLink>
      </div>
    </nav>

    <div class="sb-foot">
      <button type="button" class="sb-link sb-collapse" :title="collapsed ? 'Expand' : undefined" @click="collapsed = !collapsed">
        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
          <path d="M3 4h18v16H3zM9 4v16" />
        </svg>
        <span class="sb-text">Collapse</span>
      </button>
      <button type="button" class="sb-link sb-logout" :disabled="loggingOut" :title="collapsed ? 'Logout' : undefined" @click="handleLogout">
        <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9" />
        </svg>
        <span class="sb-text">{{ loggingOut ? 'Logging out...' : 'Logout' }}</span>
      </button>
    </div>
  </aside>
</template>

<style scoped>
.sb {
  position: fixed;
  inset: 0 auto 0 0;
  z-index: 40;
  display: flex;
  flex-direction: column;
  width: var(--sb);
  background: var(--color-card);
  border-right: 1px solid var(--color-border);
  transition: width 0.2s ease, transform 0.25s ease;
}

.sb-head { display: flex; flex: none; align-items: center; height: var(--bar); padding: 0 16px; border-bottom: 1px solid var(--color-border); }
.sb-ws { display: flex; align-items: center; gap: 12px; width: 100%; min-width: 0; border-radius: var(--radius-sm); }
.sb-logo { display: grid; flex: none; place-items: center; width: 36px; height: 36px; color: #fff; background: var(--color-primary); border-radius: var(--radius-sm); }
.sb-ws-text { display: flex; flex-direction: column; min-width: 0; line-height: 1.3; white-space: nowrap; }
.sb-ws-text strong { font-size: 16px; font-weight: 600; letter-spacing: -0.01em; color: var(--color-heading); }
.sb-ws-text small { font-size: 12px; color: var(--color-muted); }

.sb-nav { flex: 1; padding: 20px 12px; overflow: hidden auto; scrollbar-width: thin; scrollbar-color: var(--color-border) transparent; }
.sb-group + .sb-group { margin-top: 20px; }
.sb-group-title { margin: 0 0 6px; padding: 0 12px; font-size: 12px; font-weight: 500; color: var(--color-muted); white-space: nowrap; }

.sb-link {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;
  height: 40px;
  margin-bottom: 2px;
  padding: 0 12px;
  font-family: inherit;
  font-size: 14px;
  font-weight: 500;
  color: var(--color-text);
  white-space: nowrap;
  background: transparent;
  border: 0;
  border-radius: var(--radius-sm);
  cursor: pointer;
  transition: background 0.15s, color 0.15s;
}
.sb-link svg { flex: none; color: var(--color-muted); transition: color 0.15s; }
.sb-text { overflow: hidden; text-overflow: ellipsis; }
.sb-link:hover { color: var(--color-heading); background: var(--color-bg); }
.sb-link.active { color: var(--color-primary-dark); background: var(--ws-tint); }
.sb-link.active svg { color: var(--color-primary); }

.sb-foot { flex: none; padding: 12px; border-top: 1px solid var(--color-border); }
.sb-logout:hover:not(:disabled), .sb-logout:hover:not(:disabled) svg { color: var(--color-danger); }
.sb-logout:hover:not(:disabled) { background: var(--color-danger-bg); }
.sb-logout:disabled { opacity: 0.6; cursor: not-allowed; }

@media (min-width: 1025px) {
  .collapsed .sb-ws-text, .collapsed .sb-text { display: none; }
  .collapsed .sb-ws, .collapsed .sb-link { justify-content: center; padding: 0; }
  .collapsed .sb-group-title { height: 1px; margin: 0 12px 12px; padding: 0; font-size: 0; background: var(--color-border); }
  .collapsed .sb-group:first-child .sb-group-title { display: none; }
}

@media (max-width: 1024px) {
  .sb { width: 264px; transform: translateX(-100%); visibility: hidden; transition: transform 0.25s ease, visibility 0.25s; }
  .sb.open { transform: none; visibility: visible; box-shadow: var(--shadow-lg); }
  .sb-collapse { display: none; }
}
</style>
