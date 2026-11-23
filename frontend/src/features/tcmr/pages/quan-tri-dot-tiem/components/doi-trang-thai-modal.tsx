import { Alert, Form, Input, Modal } from 'antd'
import { useEffect } from 'react'
import { THAO_TAC_TRANG_THAI_DOT, TRANG_THAI_DOT_CAN_LY_DO } from '@/features/tcmr/constants'
import { useDotTiemMutations } from '@/features/tcmr/pages/quan-tri-dot-tiem/hooks/use-dot-tiem-admin'
import type { DotTiem } from '@/features/tcmr/types/tcmr'
import { applyFormErrors } from '@/utils/error'

export interface DoiTrangThaiState {
  dot: DotTiem
  trangThai: string
}

const CANH_BAO: Record<string, string> = {
  DA_HUY: 'Mọi phiếu chưa tiêm xong của đợt sẽ bị hủy và người đã đăng ký nhận được thông báo.',
  TAM_DUNG: 'Đợt ngừng nhận đăng ký và người đã đăng ký nhận được thông báo (ví dụ khi có phản ứng nặng sau tiêm).',
  DA_KET_THUC: 'Đợt kết thúc sẽ không thể mở lại.',
}

export function DoiTrangThaiModal({ state, onClose }: { state: DoiTrangThaiState | null; onClose: () => void }) {
  const [form] = Form.useForm<{ lyDo?: string }>()
  const { doiTrangThai } = useDotTiemMutations()
  const canLyDo = !!state && TRANG_THAI_DOT_CAN_LY_DO.includes(state.trangThai)

  useEffect(() => {
    if (state) form.resetFields()
  }, [state, form])

  const onFinish = ({ lyDo }: { lyDo?: string }) => {
    if (!state) return
    doiTrangThai.mutate(
      { id: state.dot.maDot, data: { trangThai: state.trangThai, lyDo } },
      { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) },
    )
  }

  return (
    <Modal
      open={!!state}
      title={state && `${THAO_TAC_TRANG_THAI_DOT[state.trangThai]}: ${state.dot.tenDot}`}
      okText="Xác nhận"
      okButtonProps={{ danger: state?.trangThai === 'DA_HUY' }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={doiTrangThai.isPending}
      destroyOnHidden
    >
      {state && CANH_BAO[state.trangThai] && (
        <Alert type="warning" showIcon title={CANH_BAO[state.trangThai]} style={{ marginBottom: 16 }} />
      )}
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item
          name="lyDo"
          label="Lý do"
          rules={canLyDo ? [{ required: true, whitespace: true, message: 'Nhập lý do' }] : []}
        >
          <Input.TextArea rows={3} maxLength={500} showCount />
        </Form.Item>
      </Form>
    </Modal>
  )
}
