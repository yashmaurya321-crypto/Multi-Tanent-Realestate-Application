
export default defineNuxtConfig({
  imports: { dirs: ['composables/**'] },
  
  runtimeConfig: {
    public: { apiBase: 'http://localhost:5153' },
  },
  
  modules: ['@nuxtjs/supabase'],
  css: ['~~/assets/css/main.css', '~~/assets/css/workspace.css'],
  supabase: {
    redirect: false
  },

  compatibilityDate: '2025-07-15',

  devtools: {
    enabled: true
  }
})
