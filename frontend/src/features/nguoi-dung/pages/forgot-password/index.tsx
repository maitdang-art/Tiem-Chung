import { Button, Form, Input, Steps } from 'antd'
import { useState } from 'react'
import { useNavigate } from 'react-router'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { AuthCard } from '@/features/nguoi-dung/components/auth-card'
import { PATHS } from '@/app/routes/paths'
import authService from '@/features/nguoi-dung/api/auth-service'
import type { DatLaiMatKhauRequest } from '@/features/nguoi-dung/types/auth'

export default function ForgotPasswordPage() {
  const navigate = useNavigate()
  const [email, setEmail] = useState<string | null>(null)

  const guiOtp = useBaseMutation({
    mutationFn: (e: string) => authService.quenMatKhau(e),
    onSuccess: (_, e) => setEmail(e),
  })
  const datLai = useBaseMutation({
    mutationFn: (data: DatLaiMatKhauRequest) => authService.datLaiMatKhau(data),
    onSuccess: () => navigate(PATHS.DANG_NHAP),
  })

  return (
    <AuthCard title="Quên mật khẩu">
      <Steps
        size="small"
        current={email ? 1 : 0}
        items={[{ title: 'Nhập email' }, { title: 'Đặt mật khẩu mới' }]}
        style={{ marginBottom: 24 }}
      />
      {!email ? (
        <Form layout="vertical" onFinish={(v: { email: string }) => guiOtp.mutate(v.email)} requiredMark={false}>
          <Form.Item
            name="email"
            label="Email đã đăng ký"
            rules={[{ required: true, type: 'email', message: 'Email không hợp lệ' }]}
          >
            <Input size="large" />
          </Form.Item>
          <Button type="primary" htmlType="submit" block size="large" loading={guiOtp.isPending}>
            Gửi mã OTP
          </Button>
        </Form>
      ) : (
        <Form
          layout="vertical"
          onFinish={(v: Omit<DatLaiMatKhauRequest, 'email'>) => datLai.mutate({ ...v, email })}
          requiredMark={false}
        >
          <Form.Item name="maOtp" label="Mã OTP" rules={[{ required: true, len: 6, message: 'Mã OTP gồm 6 chữ số' }]}>
            <Input.OTP length={6} size="large" />
          </Form.Item>
          <Form.Item
            name="matKhauMoi"
            label="Mật khẩu mới"
            rules={[{ required: true, min: 6, message: 'Tối thiểu 6 ký tự' }]}
          >
            <Input.Password size="large" />
          </Form.Item>
          <Button type="primary" htmlType="submit" block size="large" loading={datLai.isPending}>
            Đặt lại mật khẩu
          </Button>
        </Form>
      )}
    </AuthCard>
  )
}
