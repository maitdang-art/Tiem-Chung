import { Form, Input, InputNumber, Modal, Select, Switch } from 'antd'
import { useEffect } from 'react'
import { useXacNhanCanhBao } from '@/hooks/use-xac-nhan-canh-bao'
import { useLichTcmrMutations, useVaccineTcmr } from '@/features/tcmr/pages/quan-tri-chuong-trinh/hooks/use-lich-tcmr'
import type { LichTcmr, LuuLichTcmrRequest } from '@/features/tcmr/types/tcmr'
import { applyFormErrors } from '@/utils/error'

interface Props {
  open: boolean
  /** null = thêm mới */
  lich: LichTcmr | null
  onClose: () => void
}

export function LichTcmrFormModal({ open, lich, onClose }: Props) {
  const [form] = Form.useForm<LuuLichTcmrRequest>()
  const { data: vaccine, isLoading } = useVaccineTcmr()
  const { create, update } = useLichTcmrMutations()
  const xacNhanCanhBao = useXacNhanCanhBao()

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (lich) form.setFieldsValue(lich)
  }, [open, lich, form])

  const gui = (data: LuuLichTcmrRequest) => {
    const callbacks = {
      onSuccess: onClose,
      onError: (e: unknown) => {
        if (!xacNhanCanhBao(e, () => gui({ ...data, boQuaCanhBao: true }))) applyFormErrors(form, e)
      },
    }
    if (lich) update.mutate({ id: lich.maLichCt, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  const onFinish = (data: LuuLichTcmrRequest) => gui(data)

  return (
    <Modal
      open={open}
      title={lich ? 'Sửa mũi trong lịch TCMR' : 'Thêm mũi vào lịch TCMR'}
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={create.isPending || update.isPending}
      destroyOnHidden
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={{ muiThu: 1, doTuoiThang: 0, batBuoc: true }}
      >
        <Form.Item name="maVaccine" label="Vắc xin" rules={[{ required: true, message: 'Chọn vắc xin' }]}>
          <Select
            loading={isLoading}
            showSearch={{ optionFilterProp: 'label' }}
            options={vaccine?.map((v) => ({ value: v.maVaccine, label: v.tenVaccine }))}
          />
        </Form.Item>
        <Form.Item name="muiThu" label="Mũi thứ" rules={[{ required: true, message: 'Nhập mũi thứ' }]}>
          <InputNumber min={1} max={10} style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item name="doTuoiThang" label="Tháng tuổi tiêm" rules={[{ required: true, message: 'Nhập tháng tuổi' }]}>
          <InputNumber min={0} max={1200} style={{ width: '100%' }} suffix="tháng" />
        </Form.Item>
        <Form.Item name="batBuoc" label="Bắt buộc" valuePropName="checked">
          <Switch />
        </Form.Item>
        <Form.Item name="ghiChu" label="Ghi chú">
          <Input.TextArea rows={2} />
        </Form.Item>
      </Form>
    </Modal>
  )
}
