import { Result } from 'antd'
import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router'
import type { VaiTro } from '@/constants/roles'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { PATHS } from './paths'

interface Props {
  /** Bỏ trống = chỉ cần đăng nhập. */
  roles?: VaiTro[]
  children: ReactNode
}

/** Chặn trang cần đăng nhập / cần vai trò. Chưa đăng nhập thì chuyển tới trang đăng nhập rồi quay lại. */
export function RbacGuard({ roles, children }: Props) {
  const { user } = useAuth()
  const location = useLocation()

  if (!user) return <Navigate to={PATHS.DANG_NHAP} replace state={{ from: location.pathname + location.search }} />
  if (roles && !roles.includes(user.vaiTro))
    return (
      <Result
        status="403"
        title="Không có quyền truy cập"
        subTitle="Tài khoản của bạn không được dùng chức năng này."
      />
    )
  return <>{children}</>
}
