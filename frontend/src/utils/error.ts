import type { FormInstance } from 'antd'
import { ApiError } from '@/types/common'

export function getApiErrorMessage(error: unknown): string {
  if (error instanceof ApiError) return error.message
  if (error instanceof Error) return error.message
  return 'Có lỗi xảy ra'
}

/** Khóa backend dùng cho cảnh báo cần xác nhận (CanhBaoException, HTTP 409). */
export const KHOA_CANH_BAO = 'canhBao'

/** Danh sách cảnh báo cần người dùng xác nhận, hoặc null nếu đây là lỗi thường. */
export function layCanhBao(error: unknown): string[] | null {
  if (!(error instanceof ApiError)) return null
  const ds = error.errors?.[KHOA_CANH_BAO]
  return ds && ds.length > 0 ? ds : null
}

/** Gắn lỗi theo từng trường (ApiErrorResponse.errors) vào Form của antd. */
export function applyFormErrors(form: FormInstance, error: unknown) {
  if (!(error instanceof ApiError) || !error.errors) return
  form.setFields(
    Object.entries(error.errors)
      .filter(([name]) => name !== KHOA_CANH_BAO)
      .map(([name, errors]) => ({ name, errors })),
  )
}
