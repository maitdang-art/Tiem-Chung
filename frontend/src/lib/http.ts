import { clearSession, getSession, saveSession } from './auth-session'
import { ApiError, type ApiRes } from '@/types/common'
import type { TokenResponse } from '@/types/phien'

type Params = Record<string, string | number | boolean | null | undefined>

interface RequestOptions {
  params?: Params
  signal?: AbortSignal
  /** Header bổ sung (vd. X-Phien-Khach của chat khách vãng lai). */
  headers?: Record<string, string>
}

const REFRESH_URL = '/api/auth/lam-moi-token'

function buildUrl(url: string, params?: Params) {
  if (!params) return url
  const qs = new URLSearchParams()
  Object.entries(params).forEach(([k, v]) => {
    if (v !== undefined && v !== null && v !== '') qs.append(k, String(v))
  })
  const s = qs.toString()
  return s ? `${url}?${s}` : url
}

// Nhiều request cùng gặp 401 chỉ làm mới token một lần
let refreshing: Promise<boolean> | null = null

async function refreshToken(): Promise<boolean> {
  const session = getSession()
  if (!session) return false
  try {
    const res = await fetch(REFRESH_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken: session.refreshToken }),
    })
    if (!res.ok) return false
    const body = (await res.json()) as ApiRes<TokenResponse>
    saveSession(body.data)
    return true
  } catch {
    return false
  }
}

/** Thời điểm hết hạn (ms) đọc từ claim `exp` của JWT; không đọc được thì coi như đã hết hạn. */
function hetHanLuc(accessToken: string): number {
  try {
    const payload = JSON.parse(atob(accessToken.split('.')[1].replace(/-/g, '+').replace(/_/g, '/'))) as {
      exp?: number
    }
    return (payload.exp ?? 0) * 1000
  } catch {
    return 0
  }
}

/**
 * Access token còn hạn ít nhất 30 giây, làm mới trước nếu sắp hết. Dùng cho kết nối SignalR: kết nối (và nối lại sau khi
 * mất mạng) gửi token qua query string, không đi qua `request` nên không được tự làm mới khi gặp 401.
 */
export async function accessTokenConHan(): Promise<string> {
  const session = getSession()
  if (!session) return ''
  if (hetHanLuc(session.accessToken) - Date.now() < 30_000) {
    refreshing ??= refreshToken().finally(() => (refreshing = null))
    if (!(await refreshing)) return ''
  }
  return getSession()?.accessToken ?? ''
}

async function toApiError(res: Response): Promise<ApiError> {
  try {
    const body = await res.json()
    return new ApiError(body.message ?? 'Có lỗi xảy ra', res.status, body.errors)
  } catch {
    return new ApiError(res.status >= 500 ? 'Lỗi máy chủ, vui lòng thử lại sau.' : 'Có lỗi xảy ra', res.status)
  }
}

async function request<T>(
  method: string,
  url: string,
  body?: unknown,
  options: RequestOptions = {},
  retried = false,
): Promise<T> {
  const session = getSession()
  const isForm = body instanceof FormData
  const headers: Record<string, string> = { ...options.headers }
  if (!isForm && body !== undefined) headers['Content-Type'] = 'application/json'
  if (session) headers.Authorization = `Bearer ${session.accessToken}`

  let res: Response
  try {
    res = await fetch(buildUrl(url, options.params), {
      method,
      headers,
      body: body === undefined ? undefined : isForm ? body : JSON.stringify(body),
      signal: options.signal,
    })
  } catch {
    throw new ApiError('Không kết nối được máy chủ. Kiểm tra mạng và thử lại.', 0)
  }

  if (res.status === 401 && session && !retried && url !== REFRESH_URL) {
    refreshing ??= refreshToken().finally(() => (refreshing = null))
    if (await refreshing) return request<T>(method, url, body, options, true)
    clearSession()
  }
  if (!res.ok) throw await toApiError(res)
  return (await res.json()) as T
}

/**
 * Gọi API backend. Mọi hàm trả về nguyên khung ApiRes<T>; lỗi ném ApiError (message tiếng Việt từ backend).
 * Tự gắn access token và tự làm mới token một lần khi gặp 401.
 */
export const http = {
  get: <T>(url: string, options?: RequestOptions) => request<ApiRes<T>>('GET', url, undefined, options),
  post: <T>(url: string, body?: unknown, options?: RequestOptions) =>
    request<ApiRes<T>>('POST', url, body ?? {}, options),
  put: <T>(url: string, body?: unknown, options?: RequestOptions) =>
    request<ApiRes<T>>('PUT', url, body ?? {}, options),
  patch: <T>(url: string, body?: unknown, options?: RequestOptions) =>
    request<ApiRes<T>>('PATCH', url, body ?? {}, options),
  del: <T>(url: string, options?: RequestOptions) => request<ApiRes<T>>('DELETE', url, undefined, options),
}
