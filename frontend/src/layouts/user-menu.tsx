import { DownOutlined, LogoutOutlined, UserOutlined } from '@ant-design/icons'
import { Avatar, Button, Dropdown, Flex, Typography, type MenuProps } from 'antd'
import { useNavigate } from 'react-router'
import { NHAN_VIEN, TEN_VAI_TRO, VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { trangChuTheoVaiTro } from './menu-config'
import { PATHS } from '@/app/routes/paths'

/** Avatar + menu tài khoản trên header (dùng chung cho mọi layout). */
export function UserMenu() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  if (!user) {
    return (
      <Flex gap={8}>
        <Button onClick={() => navigate(PATHS.DANG_NHAP)}>Đăng nhập</Button>
        <Button type="primary" onClick={() => navigate(PATHS.DANG_KY)}>
          Đăng ký
        </Button>
      </Flex>
    )
  }

  const laNguoiDan = user.vaiTro === VAI_TRO.NGUOI_DAN
  const items: MenuProps['items'] = [
    ...(laNguoiDan
      ? [
          { key: PATHS.HO_SO, label: 'Hồ sơ người tiêm' },
          { key: PATHS.PHIEU_CUA_TOI, label: 'Phiếu đăng ký của tôi' },
          { key: PATHS.THONG_BAO, label: 'Thông báo' },
        ]
      : [
          {
            key: trangChuTheoVaiTro(user.vaiTro),
            label: NHAN_VIEN.includes(user.vaiTro) ? 'Trang nhân viên' : 'Trang quản trị',
          },
        ]),
    { key: PATHS.TAI_KHOAN, label: 'Tài khoản của tôi' },
    { type: 'divider' },
    { key: 'logout', label: 'Đăng xuất', icon: <LogoutOutlined />, danger: true },
  ]

  const onClick: MenuProps['onClick'] = async ({ key }) => {
    if (key === 'logout') {
      await logout()
      navigate(PATHS.DANG_NHAP)
    } else navigate(key)
  }

  return (
    <Dropdown menu={{ items, onClick }} trigger={['click']}>
      <Button type="text" style={{ height: 'auto', padding: '4px 8px' }}>
        <Flex align="center" gap={8}>
          <Avatar size="small" icon={<UserOutlined />} style={{ background: 'var(--tc-color-primary)' }} />
          <Flex vertical align="flex-start" style={{ lineHeight: 1.2 }}>
            <Typography.Text strong>{user.hoTen}</Typography.Text>
            <Typography.Text type="secondary" style={{ fontSize: 12 }}>
              {TEN_VAI_TRO[user.vaiTro]}
              {user.tenCoSo ? ` · ${user.tenCoSo}` : ''}
            </Typography.Text>
          </Flex>
          <DownOutlined style={{ fontSize: 10 }} />
        </Flex>
      </Button>
    </Dropdown>
  )
}
