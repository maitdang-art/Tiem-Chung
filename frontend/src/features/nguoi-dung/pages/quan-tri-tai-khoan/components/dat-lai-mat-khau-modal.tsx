import { Form, Input, Modal, Typography } from 'antd'
import { useTaiKhoanMutations } from '@/features/nguoi-dung/pages/quan-tri-tai-khoan/hooks/use-tai-khoan-mutations'
import type { TaiKhoan } from '@/features/nguoi-dung/types/quan-ly-tai-khoan'
import { applyFormErrors } from '@/utils/error'

interface FormValues {
  matKhauMoi: string
  xacNhan: string
}

/** Quản trị viên đặt mật khẩu mới cho tài khoản; mọi phiên đăng nhập cũ bị hủy. */
export function DatLaiMatKhauModal({ taiKhoan, onClose }: { taiKhoan: TaiKhoan | null; onClose: () => void }) {
  const [form] = Form.useForm<FormValues>()
  const { datLaiMatKhau } = useTaiKhoanMutations()

  const onFinish = (v: FormValues) =>
    taiKhoan &&
    datLaiMatKhau.mutate(
      { id: taiKhoan.maTaiKhoan, matKhauMoi: v.matKhauMoi },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={!!taiKhoan}
      title={`Đặt lại mật khẩu – ${taiKhoan?.hoTen ?? ''}`}
      okText="Đặt lại"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={datLaiMatKhau.isPending}
      destroyOnHidden
    >
      <Typography.Paragraph type="secondary">Người dùng sẽ bị đăng xuất khỏi mọi thiết bị.</Typography.Paragraph>
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item
          name="matKhauMoi"
          label="Mật khẩu mới"
          rules={[
            { required: true, message: 'Nhập mật khẩu mới' },
            { min: 6, message: 'Tối thiểu 6 ký tự' },
          ]}
        >
          <Input.Password autoComplete="new-password" />
        </Form.Item>
        <Form.Item
          name="xacNhan"
          label="Nhập lại mật khẩu"
          dependencies={['matKhauMoi']}
          rules={[
            { required: true, message: 'Nhập lại mật khẩu' },
            ({ getFieldValue }) => ({
              validator: (_, v) =>
                !v || v === getFieldValue('matKhauMoi')
                  ? Promise.resolve()
                  : Promise.reject(new Error('Mật khẩu nhập lại không khớp')),
            }),
          ]}
        >
          <Input.Password autoComplete="new-password" />
        </Form.Item>
      </Form>
    </Modal>
  )
}
