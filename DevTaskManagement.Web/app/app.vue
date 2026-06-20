<script setup lang="ts">
import type { TaskFilter, TaskInput, UpdateTaskInput } from '~/types/task'

const {
  tasks,
  loading,
  mutating,
  errorMessage,
  loadTasks,
  createTask,
  updateTask,
  setTaskCompletion,
  deleteTask
} = useTasks()

const activeFilter = ref<TaskFilter>('all')

const filters: { value: TaskFilter; label: string }[] = [
  { value: 'all', label: 'Tümü' },
  { value: 'active', label: 'Devam eden' },
  { value: 'completed', label: 'Tamamlanan' }
]

const completedCount = computed(() => tasks.value.filter(task => task.isCompleted).length)
const activeCount = computed(() => tasks.value.length - completedCount.value)
const progress = computed(() => tasks.value.length
  ? Math.round((completedCount.value / tasks.value.length) * 100)
  : 0)

const filteredTasks = computed(() => {
  if (activeFilter.value === 'active') return tasks.value.filter(task => !task.isCompleted)
  if (activeFilter.value === 'completed') return tasks.value.filter(task => task.isCompleted)
  return tasks.value
})

const emptyMessage = computed(() => {
  if (activeFilter.value === 'active') return 'Bekleyen görevin yok. Temiz masa, güzel his.'
  if (activeFilter.value === 'completed') return 'Henüz tamamlanan görev yok.'
  return 'İlk görevini ekleyerek güne küçük bir başlangıç yap.'
})

function taskCount(id: TaskFilter) {
  if (id === 'active') return activeCount.value
  if (id === 'completed') return completedCount.value
  return tasks.value.length
}

function handleCreate(input: TaskInput) {
  void createTask(input)
}

function handleUpdate(id: string, input: UpdateTaskInput) {
  void updateTask(id, input)
}

onMounted(loadTasks)
</script>

<template>
  <div class="page-shell">
    <header class="site-header">
      <a class="brand" href="#" aria-label="DevTask ana sayfa">
        <span class="brand__mark">
          <svg viewBox="0 0 28 28" fill="none" aria-hidden="true">
            <path d="m7 14 4.2 4.2L21 8.5" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round" />
          </svg>
        </span>
        <span>DevTask</span>
      </a>
      <div class="header-note"><span /> Odak modunda</div>
    </header>

    <main>
      <section class="hero">
        <div class="eyebrow">Bugünün çalışma alanı</div>
        <h1>İşlerini sadeleştir.<br><em>İlerlemeye odaklan.</em></h1>
        <p>Yapman gerekenleri tek yerde topla, küçük adımlarla büyük işleri tamamla.</p>
      </section>

      <section class="dashboard" aria-label="Görev özeti">
        <div class="stat">
          <span class="stat__label">Toplam görev</span>
          <strong>{{ tasks.length }}</strong>
          <span class="stat__detail">listende</span>
        </div>
        <div class="stat">
          <span class="stat__label">Devam eden</span>
          <strong>{{ activeCount }}</strong>
          <span class="stat__detail">seni bekliyor</span>
        </div>
        <div class="stat stat--progress">
          <div>
            <span class="stat__label">Bugünkü ilerleme</span>
            <strong>{{ progress }}<small>%</small></strong>
          </div>
          <div class="progress-ring" :style="{ '--progress': `${progress * 3.6}deg` }">
            <span>{{ completedCount }}/{{ tasks.length }}</span>
          </div>
        </div>
      </section>

      <TaskForm :submitting="mutating" @submit="handleCreate" />

      <div v-if="errorMessage" class="alert" role="alert">
        <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
          <path d="M12 8v5m0 3h.01M10.3 4.9 3.5 17a2 2 0 0 0 1.7 3h13.6a2 2 0 0 0 1.7-3L13.7 4.9a2 2 0 0 0-3.4 0Z" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" />
        </svg>
        <span>{{ errorMessage }}</span>
        <button aria-label="Uyarıyı kapat" @click="errorMessage = ''">×</button>
      </div>

      <section class="tasks-section">
        <div class="tasks-toolbar">
          <div class="filter-tabs" role="tablist" aria-label="Görev filtreleri">
            <button
              v-for="filter in filters"
              :key="filter.value"
              role="tab"
              :aria-selected="activeFilter === filter.value"
              :class="{ active: activeFilter === filter.value }"
              @click="activeFilter = filter.value"
            >
              {{ filter.label }} <span>{{ taskCount(filter.value) }}</span>
            </button>
          </div>
          <button class="refresh-button" :disabled="loading" @click="loadTasks">
            <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
              <path d="M20 11a8 8 0 1 0-2.3 5.7M20 5v6h-6" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
            Yenile
          </button>
        </div>

        <div v-if="loading" class="loading-list" aria-label="Görevler yükleniyor">
          <div v-for="index in 3" :key="index" class="skeleton" />
        </div>

        <TransitionGroup v-else-if="filteredTasks.length" name="list" tag="div" class="task-list">
          <TaskCard
            v-for="task in filteredTasks"
            :key="task.id"
            :task="task"
            :disabled="mutating"
            @toggle="setTaskCompletion"
            @update="handleUpdate"
            @remove="deleteTask"
          />
        </TransitionGroup>

        <div v-else class="empty-state">
          <div class="empty-state__illustration">
            <svg viewBox="0 0 64 64" fill="none" aria-hidden="true">
              <rect x="12" y="9" width="40" height="48" rx="8" stroke="currentColor" stroke-width="2" />
              <path d="M23 24h18M23 32h14M23 40h10" stroke="currentColor" stroke-width="2" stroke-linecap="round" />
              <path d="m41 46 3 3 7-8" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
          </div>
          <h2>Burada şimdilik sessizlik var.</h2>
          <p>{{ emptyMessage }}</p>
        </div>
      </section>
    </main>

    <footer>DevTask <span>•</span> Düşünmek için daha az, üretmek için daha çok alan.</footer>
  </div>
</template>
