import { Form, Input, Modal } from 'antd'
import { useTiepNhanMutations } from '@/pages/staff/tiep-nhan/hooks/use-tiep-nhan'
import type { PhieuTaiCoSo } from '@/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'

interface Props {
  phieu: PhieuTaiCoSo | null
  onClose: () => void
}

export function TuChoiModal({ phieu, onClose }: Props) {
  const [form] = Form.useForm<{ lyDo: string }>()
  const { tuChoi } = useTiepNhanMutations()

  const onFinish = ({ lyDo }: { lyDo: string }) =>
    tuChoi.mutate({ id: phieu!.maPhieu, lyDo }, { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) })

  return (
    <Modal
      open={!!phieu}
      title={`Từ chối phiếu ${phieu?.soDon ?? ''}`}
      okText="Từ chối"
      okButtonProps={{ danger: true }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={tuChoi.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item
          name="lyDo"
          label="Lý do từ chối"
          extra="Lý do được gửi tới người đặt. Phiếu đã thanh toán trực tuyến sẽ được ghi nhận hoàn tiền."
          rules={[{ required: true, whitespace: true, message: 'Nhập lý do từ chối' }]}
        >
          <Input.TextArea rows={3} maxLength={500} showCount />
        </Form.Item>
      </Form>
    </Modal>
  )
}
