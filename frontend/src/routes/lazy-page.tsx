import { Spin } from 'antd'
import { lazy, Suspense, type ComponentType, type ReactNode } from 'react'
import type { VaiTro } from '@/constants/roles'
import { RbacGuard } from '@/routes/rbac-guard'

/** Trang tải khi cần (code splitting). */
export function page(load: () => Promise<{ default: ComponentType }>) {
  const Page = lazy(load)
  return (
    <Suspense fallback={<Spin size="large" style={{ display: 'block', margin: '80px auto' }} />}>
      <Page />
    </Suspense>
  )
}

/** Bọc trang cần đăng nhập / cần vai trò. */
export const guard = (element: ReactNode, roles?: VaiTro[]) => <RbacGuard roles={roles}>{element}</RbacGuard>
