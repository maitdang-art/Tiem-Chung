import { Form, Input, InputNumber, Modal, Typography } from 'antd'
import { useKhoMutations } from '@/features/kho/pages/quan-tri-kho-vaccine/hooks/use-kho-mutations'
import type { BaoHuyLieuRequest, LoVaccine } from '@/features/kho/types/kho-vaccine'
import { applyFormErrors } from '@/utils/error'

interface Props {
  lo: LoVaccine | null
  onClose: () => void
}

/** Báo hủy liều hỏng / vỡ / hết hạn / lọ đa liều quá thời gian sau khi mở – trừ vào tồn kho. */
export function BaoHuyModal({ lo, onClose }: Props) {
  const [form] = Form.useForm<BaoHuyLieuRequest>()
  const { baoHuy } = useKhoMutations()

  const onFinish = (v: BaoHuyLieuRequest) =>
    baoHuy.mutate(
      { id: lo!.maLo, data: { soLieu: v.soLieu, lyDo: v.lyDo.trim() } },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={!!lo}
      title={`Báo hủy liều – lô ${lo?.soLo ?? ''}`}
      okText="Báo hủy"
      okButtonProps={{ danger: true }}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={baoHuy.isPending}
      destroyOnHidden
    >
      {lo && (
        <Typography.Paragraph type="secondary">
          {lo.tenVaccine} · {lo.tenCoSo} · {lo.quyCach} · còn tồn <b>{lo.soLuongTon}</b> liều
        </Typography.Paragraph>
      )}
      <Form form={form} layout="vertical" onFinish={onFinish}>
        <Form.Item name="soLieu" label="Số liều hủy" rules={[{ required: true, message: 'Nhập số liều hủy' }]}>
          <InputNumber min={1} max={lo?.soLuongTon || 1} precision={0} suffix="liều" style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item
          name="lyDo"
          label="Lý do hủy"
          rules={[{ required: true, whitespace: true, message: 'Nhập lý do hủy' }]}
        >
          <Input.TextArea
            rows={3}
            maxLength={300}
            showCount
            placeholder="Vỡ lọ, hỏng dây chuyền lạnh, lọ đa liều quá thời gian sau khi mở…"
          />
        </Form.Item>
      </Form>
    </Modal>
  )
}
