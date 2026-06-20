<script setup lang="ts">
import type { TaskInput } from '~/types/task'

defineProps<{ submitting: boolean }>()

const emit = defineEmits<{
  submit: [input: TaskInput]
}>()

const title = ref('')
const description = ref('')
const expanded = ref(false)

function submit() {
  const cleanTitle = title.value.trim()
  if (!cleanTitle) return

  emit('submit', {
    title: cleanTitle,
    description: description.value.trim() || undefined
  })

  title.value = ''
  description.value = ''
  expanded.value = false
}
</script>

<template>
  <form class="task-form" @submit.prevent="submit">
    <div class="task-form__main">
      <div class="task-form__icon" aria-hidden="true">
        <svg viewBox="0 0 24 24" fill="none">
          <path d="M12 5v14M5 12h14" stroke="currentColor" stroke-width="2" stroke-linecap="round" />
        </svg>
      </div>
      <input
        v-model="title"
        class="task-form__title"
        maxlength="120"
        placeholder="Yeni bir görev ekle..."
        aria-label="Görev başlığı"
        @focus="expanded = true"
      >
      <button class="button button--primary" type="submit" :disabled="!title.trim() || submitting">
        <span>{{ submitting ? 'Ekleniyor' : 'Görev ekle' }}</span>
        <svg viewBox="0 0 20 20" fill="none" aria-hidden="true">
          <path d="m7 4 6 6-6 6" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" />
        </svg>
      </button>
    </div>

    <Transition name="expand">
      <div v-if="expanded" class="task-form__details">
        <textarea
          v-model="description"
          maxlength="1000"
          rows="3"
          placeholder="Açıklama ekle (isteğe bağlı)"
          aria-label="Görev açıklaması"
        />
        <span>{{ description.length }}/1000</span>
      </div>
    </Transition>
  </form>
</template>
