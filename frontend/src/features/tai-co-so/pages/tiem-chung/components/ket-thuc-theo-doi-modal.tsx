import { Alert, Form, Input, Modal, Radio, Select, Switch } from 'antd'
import { MUC_DO_PHAN_UNG, toOptions } from '@/constants/status'
import { KET_LUAN_THEO_DOI } from '@/features/tai-co-so/constants'
import { useTiemChungMutations } from '@/features/tai-co-so/pages/tiem-chung/hooks/use-tiem-chung'
import type { KetThucTheoDoiRequest, TheoDoi } from '@/features/tai-co-so/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'

interface Props {
  theoDoi: TheoDoi | null
  /** Chưa đủ 30 phút: chỉ được kết thúc khi ghi nhận phản ứng nặng. */
  chuaDuThoiGian: boolean
  onClose: () => void
}

export function KetThucTheoDoiModal({ theoDoi, chuaDuThoiGian, onClose }: Props) {
  const [form] = Form.useForm<KetThucTheoDoiRequest>()
  const { ketThuc } = useTiemChungMutations()
  const coPhanUng = Form.useWatch('coPhanUng', form)
  const mucDo = Form.useWatch('mucDo', form)

  const onFinish = (data: KetThucTheoDoiRequest) =>
    ketThuc.mutate(
      { maTheoDoi: theoDoi!.maTheoDoi, data },
      { onSuccess: onClose, onError: (e) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={!!theoDoi}
      title={`Kết thúc theo dõi – ${theoDoi?.hoTen ?? ''}`}
      okText="Kết thúc theo dõi"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={ketThuc.isPending}
      destroyOnHidden
    >
      {chuaDuThoiGian && (
        <Alert
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
          title="Chưa đủ 30 phút theo dõi"
          description="Chỉ kết thúc sớm khi ghi nhận phản ứng nặng để chuyển xử trí."
        />
      )}
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={{ coPhanUng: false, ketLuan: 'BINH_THUONG' }}
      >
        <Form.Item name="coPhanUng" label="Có phản ứng sau tiêm" valuePropName="checked">
          <Switch />
        </Form.Item>
        {coPhanUng && (
          <>
            <Form.Item name="mucDo" label="Mức độ" rules={[{ required: true, message: 'Chọn mức độ' }]}>
              <Radio.Group options={toOptions(MUC_DO_PHAN_UNG)} optionType="button" />
            </Form.Item>
            <Form.Item
              name="moTaPhanUng"
              label="Mô tả phản ứng"
              rules={[{ required: true, message: 'Mô tả phản ứng' }]}
            >
              <Input.TextArea rows={2} placeholder="Sốt nhẹ, sưng đỏ vết tiêm, phát ban, khó thở…" />
            </Form.Item>
            <Form.Item
              name="xuLy"
              label="Xử trí"
              rules={[{ required: mucDo === 'NANG', message: 'Ghi cách xử trí phản ứng nặng' }]}
            >
              <Input.TextArea rows={2} />
            </Form.Item>
          </>
        )}
        <Form.Item name="ketLuan" label="Kết luận" rules={[{ required: true, message: 'Chọn kết luận' }]}>
          <Select options={toOptions(KET_LUAN_THEO_DOI)} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
