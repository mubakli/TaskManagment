import type { TaskInput, TaskRepository, TodoTask, UpdateTaskInput } from '~/types/task'

export function useTasks(repository?: TaskRepository) {
  const taskRepository = repository ?? useNuxtApp().$taskRepository
  const tasks = ref<TodoTask[]>([])
  const loading = ref(false)
  const mutating = ref(false)
  const errorMessage = ref('')

  async function loadTasks() {
    loading.value = true
    errorMessage.value = ''

    try {
      tasks.value = await taskRepository.getAll()
    } catch (error) {
      errorMessage.value = getErrorMessage(error)
    } finally {
      loading.value = false
    }
  }

  async function runMutation(action: () => Promise<unknown>) {
    mutating.value = true
    errorMessage.value = ''

    try {
      await action()
      await loadTasks()
      return true
    } catch (error) {
      errorMessage.value = getErrorMessage(error)
      return false
    } finally {
      mutating.value = false
    }
  }

  const createTask = (input: TaskInput) => runMutation(() =>
    taskRepository.create(input))

  const updateTask = (id: string, input: UpdateTaskInput) => runMutation(() =>
    taskRepository.update(id, input))

  const setTaskCompletion = (id: string, isCompleted: boolean) => runMutation(() =>
    taskRepository.setCompletion(id, isCompleted))

  const deleteTask = (id: string) => runMutation(() =>
    taskRepository.delete(id))

  return {
    tasks: readonly(tasks),
    loading: readonly(loading),
    mutating: readonly(mutating),
    errorMessage,
    loadTasks,
    createTask,
    updateTask,
    setTaskCompletion,
    deleteTask
  }
}
