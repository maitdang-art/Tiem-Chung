import { createContext } from 'react'
import type { NguoiDung, TokenResponse } from '@/features/nguoi-dung/types/auth'

export interface AuthContextValue {
  user: NguoiDung | null
  isAuthenticated: boolean
  /** Lưu phiên sau khi đăng nhập / xác thực OTP thành công. */
  login: (token: TokenResponse) => void
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | null>(null)
