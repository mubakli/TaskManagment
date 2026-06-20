import type { ApiErrorBody } from '~/types/api'

interface FetchErrorLike {
  data?: ApiErrorBody
}

function isFetchErrorLike(error: unknown): error is FetchErrorLike {
  return typeof error === 'object' && error !== null && 'data' in error
}

export function getErrorMessage(error: unknown): string {
  if (!isFetchErrorLike(error)) {
    return 'API bağlantısı kurulamadı. Backend uygulamasının çalıştığından emin olun.'
  }

  const validationMessage = error.data?.errors
    ? Object.values(error.data.errors).flat().at(0)
    : undefined

  return validationMessage
    || error.data?.message
    || error.data?.title
    || 'İşlem tamamlanamadı.'
}
