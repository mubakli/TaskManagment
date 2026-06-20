<script setup lang="ts">
import type { TodoTask, UpdateTaskInput } from '~/types/task'

const props = defineProps<{
  task: TodoTask
  disabled: boolean
}>()

const emit = defineEmits<{
  toggle: [id: string, completed: boolean]
  update: [id: string, input: UpdateTaskInput]
  remove: [id: string]
}>()

const editing = ref(false)
const editTitle = ref('')
const editDescription = ref('')

const formattedDate = computed(() => new Intl.DateTimeFormat('tr-TR', {
  day: 'numeric',
  month: 'short',
  hour: '2-digit',
  minute: '2-digit'
}).format(new Date(props.task.createdAt)))

function startEditing() {
  editTitle.value = props.task.title
  editDescription.value = props.task.description || ''
  editing.value = true
}

function save() {
  const title = editTitle.value.trim()
  if (!title) return

  emit('update', props.task.id, {
    title,
    description: editDescription.value.trim() || undefined,
    isCompleted: props.task.isCompleted
  })
  editing.value = false
}

function remove() {
  if (window.confirm(`“${props.task.title}” görevini silmek istediğine emin misin?`)) {
    emit('remove', props.task.id)
  }
}
</script>

<template>
  <article class="task-card" :class="{ 'task-card--completed': task.isCompleted }">
    <button
      class="check-button"
      :class="{ 'check-button--checked': task.isCompleted }"
      :aria-label="task.isCompleted ? 'Görevi yeniden aç' : 'Görevi tamamla'"
      :disabled="disabled"
      @click="emit('toggle', task.id, !task.isCompleted)"
    >
      <svg v-if="task.isCompleted" viewBox="0 0 20 20" fill="none" aria-hidden="true">
        <path d="m5 10 3 3 7-7" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
      </svg>
    </button>

    <form v-if="editing" class="task-card__edit" @submit.prevent="save">
      <input v-model="editTitle" maxlength="120" aria-label="Görev başlığını düzenle">
      <textarea v-model="editDescription" maxlength="1000" rows="2" aria-label="Görev açıklamasını düzenle" />
      <div class="task-card__edit-actions">
        <button type="button" class="text-button" @click="editing = false">Vazgeç</button>
        <button type="submit" class="button button--small" :disabled="!editTitle.trim() || disabled">Kaydet</button>
      </div>
    </form>

    <div v-else class="task-card__content">
      <h3>{{ task.title }}</h3>
      <p v-if="task.description">{{ task.description }}</p>
      <div class="task-card__meta">
        <span>{{ formattedDate }}</span>
        <span v-if="task.isCompleted" class="status status--completed">Tamamlandı</span>
        <span v-else class="status">Devam ediyor</span>
      </div>
    </div>

    <div v-if="!editing" class="task-card__actions">
      <button class="icon-button" aria-label="Görevi düzenle" :disabled="disabled" @click="startEditing">
        <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
          <path d="m14.7 6.3 3 3M5 19l3.7-.7L19 8a2.1 2.1 0 0 0-3-3L5.7 15.3 5 19Z" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" />
        </svg>
      </button>
      <button class="icon-button icon-button--danger" aria-label="Görevi sil" :disabled="disabled" @click="remove">
        <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
          <path d="M4 7h16M9 7V4h6v3m3 0-1 13H7L6 7m4 4v5m4-5v5" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" />
        </svg>
      </button>
    </div>
  </article>
</template>
