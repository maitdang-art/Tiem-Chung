import { Form, Input, InputNumber, Modal, Switch } from 'antd'
import { useEffect } from 'react'
import { useLichTcmrMutations } from '@/features/tcmr/pages/quan-tri-chuong-trinh/hooks/use-lich-tcmr'
import type { CapNhatChuongTrinhRequest, ChuongTrinh } from '@/features/tcmr/types/tcmr'
import { applyFormErrors } from '@/utils/error'

interface Props {
  chuongTrinh: ChuongTrinh | null
  onClose: () => void
}

export function ChuongTrinhFormModal({ chuongTrinh, onClose }: Props) {
  const [form] = Form.useForm<CapNhatChuongTrinhRequest>()
  const { updateChuongTrinh } = useLichTcmrMutations()

  useEffect(() => {
    if (chuongTrinh) form.setFieldsValue(chuongTrinh)
  }, [chuongTrinh, form])

  const onFinish = (data: CapNhatChuongTrinhRequest) => {
    if (!chuongTrinh) return
    updateChuongTrinh.mutate(
      { id: chuongTrinh.maChuongTrinh, data },
      { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) },
    )
  }

  return (
    <Modal
      open={!!chuongTrinh}
      title="Cập nhật chương trình"
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={updateChuongTrinh.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item
          name="tenChuongTrinh"
          label="Tên chương trình"
          rules={[{ required: true, message: 'Nhập tên chương trình' }]}
        >
          <Input />
        </Form.Item>
        <Form.Item name="coQuanBanHanh" label="Cơ quan ban hành">
          <Input />
        </Form.Item>
        <Form.Item label="Độ tuổi áp dụng (tháng)" style={{ marginBottom: 0 }}>
          <Form.Item name="doTuoiTuThang" style={{ display: 'inline-block', width: 'calc(50% - 8px)' }}>
            <InputNumber min={0} max={1200} placeholder="Từ" style={{ width: '100%' }} />
          </Form.Item>
          <Form.Item
            name="doTuoiDenThang"
            style={{ display: 'inline-block', width: 'calc(50% - 8px)', marginLeft: 16 }}
          >
            <InputNumber min={0} max={1200} placeholder="Đến" style={{ width: '100%' }} />
          </Form.Item>
        </Form.Item>
        <Form.Item name="moTa" label="Mô tả">
          <Input.TextArea rows={3} />
        </Form.Item>
        <Form.Item name="mienPhi" label="Miễn phí" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="trangThai" label="Đang áp dụng" valuePropName="checked">
          <Switch />
        </Form.Item>
      </Form>
    </Modal>
  )
}
