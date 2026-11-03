import { MedicineBoxFilled } from '@ant-design/icons'
import { Flex, Layout, Menu, Typography } from 'antd'
import { Link, Outlet, useLocation, useNavigate } from 'react-router'
import { ChatWidget } from '@/components/chat/chat-widget'
import { GioTiemBadge } from '@/components/gio-tiem/gio-tiem-badge'
import { NotificationBell } from '@/components/thong-bao/notification-bell'
import { VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/hooks/use-auth'
import { UserMenu } from '@/layouts/user-menu'
import { PATHS } from '@/routes/paths'

const MENU = [
  { key: PATHS.HOME, label: 'Trang chủ' },
  { key: PATHS.VACCINE, label: 'Vaccine' },
  { key: PATHS.DOT_TIEM, label: 'Tiêm chủng mở rộng' },
  { key: PATHS.TU_VAN, label: 'Tư vấn' },
]

/** Layout cho khách vãng lai và người dân. */
export function PublicLayout() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const selected = MENU.filter((m) => m.key !== PATHS.HOME && pathname.startsWith(m.key)).map((m) => m.key)

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Layout.Header
        style={{ background: '#fff', borderBottom: '1px solid #f0f0f0', position: 'sticky', top: 0, zIndex: 10, paddingInline: 24 }}
      >
        <Flex align="center" gap={24} style={{ height: '100%', maxWidth: 1280, margin: '0 auto' }}>
          <Link to={PATHS.HOME}>
            <Flex align="center" gap={8}>
              <MedicineBoxFilled style={{ fontSize: 24, color: '#1677ff' }} />
              <Typography.Text strong style={{ fontSize: 16, whiteSpace: 'nowrap' }}>
                Tiêm chủng Đà Nẵng
              </Typography.Text>
            </Flex>
          </Link>
          <Menu
            mode="horizontal"
            items={MENU}
            selectedKeys={pathname === PATHS.HOME ? [PATHS.HOME] : selected}
            onClick={({ key }) => navigate(key)}
            style={{ flex: 1, minWidth: 0, borderBottom: 'none' }}
          />
          <Flex align="center" gap={8}>
            {user?.vaiTro === VAI_TRO.NGUOI_DAN && <GioTiemBadge />}
            {user && <NotificationBell />}
            <UserMenu />
          </Flex>
        </Flex>
      </Layout.Header>
      <Layout.Content style={{ padding: 24 }}>
        <div style={{ maxWidth: 1280, margin: '0 auto' }}>
          <Outlet />
        </div>
      </Layout.Content>
      <Layout.Footer style={{ textAlign: 'center', color: '#8c8c8c' }}>
        Hệ thống tiêm chủng thành phố Đà Nẵng · Đồ án tốt nghiệp · Thông tin AI chỉ mang tính tham khảo, không thay thế tư vấn của
        cán bộ y tế.
      </Layout.Footer>
      <ChatWidget />
    </Layout>
  )
}
