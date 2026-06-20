export interface ApiResult<T> {
  data: T
  success: boolean
  message: string
}

export interface ApiErrorBody {
  message?: string
  title?: string
  errors?: Record<string, string[]>
}
