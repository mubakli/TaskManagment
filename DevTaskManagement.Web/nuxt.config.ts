export default defineNuxtConfig({
  compatibilityDate: '2026-01-01',
  devtools: { enabled: true },
  css: ['~/assets/css/main.css'],
  runtimeConfig: {
    public: {
      apiBase: process.env.NUXT_PUBLIC_API_BASE || 'http://localhost:5142/api'
    }
  },
  app: {
    head: {
      htmlAttrs: { lang: 'tr' },
      title: 'DevTask — Görev Yönetimi',
      meta: [
        { name: 'description', content: 'Odaklan, planla ve görevlerini tamamla.' },
        { name: 'theme-color', content: '#f7f5ef' }
      ],
      link: [
        { rel: 'preconnect', href: 'https://fonts.googleapis.com' },
        { rel: 'preconnect', href: 'https://fonts.gstatic.com', crossorigin: '' },
        { rel: 'stylesheet', href: 'https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&family=Manrope:wght@600;700;800&display=swap' }
      ]
    }
  }
})
