import type { FormInstance } from 'antd'
import { ApiError } from '@/types/common'

export function getApiErrorMessage(error: unknown): string {
  if (error instanceof ApiError) return error.message
  if (error instanceof Error) return error.message
  return 'Có lỗi xảy ra'
}

/** Gắn lỗi theo từng trường (ApiErrorResponse.errors) vào Form của antd. */
export function applyFormErrors(form: FormInstance, error: unknown) {
  if (!(error instanceof ApiError) || !error.errors) return
  form.setFields(Object.entries(error.errors).map(([name, errors]) => ({ name, errors })))
}
