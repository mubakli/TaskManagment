import { HttpTaskRepository } from '~/repositories/HttpTaskRepository'

export default defineNuxtPlugin(() => {
  const config = useRuntimeConfig()

  return {
    provide: {
      taskRepository: new HttpTaskRepository(config.public.apiBase)
    }
  }
})
