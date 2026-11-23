import { Form, Input, Modal, Select } from 'antd'
import { useEffect } from 'react'
import { NHAN_VIEN, TEN_VAI_TRO, VAI_TRO, type VaiTro } from '@/constants/roles'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import { useTaiKhoanMutations } from '@/features/nguoi-dung/pages/quan-tri-tai-khoan/hooks/use-tai-khoan-mutations'
import type { TaiKhoan, TaoTaiKhoanRequest } from '@/features/nguoi-dung/types/quan-ly-tai-khoan'
import { applyFormErrors } from '@/utils/error'

interface Props {
  open: boolean
  /** null = tạo tài khoản nhân viên mới */
  taiKhoan: TaiKhoan | null
  onClose: () => void
}

const VAI_TRO_NOI_BO: VaiTro[] = [...NHAN_VIEN, VAI_TRO.QUAN_TRI_VIEN]
const toOption = (v: VaiTro) => ({ value: v, label: TEN_VAI_TRO[v] })

export function TaiKhoanFormModal({ open, taiKhoan, onClose }: Props) {
  const [form] = Form.useForm<TaoTaiKhoanRequest>()
  const vaiTro = Form.useWatch('vaiTro', form) as VaiTro | undefined
  const { create, update } = useTaiKhoanMutations()
  const coSo = useCoSoQuanTri()
  const laNguoiDan = taiKhoan?.vaiTro === VAI_TRO.NGUOI_DAN
  const canCoSo = !!vaiTro && NHAN_VIEN.includes(vaiTro)

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (taiKhoan) form.setFieldsValue(taiKhoan)
  }, [open, taiKhoan, form])

  const onFinish = (v: TaoTaiKhoanRequest) => {
    const data = { ...v, maCoSo: canCoSo ? v.maCoSo : null }
    const callbacks = { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) }
    if (taiKhoan) update.mutate({ id: taiKhoan.maTaiKhoan, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  return (
    <Modal
      open={open}
      title={taiKhoan ? 'Cập nhật tài khoản' : 'Tạo tài khoản nhân viên'}
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={create.isPending || update.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ vaiTro: VAI_TRO.LE_TAN_THU_NGAN }}>
        <Form.Item name="hoTen" label="Họ và tên" rules={[{ required: true, message: 'Nhập họ tên' }]}>
          <Input />
        </Form.Item>
        <Form.Item
          name="soDienThoai"
          label="Số điện thoại (dùng để đăng nhập)"
          rules={[
            { required: true, message: 'Nhập số điện thoại' },
            { pattern: /^0\d{9}$/, message: 'Gồm 10 số, bắt đầu bằng 0' },
          ]}
        >
          <Input />
        </Form.Item>
        <Form.Item name="email" label="Email" rules={[{ type: 'email', message: 'Email không hợp lệ' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="cccd" label="CCCD" rules={[{ pattern: /^\d{12}$/, message: 'Gồm 12 chữ số' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="vaiTro" label="Vai trò" rules={[{ required: true, message: 'Chọn vai trò' }]}>
          <Select
            disabled={laNguoiDan}
            options={laNguoiDan ? [toOption(VAI_TRO.NGUOI_DAN)] : VAI_TRO_NOI_BO.map(toOption)}
          />
        </Form.Item>
        {canCoSo && (
          <Form.Item name="maCoSo" label="Cơ sở làm việc" rules={[{ required: true, message: 'Chọn cơ sở y tế' }]}>
            <Select
              loading={coSo.isLoading}
              options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo, disabled: !c.trangThai }))}
            />
          </Form.Item>
        )}
        {!taiKhoan && (
          <Form.Item
            name="matKhau"
            label="Mật khẩu ban đầu"
            rules={[
              { required: true, message: 'Nhập mật khẩu' },
              { min: 6, message: 'Tối thiểu 6 ký tự' },
            ]}
          >
            <Input.Password autoComplete="new-password" />
          </Form.Item>
        )}
      </Form>
    </Modal>
  )
}
