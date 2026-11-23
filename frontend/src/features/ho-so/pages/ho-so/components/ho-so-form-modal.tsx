import { DatePicker, Form, Input, Modal, Radio, Select } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect } from 'react'
import { PhuongXaSelect } from '@/features/danh-muc/components/phuong-xa-select'
import { QUAN_HE, toOptions } from '@/constants/status'
import { useHoSoMutations } from '@/features/ho-so/pages/ho-so/hooks/use-ho-so-mutations'
import type { HoSo, LuuHoSoRequest } from '@/features/ho-so/types/ho-so'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

type FormValues = Omit<LuuHoSoRequest, 'ngaySinh'> & { ngaySinh: Dayjs }

interface Props {
  open: boolean
  /** null = thêm mới */
  hoSo: HoSo | null
  onClose: () => void
}

export function HoSoFormModal({ open, hoSo, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { create, update } = useHoSoMutations()

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (hoSo)
      form.setFieldsValue({
        hoTen: hoSo.hoTen,
        ngaySinh: dayjs(hoSo.ngaySinh),
        gioiTinh: hoSo.gioiTinh,
        quanHe: hoSo.quanHe,
        soDinhDanh: hoSo.soDinhDanh,
        maPhuongXa: hoSo.maPhuongXa,
        diaChi: hoSo.diaChi,
        tienSuBenh: hoSo.tienSuBenh,
        diUng: hoSo.diUng,
      })
  }, [open, hoSo, form])

  const onFinish = (v: FormValues) => {
    const data: LuuHoSoRequest = { ...v, ngaySinh: toDateOnly(v.ngaySinh) }
    const callbacks = { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) }
    if (hoSo) update.mutate({ id: hoSo.maHoSo, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  return (
    <Modal
      open={open}
      title={hoSo ? 'Cập nhật hồ sơ' : 'Thêm hồ sơ người tiêm'}
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={create.isPending || update.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ gioiTinh: 'NAM', quanHe: 'CON' }}>
        <Form.Item name="hoTen" label="Họ và tên" rules={[{ required: true, message: 'Nhập họ tên' }]}>
          <Input />
        </Form.Item>
        <Form.Item name="ngaySinh" label="Ngày sinh" rules={[{ required: true, message: 'Chọn ngày sinh' }]}>
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabledDate={(d) => d.isAfter(dayjs())} />
        </Form.Item>
        <Form.Item name="gioiTinh" label="Giới tính">
          <Radio.Group
            options={[
              { value: 'NAM', label: 'Nam' },
              { value: 'NU', label: 'Nữ' },
            ]}
          />
        </Form.Item>
        <Form.Item name="quanHe" label="Quan hệ với chủ tài khoản">
          <Select options={toOptions(QUAN_HE)} />
        </Form.Item>
        <Form.Item
          name="soDinhDanh"
          label="Số định danh cá nhân / CCCD"
          rules={[{ pattern: /^\d{12}$/, message: 'Gồm 12 chữ số' }]}
        >
          <Input maxLength={12} />
        </Form.Item>
        <Form.Item
          name="maPhuongXa"
          label="Phường/xã thường trú"
          tooltip="Trạm y tế phường/xã nơi bạn ở sẽ mời tiêm chủng mở rộng miễn phí cho trẻ theo địa bàn này"
          rules={[{ required: true, message: 'Chọn phường/xã' }]}
        >
          <PhuongXaSelect />
        </Form.Item>
        <Form.Item name="diaChi" label="Số nhà, tên đường">
          <Input placeholder="Ví dụ: 45 Hà Huy Tập" />
        </Form.Item>
        <Form.Item
          name="tienSuBenh"
          label="Tiền sử bệnh"
          tooltip="Bệnh nền, sinh non, bệnh tim bẩm sinh… – bác sĩ xem khi khám sàng lọc"
        >
          <Input.TextArea rows={2} />
        </Form.Item>
        <Form.Item name="diUng" label="Dị ứng">
          <Input.TextArea rows={2} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
