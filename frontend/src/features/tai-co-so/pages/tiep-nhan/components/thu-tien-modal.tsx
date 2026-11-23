import { Descriptions, Form, Input, Modal, Radio } from 'antd'
import { PHUONG_THUC_THANH_TOAN } from '@/constants/status'
import { useTiepNhanMutations } from '@/features/tai-co-so/pages/tiep-nhan/hooks/use-tiep-nhan'
import type { PhieuTaiCoSo, ThuTienRequest } from '@/features/tai-co-so/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'
import { formatTien } from '@/utils/format'

const PHUONG_THUC_TAI_QUAY = ['TIEN_MAT', 'CHUYEN_KHOAN', 'THE'].map((value) => ({
  value,
  label: PHUONG_THUC_THANH_TOAN[value].label,
}))

interface Props {
  phieu: PhieuTaiCoSo | null
  onClose: () => void
}

/** Thu tiền tại quầy cho phiếu dịch vụ chưa thanh toán. */
export function ThuTienModal({ phieu, onClose }: Props) {
  const [form] = Form.useForm<ThuTienRequest>()
  const { thuTien } = useTiepNhanMutations()
  const phuongThuc = Form.useWatch('phuongThuc', form)

  const onFinish = (data: ThuTienRequest) =>
    thuTien.mutate({ id: phieu!.maPhieu, data }, { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) })

  return (
    <Modal
      open={!!phieu}
      title={`Thu tiền phiếu ${phieu?.soDon ?? ''}`}
      okText="Xác nhận đã thu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={thuTien.isPending}
      destroyOnHidden
    >
      {phieu && (
        <Descriptions
          size="small"
          column={1}
          style={{ marginBottom: 16 }}
          items={[
            { label: 'Người tiêm', children: phieu.hoTen },
            {
              label: 'Các mũi',
              children: phieu.chiTiet
                .filter((c) => !['TAM_HOAN', 'CHONG_CHI_DINH', 'DA_HUY'].includes(c.trangThai))
                .map((c) => `${c.tenVaccine} (mũi ${c.muiThu})`)
                .join(', '),
            },
            { label: 'Số tiền', children: <strong>{formatTien(phieu.soTienPhaiTra)}</strong> },
          ]}
        />
      )}
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ phuongThuc: 'TIEN_MAT' }}>
        <Form.Item name="phuongThuc" label="Phương thức">
          <Radio.Group options={PHUONG_THUC_TAI_QUAY} optionType="button" />
        </Form.Item>
        {phuongThuc !== 'TIEN_MAT' && (
          <Form.Item name="maGiaoDich" label="Mã giao dịch / số chuẩn chi">
            <Input maxLength={100} />
          </Form.Item>
        )}
      </Form>
    </Modal>
  )
}
