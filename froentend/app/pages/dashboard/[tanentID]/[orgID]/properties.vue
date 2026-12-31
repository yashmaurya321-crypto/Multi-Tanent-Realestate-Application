<script setup lang="ts">
import type { Property } from '~/types/api'

const { data: access, can } = useAccess()
const orgId = access.value!.organizationId
const canWrite = can('properties.write')
const canDelete = can('properties.delete')

const list = usePropertySearch(orgId)
const action = useAsyncAction(list.refresh)
const editor = usePropertyEditor(orgId, action)
const photos = usePropertyPhotos(orgId, editor.editing, action)
const imageUrl = usePropertyImageUrl()

const { filters, data, error, activeStatus, activeCount, page, pages, go } = list
const { busy, message } = action
const { form, editing, open, saved, edit, close, save } = editor
const removeImage = photos.remove

const tabs = [['', 'All'], ['available', 'Available'], ['on_hold', 'On hold'], ['sold', 'Sold'], ['rented', 'Rented']] as const
const tones: Record<string, string> = { available: 'badge-success', on_hold: 'badge-warning', sold: 'badge-danger', rented: 'badge-info' }
const tone = (s: string) => tones[s] ?? 'badge-primary'
const showFilters = ref(false)

function search() {
  list.search()
  showFilters.value = false
}
function setStatus(status: string) {
  list.setStatus(status)
  showFilters.value = false
}
function reset() {
  list.reset()
  showFilters.value = false
}

function remove(p: Property) {
  if (confirm(`Delete "${p.title}"?`)) editor.remove(p)
}

function upload(event: Event) {
  const input = event.target as HTMLInputElement
  photos.upload([...(input.files ?? [])]).finally(() => { input.value = '' })
}

useEscapeKey(close)
await list.ready
</script>

