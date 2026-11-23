import { Button, Card, Col, Form, Input, Row } from 'antd'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { updateNguoiDung } from '@/lib/auth-session'
import { PATHS } from '@/app/routes/paths'
import authService from '@/features/nguoi-dung/api/auth-service'
import type { CapNhatThongTinRequest, DoiMatKhauRequest } from '@/features/nguoi-dung/types/auth'
import { applyFormErrors } from '@/utils/error'

export default function TaiKhoanPage() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [infoForm] = Form.useForm<CapNhatThongTinRequest>()
  const [pwForm] = Form.useForm<DoiMatKhauRequest>()

  const capNhat = useBaseMutation({
    mutationFn: (data: CapNhatThongTinRequest) => authService.capNhatThongTin(data),
    onSuccess: (nguoiDung) => updateNguoiDung(nguoiDung),
  })
  const doiMatKhau = useBaseMutation({
    mutationFn: (data: DoiMatKhauRequest) => authService.doiMatKhau(data),
    onSuccess: async () => {
      await logout()
      navigate(PATHS.DANG_NHAP)
    },
  })

  if (!user) return null

  return (
    <>
      <PageHeader title="Tài khoản của tôi" description={`Số điện thoại đăng nhập: ${user.soDienThoai}`} />
      <Row gutter={[16, 16]}>
        <Col xs={24} lg={12}>
          <Card title="Thông tin cá nhân">
            <Form
              form={infoForm}
              layout="vertical"
              initialValues={{ hoTen: user.hoTen, email: user.email, cccd: user.cccd }}
              onFinish={(v) => capNhat.mutate(v, { onError: (e) => applyFormErrors(infoForm, e) })}
            >
              <Form.Item name="hoTen" label="Họ và tên" rules={[{ required: true, message: 'Nhập họ tên' }]}>
                <Input />
              </Form.Item>
              <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Email không hợp lệ' }]}>
                <Input />
              </Form.Item>
              <Form.Item name="cccd" label="Số CCCD" rules={[{ pattern: /^\d{12}$/, message: 'CCCD gồm 12 chữ số' }]}>
                <Input />
              </Form.Item>
              <Button type="primary" htmlType="submit" loading={capNhat.isPending}>
                Lưu thông tin
              </Button>
            </Form>
          </Card>
        </Col>
        <Col xs={24} lg={12}>
          <Card title="Đổi mật khẩu">
            <Form form={pwForm} layout="vertical" onFinish={(v) => doiMatKhau.mutate(v)}>
              <Form.Item
                name="matKhauCu"
                label="Mật khẩu hiện tại"
                rules={[{ required: true, message: 'Nhập mật khẩu hiện tại' }]}
              >
                <Input.Password />
              </Form.Item>
              <Form.Item
                name="matKhauMoi"
                label="Mật khẩu mới"
                rules={[{ required: true, min: 6, message: 'Tối thiểu 6 ký tự' }]}
              >
                <Input.Password />
              </Form.Item>
              <Button type="primary" htmlType="submit" loading={doiMatKhau.isPending}>
                Đổi mật khẩu
              </Button>
            </Form>
          </Card>
        </Col>
      </Row>
    </>
  )
}
