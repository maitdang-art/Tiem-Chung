import { Checkbox, DatePicker, Form, InputNumber, Modal, Select } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect } from 'react'
import { THU_TRONG_TUAN } from '@/features/danh-muc/constants'
import { toTimeOnly, useKhungGioMutations } from '@/features/danh-muc/pages/quan-tri-khung-gio/hooks/use-khung-gio'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

interface FormValues {
  khoangNgay: [Dayjs, Dayjs]
  dsGioBatDau: string[]
  thoiLuongPhut: number
  soLuongToiDa: number
  dsThu: number[]
}

/** Các mốc 30 phút từ 06:00 đến 20:30. */
const GIO_OPTIONS = Array.from({ length: 30 }, (_, i) => {
  const gio = `${String(6 + Math.floor(i / 2)).padStart(2, '0')}:${i % 2 ? '30' : '00'}`
  return { value: gio, label: gio }
})

const MAC_DINH: Partial<FormValues> = {
  dsGioBatDau: ['07:30', '08:30', '09:30', '10:30', '13:30', '14:30', '15:30', '16:30'],
  thoiLuongPhut: 60,
  soLuongToiDa: 10,
  dsThu: [1, 2, 3, 4, 5, 6, 0],
}

interface Props {
  open: boolean
  maCoSo: string
  onClose: () => void
}

export function SinhKhungGioModal({ open, maCoSo, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { sinhHangLoat } = useKhungGioMutations()

  useEffect(() => {
    if (open) form.resetFields()
  }, [open, form])

  const onFinish = (v: FormValues) =>
    sinhHangLoat.mutate(
      {
        maCoSo,
        tuNgay: toDateOnly(v.khoangNgay[0]),
        denNgay: toDateOnly(v.khoangNgay[1]),
        dsGioBatDau: v.dsGioBatDau.map(toTimeOnly),
        thoiLuongPhut: v.thoiLuongPhut,
        soLuongToiDa: v.soLuongToiDa,
        dsThu: v.dsThu,
      },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={open}
      title="Sinh khung giờ hàng loạt"
      okText="Tạo khung giờ"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={sinhHangLoat.isPending}
      destroyOnHidden
      width={600}
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={MAC_DINH}>
        <Form.Item name="khoangNgay" label="Khoảng ngày" rules={[{ required: true, message: 'Chọn khoảng ngày' }]}>
          <DatePicker.RangePicker
            format="DD/MM/YYYY"
            style={{ width: '100%' }}
            disabledDate={(d) => d.isBefore(dayjs(), 'day')}
          />
        </Form.Item>
        <Form.Item
          name="dsThu"
          label="Các ngày trong tuần"
          rules={[{ required: true, type: 'array', min: 1, message: 'Chọn ít nhất một ngày' }]}
        >
          <Checkbox.Group options={THU_TRONG_TUAN} />
        </Form.Item>
        <Form.Item
          name="dsGioBatDau"
          label="Giờ bắt đầu các khung"
          extra="Khung trùng với khung đã có (hoặc đã qua giờ) sẽ được bỏ qua."
          rules={[{ required: true, type: 'array', min: 1, message: 'Chọn ít nhất một giờ' }]}
        >
          <Select mode="multiple" options={GIO_OPTIONS} />
        </Form.Item>
        <Form.Item name="thoiLuongPhut" label="Thời lượng mỗi khung" rules={[{ required: true }]}>
          <InputNumber min={10} max={480} step={10} suffix="phút" style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item name="soLuongToiDa" label="Sức chứa mỗi khung" rules={[{ required: true }]}>
          <InputNumber min={1} max={1000} suffix="người" style={{ width: '100%' }} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
