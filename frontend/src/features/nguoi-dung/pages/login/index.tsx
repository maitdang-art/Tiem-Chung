import { LockOutlined, UserOutlined } from '@ant-design/icons'
import { useMutation } from '@tanstack/react-query'
import { Alert, Button, Flex, Form, Input } from 'antd'
import { Link, useLocation, useNavigate } from 'react-router'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { trangChuTheoVaiTro } from '@/layouts/menu-config'
import { AuthCard } from '@/features/nguoi-dung/components/auth-card'
import { PATHS } from '@/app/routes/paths'
import authService from '@/features/nguoi-dung/api/auth-service'
import { ApiError } from '@/types/common'
import type { DangNhapRequest } from '@/features/nguoi-dung/types/auth'
import { getApiErrorMessage } from '@/utils/error'

export default function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const from = (location.state as { from?: string } | null)?.from

  const mutation = useMutation({
    mutationFn: (data: DangNhapRequest) => authService.dangNhap(data),
    onSuccess: (res) => {
      login(res.data)
      navigate(from ?? trangChuTheoVaiTro(res.data.nguoiDung.vaiTro), { replace: true })
    },
  })
  // Tài khoản chưa kích hoạt: gợi ý nhập OTP
  const chuaKichHoat = mutation.error instanceof ApiError && mutation.error.message.includes('chưa được kích hoạt')

  return (
    <AuthCard title="Đăng nhập" description="Dùng số điện thoại, email hoặc CCCD đã đăng ký">
      {mutation.error && (
        <Alert
          type="error"
          showIcon
          style={{ marginBottom: 16 }}
          title={getApiErrorMessage(mutation.error)}
          action={chuaKichHoat ? <Link to={PATHS.XAC_THUC_OTP}>Nhập OTP</Link> : undefined}
        />
      )}
      <Form layout="vertical" onFinish={(v: DangNhapRequest) => mutation.mutate(v)} requiredMark={false}>
        <Form.Item
          name="tenDangNhap"
          label="Tên đăng nhập"
          rules={[{ required: true, message: 'Nhập số điện thoại / email / CCCD' }]}
        >
          <Input prefix={<UserOutlined />} placeholder="0901234567" size="large" autoFocus />
        </Form.Item>
        <Form.Item name="matKhau" label="Mật khẩu" rules={[{ required: true, message: 'Nhập mật khẩu' }]}>
          <Input.Password prefix={<LockOutlined />} size="large" />
        </Form.Item>
        <Flex justify="flex-end" style={{ marginTop: -8, marginBottom: 16 }}>
          <Link to={PATHS.QUEN_MAT_KHAU}>Quên mật khẩu?</Link>
        </Flex>
        <Button type="primary" htmlType="submit" block size="large" loading={mutation.isPending}>
          Đăng nhập
        </Button>
      </Form>
      <Flex justify="center" gap={4} style={{ marginTop: 16 }}>
        Chưa có tài khoản? <Link to={PATHS.DANG_KY}>Đăng ký</Link>
      </Flex>
    </AuthCard>
  )
}
