import { Form, Input, Modal } from 'antd'
import { useTiepNhanMutations } from '@/features/tai-co-so/pages/tiep-nhan/hooks/use-tiep-nhan'
import type { PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'

interface Props {
  phieu: PhieuTaiCoSo | null
  onClose: () => void
}

/** Lễ tân hủy lịch hẹn người dân chưa đến (phiếu Đã đặt lịch) – lý do được gửi tới người đặt. */
export function HuyLichHenModal({ phieu, onClose }: Props) {
  const [form] = Form.useForm<{ lyDo: string }>()
  const { huy } = useTiepNhanMutations()

  const onFinish = ({ lyDo }: { lyDo: string }) =>
    huy.mutate(
      { id: phieu!.maPhieu, lyDo: lyDo.trim() },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={!!phieu}
      title={`Hủy lịch hẹn ${phieu?.soDon ?? ''}`}
      okText="Hủy lịch hẹn"
      cancelText="Đóng"
      okButtonProps={{ danger: true }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={huy.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item
          name="lyDo"
          label="Lý do hủy"
          extra="Lý do được gửi tới người đặt. Phiếu đã thanh toán trực tuyến sẽ được ghi nhận hoàn tiền."
          rules={[{ required: true, whitespace: true, message: 'Nhập lý do hủy' }]}
        >
          <Input.TextArea rows={3} maxLength={500} showCount />
        </Form.Item>
      </Form>
    </Modal>
  )
}
