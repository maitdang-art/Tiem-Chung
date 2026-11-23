import type { NguoiDung, TokenResponse } from '@/features/nguoi-dung/types/auth'

// Lưu phiên đăng nhập ở localStorage để giữ đăng nhập khi tải lại trang.
const KEY = 'tiemchung.session'

export interface Session {
  accessToken: string
  refreshToken: string
  nguoiDung: NguoiDung
}

type Listener = (session: Session | null) => void
const listeners = new Set<Listener>()

export function getSession(): Session | null {
  try {
    const raw = localStorage.getItem(KEY)
    return raw ? (JSON.parse(raw) as Session) : null
  } catch {
    return null
  }
}

export function saveSession(token: TokenResponse) {
  const session: Session = {
    accessToken: token.accessToken,
    refreshToken: token.refreshToken,
    nguoiDung: token.nguoiDung,
  }
  localStorage.setItem(KEY, JSON.stringify(session))
  listeners.forEach((l) => l(session))
}

export function updateNguoiDung(nguoiDung: NguoiDung) {
  const s = getSession()
  if (!s) return
  const session = { ...s, nguoiDung }
  localStorage.setItem(KEY, JSON.stringify(session))
  listeners.forEach((l) => l(session))
}

export function clearSession() {
  localStorage.removeItem(KEY)
  listeners.forEach((l) => l(null))
}

/** Đăng ký nhận thay đổi phiên (đăng nhập, làm mới token, đăng xuất). */
export function onSessionChange(listener: Listener) {
  listeners.add(listener)
  return () => {
    listeners.delete(listener)
  }
}
