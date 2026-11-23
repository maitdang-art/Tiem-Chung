import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { clearSession, getSession, onSessionChange, saveSession } from '@/lib/auth-session'
import { queryClient } from '@/lib/query-client'
import { startRealtime, stopRealtime } from '@/lib/realtime'
import authService from '@/features/nguoi-dung/api/auth-service'
import { AuthContext } from './auth-context-value'
import type { NguoiDung, TokenResponse } from '@/features/nguoi-dung/types/auth'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<NguoiDung | null>(() => getSession()?.nguoiDung ?? null)

  // Đồng bộ khi phiên đổi ở nơi khác (làm mới token, hết phiên trong http client)
  useEffect(() => onSessionChange((s) => setUser(s?.nguoiDung ?? null)), [])

  useEffect(() => {
    if (user) void startRealtime()
    else void stopRealtime()
  }, [user])

  const login = useCallback((token: TokenResponse) => saveSession(token), [])

  const logout = useCallback(async () => {
    const refreshToken = getSession()?.refreshToken
    clearSession()
    queryClient.clear()
    if (refreshToken) await authService.dangXuat(refreshToken).catch(() => undefined)
  }, [])

  const value = useMemo(() => ({ user, isAuthenticated: !!user, login, logout }), [user, login, logout])
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
