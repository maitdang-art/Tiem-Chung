import { Form, Input, Modal } from 'antd'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { PHIEU_CUA_TOI_KEYS } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import phieuCuaToiService from '@/features/dat-lich/api/phieu-cua-toi-service'
import type { HuyPhieuRequest } from '@/features/dat-lich/types/phieu-cua-toi'
import { applyFormErrors } from '@/utils/error'

interface Props {
  open: boolean
  maPhieu: string
  /** Phiếu đã thanh toán online thì báo trước việc hoàn tiền. */
  daThanhToan: boolean
  onClose: () => void
}

export function HuyPhieuModal({ open, maPhieu, daThanhToan, onClose }: Props) {
  const [form] = Form.useForm<HuyPhieuRequest>()
  const huy = useBaseMutation({
    mutationFn: (data: HuyPhieuRequest) => phieuCuaToiService.huy(maPhieu, data),
    invalidateQueries: [PHIEU_CUA_TOI_KEYS.all],
  })

  return (
    <Modal
      open={open}
      title="Hủy phiếu đăng ký"
      okText="Hủy phiếu"
      cancelText="Đóng"
      okButtonProps={{ danger: true }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={huy.isPending}
      destroyOnHidden
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={(v) => huy.mutate(v, { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) })}
      >
        <p>
          Chỗ của bạn trong khung giờ sẽ được trả lại.
          {daThanhToan && ' Khoản đã thanh toán online sẽ được ghi nhận hoàn tiền.'}
        </p>
        <Form.Item
          name="lyDo"
          label="Lý do hủy"
          rules={[{ required: true, whitespace: true, message: 'Nhập lý do hủy' }]}
        >
          <Input.TextArea rows={3} maxLength={500} showCount />
        </Form.Item>
      </Form>
    </Modal>
  )
}