<template>
  <div class="ws-page">
    <header class="ws-top">
      <div>
        <h1>Properties</h1>
        <p class="text-muted">{{ data?.total ?? 0 }} listings</p>
      </div>
      <button v-if="canWrite" type="button" class="btn btn-primary" @click="edit(null)">Add property</button>
    </header>

    <nav class="ws-seg" aria-label="Filter by status">
      <button v-for="[value, text] in tabs" :key="value" type="button" :class="{ active: activeStatus === value }" :aria-pressed="activeStatus === value" @click="setStatus(value)">{{ text }}</button>
    </nav>

    <form class="ws-toolbar" @submit.prevent="search">
      <input v-model="filters.q" class="input ws-search" placeholder="Search by title, address or description" aria-label="Search">
      <select v-model="filters.sort" class="input" aria-label="Sort by" @change="search">
        <option value="">Newest first</option><option value="price_asc">Price: low to high</option><option value="price_desc">Price: high to low</option>
      </select>
      <button type="button" class="btn btn-outline" :aria-expanded="showFilters" @click="showFilters = !showFilters">Filters<span v-if="activeCount" class="badge badge-primary">{{ activeCount }}</span></button>
      <button class="btn btn-outline">Search</button>
    </form>

    <form v-if="showFilters" class="filters card" @submit.prevent="search">
      <label>City<input v-model="filters.city" class="input"></label>
      <label>Category<select v-model="filters.category" class="input"><option value="">Any</option><option value="residential">Residential</option><option value="commercial">Commercial</option></select></label>
      <label>Listed for<select v-model="filters.listingType" class="input"><option value="">Sale or rent</option><option value="sale">Sale</option><option value="rent">Rent</option></select></label>
      <label>Bedrooms<input v-model="filters.bedrooms" class="input" type="number" min="0" max="100"></label>
      <label>Min price (₹)<input v-model="filters.minPrice" class="input" type="number" min="0"></label>
      <label>Max price (₹)<input v-model="filters.maxPrice" class="input" type="number" min="0"></label>
      <label>Amenity<input v-model="filters.amenity" class="input"></label>
      <div class="filter-actions">
        <button class="btn btn-primary">Apply</button>
        <button type="button" class="btn btn-outline" @click="reset">Clear</button>
      </div>
    </form>

    <p v-if="!open && (message || error)" class="alert alert-danger" role="alert">{{ message || apiError(error) }}</p>

    <div>
      <div class="results">
        <div v-if="!data?.items.length && !error" class="ws-empty card">
          <h2>No properties match</h2>
          <p class="text-muted">Clear the filters or add a property.</p>
          <button type="button" class="btn btn-outline" @click="reset">Clear filters</button>
        </div>

        <div class="grid">
          <article v-for="p in data?.items" :key="p.id" class="card item">
            <div class="photo">
              <img v-if="p.images[0]" :src="imageUrl(p.images[0])" :alt="p.title" loading="lazy">
              <span v-else class="none">
                <svg viewBox="0 0 24 24" width="32" height="32" fill="none" stroke="currentColor" stroke-width="1.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 21h18M5 21V7l7-4 7 4v14M9 9h1M14 9h1M9 13h1M14 13h1M9 17h1M14 17h1" /></svg>
                No photo yet
              </span>
              <span class="badge status" :class="tone(p.status)">{{ humanize(p.status) }}</span>
            </div>
            <div class="body">
              <h2>{{ p.title }}</h2>
              <p class="text-muted">{{ p.city }}</p>
              <p class="price">{{ formatMoney(p.price) }}<small v-if="p.listingType === 'rent'"> / month</small></p>
              <dl class="facts">
                <div><dt>Bedrooms</dt><dd>{{ p.bedrooms ?? '–' }}</dd></div>
                <div><dt>Area (sq ft)</dt><dd>{{ p.areaSqft ?? '–' }}</dd></div>
                <div><dt>Listed for</dt><dd class="cap">{{ p.listingType }}</dd></div>
              </dl>
              <div v-if="canWrite || canDelete" class="actions">
                <button v-if="canWrite" type="button" class="btn btn-soft btn-sm" @click="edit(p)">Edit</button>
                <button v-if="canDelete" type="button" class="ws-link-danger" :disabled="busy" @click="remove(p)">Delete</button>
              </div>
            </div>
          </article>
        </div>

        <nav v-if="pages > 1" class="ws-pager" aria-label="Pages">
          <button type="button" class="btn btn-outline" :disabled="page <= 1" @click="go(page - 1)">Previous</button>
          <span>Page {{ page }} of {{ pages }}</span>
          <button type="button" class="btn btn-outline" :disabled="page >= pages" @click="go(page + 1)">Next</button>
        </nav>
      </div>
    </div>

    <Teleport to="body">
    <div v-if="open" class="ws-overlay" @mousedown.self="close">
      <section class="ws-drawer" role="dialog" aria-modal="true" aria-labelledby="drawer-title">
        <header>
          <h2 id="drawer-title">{{ editing ? 'Edit property' : 'New property' }}</h2>
          <button type="button" class="btn btn-outline btn-sm" @click="close">Close</button>
        </header>
        <p v-if="message" class="alert alert-danger" role="alert">{{ message }}</p>

        <p v-if="saved" class="alert alert-success" role="status">Property saved.</p>

        <form class="ws-form" @submit.prevent="save">
          <label class="ws-wide">Title<input v-model.trim="form.title" class="input" required maxlength="200"></label>
          <label>Category<select v-model="form.category" class="input"><option>residential</option><option>commercial</option></select></label>
          <label>For<select v-model="form.listingType" class="input"><option>sale</option><option>rent</option></select></label>
          <label>Status<select v-model="form.status" class="input"><option value="available">available</option><option value="on_hold">on hold</option><option value="sold">sold</option><option value="rented">rented</option></select></label>
          <label>Price (₹)<input v-model="form.price" class="input" type="number" min="1" step="any" required></label>
          <label>City<input v-model.trim="form.city" class="input" required maxlength="100"></label>
          <label>Area (sq ft)<input v-model="form.areaSqft" class="input" type="number" min="1" step="any"></label>
          <label>Bedrooms<input v-model="form.bedrooms" class="input" type="number" min="0" max="100"></label>
          <label class="ws-wide">Address<input v-model.trim="form.address" class="input"></label>
          <label class="ws-wide">Amenities (separate with commas)<input v-model="form.amenities" class="input" placeholder="parking, lift, gym"></label>
          <label class="ws-wide">Description<textarea v-model.trim="form.description" class="input" rows="4" /></label>
          <button class="btn btn-primary ws-wide" :disabled="busy">{{ busy ? 'Saving…' : 'Save property' }}</button>
        </form>

        <div v-if="editing" class="ws-form">
          <h2 class="ws-wide">Photos ({{ editing.images.length }}/10)</h2>
          <figure v-for="path in editing.images" :key="path">
            <img :src="imageUrl(path)" :alt="editing.title">
            <button type="button" class="btn btn-outline btn-sm danger" :disabled="busy" @click="removeImage(path)">Remove photo</button>
          </figure>
          <label class="ws-wide drop">Add photos (JPG, PNG or WebP, up to 5 MB each)
            <input type="file" accept="image/jpeg,image/png,image/webp" multiple :disabled="busy" @change="upload">
          </label>
        </div>
        <p v-else class="text-muted">Save the property first, then you can add photos.</p>
      </section>
    </div>
    </Teleport>
  </div>
