import { useContext } from 'react'
import { AuthContext } from '@/contexts/auth-context-value'

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth phải dùng bên trong <AuthProvider>')
  return ctx
}
