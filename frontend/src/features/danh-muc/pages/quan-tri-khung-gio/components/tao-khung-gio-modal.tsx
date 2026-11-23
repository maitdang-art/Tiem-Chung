import { DatePicker, Form, InputNumber, Modal, TimePicker } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect } from 'react'
import { useKhungGioMutations } from '@/features/danh-muc/pages/quan-tri-khung-gio/hooks/use-khung-gio'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

interface FormValues {
  ngay: Dayjs
  gio: [Dayjs, Dayjs]
  soLuongToiDa: number
}

interface Props {
  open: boolean
  maCoSo: string
  onClose: () => void
}

export function TaoKhungGioModal({ open, maCoSo, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { create } = useKhungGioMutations()

  useEffect(() => {
    if (open) form.resetFields()
  }, [open, form])

  const onFinish = (v: FormValues) =>
    create.mutate(
      {
        maCoSo,
        ngay: toDateOnly(v.ngay),
        gioBatDau: v.gio[0].format('HH:mm:00'),
        gioKetThuc: v.gio[1].format('HH:mm:00'),
        soLuongToiDa: v.soLuongToiDa,
      },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={open}
      title="Thêm khung giờ"
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={create.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ soLuongToiDa: 10 }}>
        <Form.Item name="ngay" label="Ngày" rules={[{ required: true, message: 'Chọn ngày' }]}>
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabledDate={(d) => d.isBefore(dayjs(), 'day')} />
        </Form.Item>
        <Form.Item name="gio" label="Giờ bắt đầu – kết thúc" rules={[{ required: true, message: 'Chọn giờ' }]}>
          <TimePicker.RangePicker format="HH:mm" minuteStep={5} style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item name="soLuongToiDa" label="Sức chứa" rules={[{ required: true }]}>
          <InputNumber min={1} max={1000} suffix="người" style={{ width: '100%' }} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
