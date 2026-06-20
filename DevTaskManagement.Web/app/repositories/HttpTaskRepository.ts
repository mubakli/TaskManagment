import type { ApiResult } from '~/types/api'
import type { TaskInput, TaskRepository, TodoTask, UpdateTaskInput } from '~/types/task'

export class HttpTaskRepository implements TaskRepository {
  private readonly tasksEndpoint: string

  constructor(apiBase: string) {
    this.tasksEndpoint = `${apiBase.replace(/\/$/, '')}/tasks`
  }

  async getAll(): Promise<TodoTask[]> {
    const result = await $fetch<ApiResult<TodoTask[]>>(this.tasksEndpoint)
    return result.data
  }

  async create(input: TaskInput): Promise<TodoTask> {
    const result = await $fetch<ApiResult<TodoTask>>(this.tasksEndpoint, {
      method: 'POST',
      body: input
    })
    return result.data
  }

  async update(id: string, input: UpdateTaskInput): Promise<TodoTask> {
    const result = await $fetch<ApiResult<TodoTask>>(`${this.tasksEndpoint}/${id}`, {
      method: 'PUT',
      body: input
    })
    return result.data
  }

  async setCompletion(id: string, isCompleted: boolean): Promise<TodoTask> {
    const result = await $fetch<ApiResult<TodoTask>>(`${this.tasksEndpoint}/${id}/completion`, {
      method: 'PATCH',
      body: { isCompleted }
    })
    return result.data
  }

  async delete(id: string): Promise<void> {
    await $fetch(`${this.tasksEndpoint}/${id}`, { method: 'DELETE' })
  }
}