</template>

<style scoped>
.filters { display: grid; grid-template-columns: repeat(auto-fill, minmax(190px, 1fr)); gap: 16px; padding: 20px; }
.filters label { display: flex; flex-direction: column; gap: 6px; min-width: 0; font-size: 13px; font-weight: 500; color: var(--color-heading); }
.filters .input { font-weight: 400; }
.filter-actions { display: flex; align-items: flex-end; gap: 8px; }

.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(min(290px, 100%), 1fr)); gap: 20px; }
.item { display: flex; flex-direction: column; overflow: hidden; transition: border-color var(--transition); }
.item:hover { border-color: var(--color-placeholder); }
.photo { position: relative; display: grid; place-items: center; aspect-ratio: 16 / 10; background: var(--ws-sunken); }
.photo img { position: absolute; inset: 0; width: 100%; height: 100%; object-fit: cover; }
.none { display: flex; flex-direction: column; align-items: center; gap: 8px; font-size: 13px; color: var(--color-muted); }
.status { position: absolute; top: 12px; left: 12px; text-transform: capitalize; box-shadow: var(--shadow-sm); }
.body { display: flex; flex: 1; flex-direction: column; padding: 18px; }
.body h2 { overflow: hidden; line-height: 1.35; white-space: nowrap; text-overflow: ellipsis; }
.body > .price { margin-top: 12px; font-size: 22px; font-weight: 600; letter-spacing: -0.01em; color: var(--color-heading); font-variant-numeric: tabular-nums; }
.price small { font-size: 14px; font-weight: 400; letter-spacing: 0; color: var(--color-muted); }
.facts { display: grid; grid-template-columns: repeat(3, auto); justify-content: space-between; gap: 12px; margin: 14px 0 0; padding-top: 14px; border-top: 1px solid var(--color-border); }
.facts dt { font-size: 13px; color: var(--color-muted); }
.facts dd { margin: 2px 0 0; font-weight: 500; color: var(--color-heading); }
.cap { text-transform: capitalize; }
.actions { display: flex; justify-content: space-between; align-items: center; margin-top: auto; padding-top: 18px; }
.actions .ws-link-danger { margin-left: auto; }
.results .ws-pager { margin-top: 28px; }

figure { display: flex; flex-direction: column; gap: 8px; margin: 0; }
figure img { width: 100%; aspect-ratio: 4 / 3; object-fit: cover; border-radius: var(--radius-sm); }
.danger:hover:not(:disabled) { color: var(--color-danger); border-color: var(--color-danger); }
.drop { padding: 20px; background: var(--color-bg); border: 1px dashed var(--color-placeholder); border-radius: var(--radius-md); }
</style>
