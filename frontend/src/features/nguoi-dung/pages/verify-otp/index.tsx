import { Button, Flex, Form, Input } from 'antd'
import { useNavigate, useSearchParams } from 'react-router'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { AuthCard } from '@/features/nguoi-dung/components/auth-card'
import { PATHS } from '@/app/routes/paths'
import authService from '@/features/nguoi-dung/api/auth-service'
import type { XacThucOtpRequest } from '@/features/nguoi-dung/types/auth'

export default function VerifyOtpPage() {
  const [params] = useSearchParams()
  const [form] = Form.useForm<XacThucOtpRequest>()
  const { login } = useAuth()
  const navigate = useNavigate()

  const xacThuc = useBaseMutation({
    mutationFn: (data: XacThucOtpRequest) => authService.xacThucOtp(data),
    onSuccess: (token) => {
      login(token)
      navigate(PATHS.HO_SO, { replace: true })
    },
  })
  const guiLai = useBaseMutation({ mutationFn: (email: string) => authService.guiLaiOtp(email) })

  return (
    <AuthCard
      title="Xác thực tài khoản"
      description="Nhập mã OTP gồm 6 chữ số đã gửi tới email đăng ký (hiệu lực 5 phút)"
    >
      <Form
        form={form}
        layout="vertical"
        initialValues={{ email: params.get('email') ?? '' }}
        onFinish={(v) => xacThuc.mutate(v)}
        requiredMark={false}
      >
        <Form.Item
          name="email"
          label="Email"
          rules={[{ required: true, type: 'email', message: 'Email không hợp lệ' }]}
        >
          <Input size="large" />
        </Form.Item>
        <Form.Item name="maOtp" label="Mã OTP" rules={[{ required: true, len: 6, message: 'Mã OTP gồm 6 chữ số' }]}>
          <Input.OTP length={6} size="large" />
        </Form.Item>
        <Button type="primary" htmlType="submit" block size="large" loading={xacThuc.isPending}>
          Xác thực
        </Button>
      </Form>
      <Flex justify="center" style={{ marginTop: 12 }}>
        <Button
          type="link"
          loading={guiLai.isPending}
          onClick={async () => {
            const { email } = await form.validateFields(['email'])
            guiLai.mutate(email)
          }}
        >
          Gửi lại mã OTP
        </Button>
      </Flex>
    </AuthCard>
  )
}
