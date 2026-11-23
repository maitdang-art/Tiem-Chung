import { Flex, Layout, Menu, Typography } from 'antd'
import { useState } from 'react'
import { Link, Outlet, useLocation, useNavigate } from 'react-router'
import { LogoMark } from '@/components/ui/logo-mark'
import { NotificationBell } from '@/features/thong-bao/components/notification-bell'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { DASHBOARD_MENU } from './menu-config'
import { UserMenu } from './user-menu'
import { PATHS } from '@/app/routes/paths'

/** Layout khu vực nhân viên (/nhan-vien) và quản trị (/quan-tri): menu trái lọc theo vai trò. */
export function DashboardLayout() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const [collapsed, setCollapsed] = useState(false)

  const items = DASHBOARD_MENU.filter((m) => user && m.roles.includes(user.vaiTro)).map((m) => ({
    key: m.path,
    icon: m.icon,
    label: m.label,
  }))
  // Mục khớp dài nhất với đường dẫn hiện tại (để /quan-tri không sáng cùng /quan-tri/vaccine)
  const selected = items
    .filter((i) => pathname === i.key || pathname.startsWith(`${i.key}/`))
    .sort((a, b) => b.key.length - a.key.length)[0]?.key

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Layout.Sider
        theme="light"
        collapsible
        collapsed={collapsed}
        onCollapse={setCollapsed}
        width={230}
        // Menu đứng yên khi cuộn nội dung; menu dài thì cuộn riêng
        style={{ borderRight: '1px solid #f0f0f0', position: 'sticky', top: 0, height: '100vh', overflow: 'auto' }}
      >
        <Link to={PATHS.HOME}>
          <Flex align="center" justify="center" gap={8} style={{ height: 64 }}>
            <LogoMark size={30} />
            {!collapsed && <Typography.Text strong>Tiêm chủng Đà Nẵng</Typography.Text>}
          </Flex>
        </Link>
        <Menu
          mode="inline"
          items={items}
          selectedKeys={selected ? [selected] : []}
          onClick={({ key }) => navigate(key)}
        />
      </Layout.Sider>
      <Layout>
        <Layout.Header
          style={{
            background: '#fff',
            borderBottom: '1px solid #f0f0f0',
            paddingInline: 24,
            position: 'sticky',
            top: 0,
            zIndex: 10,
          }}
        >
          <Flex justify="flex-end" align="center" gap={8} style={{ height: '100%' }}>
            <NotificationBell />
            <UserMenu />
          </Flex>
        </Layout.Header>
        <Layout.Content style={{ padding: 24 }}>
          <Outlet />
        </Layout.Content>
      </Layout>
    </Layout>
  )
}
