export interface TodoTask {
  id: string
  title: string
  description: string | null
  isCompleted: boolean
  createdAt: string
  updatedAt: string | null
}

export interface TaskInput {
  title: string
  description?: string
}

export interface UpdateTaskInput extends TaskInput {
  isCompleted: boolean
}

export interface TaskRepository {
  getAll(): Promise<TodoTask[]>
  create(input: TaskInput): Promise<TodoTask>
  update(id: string, input: UpdateTaskInput): Promise<TodoTask>
  setCompletion(id: string, isCompleted: boolean): Promise<TodoTask>
  delete(id: string): Promise<void>
}

export type TaskFilter = 'all' | 'active' | 'completed'
