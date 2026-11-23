import { Button, Descriptions, Form, InputNumber, Modal, Popconfirm } from 'antd'
import { useKhungGioMutations } from '@/features/danh-muc/pages/quan-tri-khung-gio/hooks/use-khung-gio'
import type { KhungGio } from '@/features/danh-muc/types/danh-muc'
import { formatGio, formatNgay } from '@/utils/format'

interface Props {
  /** null = đóng */
  khungGio: KhungGio | null
  onClose: () => void
}

/** Đổi sức chứa hoặc xóa một khung giờ. */
export function SuaKhungGioModal({ khungGio: k, onClose }: Props) {
  const { updateSucChua, remove } = useKhungGioMutations()

  return (
    <Modal
      open={!!k}
      title="Khung giờ"
      onCancel={onClose}
      destroyOnHidden
      footer={
        k && [
          <Popconfirm
            key="xoa"
            title="Xóa khung giờ này?"
            okText="Xóa"
            okButtonProps={{ danger: true }}
            onConfirm={() => remove.mutate(k.maKhungGio, { onSuccess: onClose })}
          >
            <Button danger disabled={k.soLuongDaDat > 0} loading={remove.isPending}>
              Xóa
            </Button>
          </Popconfirm>,
          <Button key="luu" type="primary" htmlType="submit" form="sua-khung-gio" loading={updateSucChua.isPending}>
            Lưu sức chứa
          </Button>,
        ]
      }
    >
      {k && (
        <>
          <Descriptions
            column={1}
            size="small"
            items={[
              { label: 'Ngày', children: formatNgay(k.ngay) },
              { label: 'Giờ', children: `${formatGio(k.gioBatDau)} – ${formatGio(k.gioKetThuc)}` },
              { label: 'Đã đặt', children: `${k.soLuongDaDat} người` },
            ]}
          />
          <Form
            key={k.maKhungGio}
            id="sua-khung-gio"
            initialValues={{ soLuongToiDa: k.soLuongToiDa }}
            layout="vertical"
            style={{ marginTop: 16 }}
            onFinish={(v: { soLuongToiDa: number }) =>
              updateSucChua.mutate({ id: k.maKhungGio, soLuongToiDa: v.soLuongToiDa }, { onSuccess: onClose })
            }
          >
            <Form.Item
              name="soLuongToiDa"
              label="Sức chứa"
              extra={k.soLuongDaDat > 0 ? `Không nhỏ hơn số người đã đặt (${k.soLuongDaDat}).` : undefined}
              rules={[{ required: true }]}
            >
              <InputNumber min={Math.max(1, k.soLuongDaDat)} max={1000} suffix="người" style={{ width: '100%' }} />
            </Form.Item>
          </Form>
        </>
      )}
    </Modal>
  )
}
