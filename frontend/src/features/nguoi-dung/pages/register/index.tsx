import { Button, Flex, Form, Input } from 'antd'
import { Link, useNavigate } from 'react-router'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { AuthCard } from '@/features/nguoi-dung/components/auth-card'
import { PATHS } from '@/app/routes/paths'
import authService from '@/features/nguoi-dung/api/auth-service'
import type { DangKyRequest } from '@/features/nguoi-dung/types/auth'
import { applyFormErrors } from '@/utils/error'

export default function RegisterPage() {
  const [form] = Form.useForm<DangKyRequest & { xacNhan: string }>()
  const navigate = useNavigate()

  const mutation = useBaseMutation({
    mutationFn: (data: DangKyRequest) => authService.dangKy(data),
    onSuccess: (_, v) => navigate(`${PATHS.XAC_THUC_OTP}?email=${encodeURIComponent(v.email)}`),
  })

  const onFinish = (v: DangKyRequest & { xacNhan: string }) =>
    mutation.mutate(
      { hoTen: v.hoTen, soDienThoai: v.soDienThoai, email: v.email, matKhau: v.matKhau },
      { onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <AuthCard title="Đăng ký tài khoản" description="Mã OTP kích hoạt sẽ được gửi tới email của bạn">
      <Form form={form} layout="vertical" onFinish={onFinish} requiredMark={false}>
        <Form.Item name="hoTen" label="Họ và tên" rules={[{ required: true, message: 'Nhập họ tên' }]}>
          <Input size="large" />
        </Form.Item>
        <Form.Item
          name="soDienThoai"
          label="Số điện thoại"
          rules={[{ required: true, pattern: /^0\d{9}$/, message: 'Số điện thoại gồm 10 số, bắt đầu bằng 0' }]}
        >
          <Input size="large" />
        </Form.Item>
        <Form.Item
          name="email"
          label="Email"
          rules={[{ required: true, type: 'email', message: 'Email không hợp lệ' }]}
        >
          <Input size="large" />
        </Form.Item>
        <Form.Item name="matKhau" label="Mật khẩu" rules={[{ required: true, min: 6, message: 'Tối thiểu 6 ký tự' }]}>
          <Input.Password size="large" />
        </Form.Item>
        <Form.Item
          name="xacNhan"
          label="Nhập lại mật khẩu"
          dependencies={['matKhau']}
          rules={[
            { required: true, message: 'Nhập lại mật khẩu' },
            ({ getFieldValue }) => ({
              validator: (_, v) =>
                !v || v === getFieldValue('matKhau')
                  ? Promise.resolve()
                  : Promise.reject(new Error('Mật khẩu không khớp')),
            }),
          ]}
        >
          <Input.Password size="large" />
        </Form.Item>
        <Button type="primary" htmlType="submit" block size="large" loading={mutation.isPending}>
          Đăng ký
        </Button>
      </Form>
      <Flex justify="center" gap={4} style={{ marginTop: 16 }}>
        Đã có tài khoản? <Link to={PATHS.DANG_NHAP}>Đăng nhập</Link>
      </Flex>
    </AuthCard>
  )
}
