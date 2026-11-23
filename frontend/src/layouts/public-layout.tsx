import { MenuOutlined } from '@ant-design/icons'
import { Button, Drawer, Flex, Menu } from 'antd'
import { useState } from 'react'
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router'
import { ChatWidget } from '@/features/tro-chuyen/components/chat-widget'
import { GioTiemBadge } from '@/features/dat-lich/components/gio-tiem-badge'
import { LogoMark } from '@/components/ui/logo-mark'
import { NotificationBell } from '@/features/thong-bao/components/notification-bell'
import { VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { UserMenu } from './user-menu'
import { PATHS } from '@/app/routes/paths'

const NAM_HIEN_TAI = new Date().getFullYear()

const MENU = [
  { key: PATHS.HOME, label: 'Trang chủ' },
  { key: PATHS.VACCINE, label: 'Danh mục vaccine' },
  { key: PATHS.DOT_TIEM, label: 'Tiêm chủng mở rộng' },
  { key: PATHS.TU_VAN, label: 'Tư vấn' },
]

export function Logo() {
  return (
    <Link to={PATHS.HOME} className="pl-logo">
      <LogoMark size={38} />
      <span>
        Tiêm chủng Đà Nẵng
        <small>Sổ tiêm điện tử · Đặt lịch trực tuyến</small>
      </span>
    </Link>
  )
}

function Footer() {
  return (
    <footer className="pl-footer">
      <div className="pl-footer-inner">
        <div className="pl-footer-grid">
          <div>
            <h4>Tiêm chủng Đà Nẵng</h4>
            <p>
              Hệ thống quản lý tiêm chủng cho người dân thành phố Đà Nẵng: sổ tiêm điện tử, đặt lịch tiêm dịch vụ và
              đăng ký tiêm chủng mở rộng tại trạm y tế phường.
            </p>
          </div>
          <div>
            <h4>Dịch vụ</h4>
            <ul>
              <li>
                <Link to={PATHS.VACCINE}>Danh mục vaccine</Link>
              </li>
              <li>
                <Link to={PATHS.GIO_TIEM}>Đặt lịch tiêm dịch vụ</Link>
              </li>
              <li>
                <Link to={PATHS.DOT_TIEM}>Tiêm chủng mở rộng</Link>
              </li>
              <li>
                <Link to={PATHS.HO_SO}>Sổ tiêm chủng điện tử</Link>
              </li>
            </ul>
          </div>
          <div>
            <h4>Hỗ trợ</h4>
            <ul>
              <li>
                <Link to={PATHS.TU_VAN}>Tư vấn trực tuyến</Link>
              </li>
              <li>
                <Link to={`${PATHS.HOME}#quy-trinh`}>Quy trình tiêm chủng</Link>
              </li>
              <li>
                <Link to={`${PATHS.HOME}#hoi-dap`}>Câu hỏi thường gặp</Link>
              </li>
              <li>
                <Link to={PATHS.DANG_KY}>Đăng ký tài khoản</Link>
              </li>
            </ul>
          </div>
          <div>
            <h4>Lưu ý</h4>
            <p>
              Thông tin trên website chỉ mang tính tham khảo. Bác sĩ sẽ khám sàng lọc và chỉ định trước mỗi mũi tiêm.
              Khi có phản ứng bất thường sau tiêm, hãy đến cơ sở y tế gần nhất.
            </p>
          </div>
        </div>
        <div className="pl-footer-bottom">
          <span>© {NAM_HIEN_TAI} Hệ thống tiêm chủng thành phố Đà Nẵng · Đồ án tốt nghiệp</span>
          <span>Hotline hỗ trợ tiêm chủng: 1900 0000</span>
        </div>
      </div>
      <div className="pl-footer-watermark">Tiêm chủng Đà Nẵng</div>
    </footer>
  )
}

/** Layout cho khách vãng lai và người dân. */
export function PublicLayout() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const { pathname } = useLocation()
  const [moMenu, setMoMenu] = useState(false)
  const laNguoiDan = user?.vaiTro === VAI_TRO.NGUOI_DAN
  const dangChon = MENU.filter((m) => (m.key === PATHS.HOME ? pathname === m.key : pathname.startsWith(m.key))).map(
    (m) => m.key,
  )

  return (
    <Flex vertical style={{ minHeight: '100vh' }}>
      <header className="pl-header">
        <div className="pl-header-inner">
          <Logo />
          <nav className="pl-nav">
            {MENU.map((m) => (
              <NavLink
                key={m.key}
                to={m.key}
                end={m.key === PATHS.HOME}
                className={({ isActive }) => (isActive ? 'active' : '')}
              >
                {m.label}
              </NavLink>
            ))}
          </nav>
          <div className="pl-actions">
            {laNguoiDan && <GioTiemBadge />}
            {user && <NotificationBell />}
            <span className="pl-hide-mobile">
              <UserMenu />
            </span>
            {(!user || laNguoiDan) && (
              <Button type="primary" shape="round" className="pl-hide-mobile" onClick={() => navigate(PATHS.GIO_TIEM)}>
                Đặt lịch tiêm
              </Button>
            )}
            <Button className="pl-menu-btn" shape="circle" icon={<MenuOutlined />} onClick={() => setMoMenu(true)} />
          </div>
        </div>
      </header>

      <Drawer open={moMenu} onClose={() => setMoMenu(false)} size={300} title={<Logo />}>
        <Menu
          mode="inline"
          items={MENU}
          selectedKeys={dangChon}
          onClick={({ key }) => {
            setMoMenu(false)
            navigate(key)
          }}
          style={{ borderInlineEnd: 'none' }}
        />
        <Flex vertical gap={12} style={{ marginTop: 16 }}>
          <UserMenu />
          {(!user || laNguoiDan) && (
            <Button type="primary" shape="round" block onClick={() => (setMoMenu(false), navigate(PATHS.GIO_TIEM))}>
              Đặt lịch tiêm
            </Button>
          )}
        </Flex>
      </Drawer>

      <main className="pl-content" style={{ flex: 1 }}>
        <Outlet />
      </main>
      <Footer />
      <ChatWidget />
    </Flex>
  )
}
