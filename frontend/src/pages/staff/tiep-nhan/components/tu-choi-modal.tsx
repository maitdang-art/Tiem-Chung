import { Form, Input, Modal } from 'antd'
import { useTiepNhanMutations } from '@/pages/staff/tiep-nhan/hooks/use-tiep-nhan'
import type { PhieuTaiCoSo } from '@/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'

/** Từ chối phiếu, hoặc yêu cầu người dân bổ sung/đổi lịch – cả hai đều cần ghi lý do gửi người đặt. */
export type LoaiXuLy = 'tu-choi' | 'bo-sung'

const NOI_DUNG: Record<LoaiXuLy, { tieuDe: string; nut: string; nhan: string; goiY: string }> = {
  'tu-choi': {
    tieuDe: 'Từ chối phiếu',
    nut: 'Từ chối',
    nhan: 'Lý do từ chối',
    goiY: 'Lý do được gửi tới người đặt. Phiếu đã thanh toán trực tuyến sẽ được ghi nhận hoàn tiền.',
  },
  'bo-sung': {
    tieuDe: 'Yêu cầu bổ sung phiếu',
    nut: 'Gửi yêu cầu',
    nhan: 'Nội dung cần bổ sung',
    goiY: 'Ví dụ: khung giờ đã kín lịch bác sĩ, vui lòng đổi sang buổi khác. Người dân đổi lịch xong phiếu sẽ về chờ duyệt.',
  },
}

interface Props {
  loai: LoaiXuLy
  phieu: PhieuTaiCoSo | null
  onClose: () => void
}

export function TuChoiModal({ loai, phieu, onClose }: Props) {
  const [form] = Form.useForm<{ lyDo: string }>()
  const { tuChoi, yeuCauBoSung } = useTiepNhanMutations()
  const mutation = loai === 'tu-choi' ? tuChoi : yeuCauBoSung
  const nd = NOI_DUNG[loai]

  const onFinish = ({ lyDo }: { lyDo: string }) =>
    mutation.mutate({ id: phieu!.maPhieu, lyDo }, { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) })

  return (
    <Modal
      open={!!phieu}
      title={`${nd.tieuDe} ${phieu?.soDon ?? ''}`}
      okText={nd.nut}
      okButtonProps={{ danger: loai === 'tu-choi' }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={mutation.isPending}
      destroyOnHidden
    >
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item name="lyDo" label={nd.nhan} extra={nd.goiY} rules={[{ required: true, whitespace: true, message: `Nhập ${nd.nhan.toLowerCase()}` }]}>
          <Input.TextArea rows={3} maxLength={500} showCount />
        </Form.Item>
      </Form>
    </Modal>
  )
}
