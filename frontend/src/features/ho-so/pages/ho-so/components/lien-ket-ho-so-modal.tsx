import { Alert, DatePicker, Form, Input, Modal, Select } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { QUAN_HE, toOptions } from '@/constants/status'
import { useHoSoMutations } from '@/features/ho-so/pages/ho-so/hooks/use-ho-so-mutations'
import type { LienKetHoSoRequest } from '@/features/ho-so/types/ho-so'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

type FormValues = Omit<LienKetHoSoRequest, 'ngaySinh'> & { ngaySinh: Dayjs }

interface Props {
  open: boolean
  onClose: () => void
}

/**
 * Liên kết hồ sơ lễ tân đã tạo tại quầy (chưa có tài khoản) vào tài khoản đang đăng nhập –
 * giữ nguyên toàn bộ lịch sử tiêm.
 */
export function LienKetHoSoModal({ open, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { lienKet } = useHoSoMutations()

  const onFinish = (v: FormValues) => {
    const data: LienKetHoSoRequest = {
      soDinhDanh: v.soDinhDanh?.trim() || null,
      maLienKet: v.maLienKet?.trim().toUpperCase() || null,
      ngaySinh: toDateOnly(v.ngaySinh),
      quanHe: v.quanHe,
    }
    lienKet.mutate(data, { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) })
  }

  return (
    <Modal
      open={open}
      title="Liên kết hồ sơ đã đăng ký tại cơ sở"
      okText="Liên kết"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={lienKet.isPending}
      destroyOnHidden
    >
      <Alert
        type="info"
        showIcon
        style={{ marginBottom: 16 }}
        title="Dành cho người đã từng đăng ký tiêm trực tiếp tại quầy của cơ sở"
        description="Nhập số định danh cá nhân hoặc mã liên kết in trên phiếu đăng ký tại quầy, cùng ngày sinh của người tiêm. Hồ sơ sau khi liên kết giữ nguyên toàn bộ lịch sử tiêm. Nếu chỉ nhập số định danh, số điện thoại tài khoản phải trùng số điện thoại liên hệ đã khai tại quầy."
      />
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ quanHe: 'BAN_THAN' }}>
        <Form.Item
          name="soDinhDanh"
          label="Số định danh cá nhân / CCCD"
          rules={[{ pattern: /^\d{12}$/, message: 'Gồm 12 chữ số' }]}
        >
          <Input maxLength={12} placeholder="12 chữ số" />
        </Form.Item>
        <Form.Item
          name="maLienKet"
          label="Mã liên kết"
          tooltip="In trên phiếu lễ tân đưa khi đăng ký tại quầy"
          normalize={(v?: string) => v?.toUpperCase()}
          dependencies={['soDinhDanh']}
          rules={[
            ({ getFieldValue }) => ({
              validator: (_, value?: string) =>
                value?.trim() || getFieldValue('soDinhDanh')?.trim()
                  ? Promise.resolve()
                  : Promise.reject(new Error('Nhập số định danh hoặc mã liên kết')),
            }),
          ]}
        >
          <Input maxLength={12} style={{ textTransform: 'uppercase' }} />
        </Form.Item>
        <Form.Item
          name="ngaySinh"
          label="Ngày sinh của người tiêm"
          rules={[{ required: true, message: 'Chọn ngày sinh' }]}
        >
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabledDate={(d) => d.isAfter(dayjs())} />
        </Form.Item>
        <Form.Item name="quanHe" label="Quan hệ với chủ tài khoản" rules={[{ required: true }]}>
          <Select options={toOptions(QUAN_HE)} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
