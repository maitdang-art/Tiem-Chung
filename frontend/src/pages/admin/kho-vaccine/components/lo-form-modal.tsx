import { Col, DatePicker, Form, Input, InputNumber, Modal, Row, Select } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect } from 'react'
import { NGUON_CAP, toOptions } from '@/constants/status'
import { useCoSoQuanTri } from '@/hooks/use-danh-muc'
import { useVaccineOptions } from '@/hooks/use-vaccine'
import { useKhoMutations } from '@/pages/admin/kho-vaccine/hooks/use-kho-mutations'
import type { LoVaccine } from '@/types/kho-vaccine'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

interface FormValues {
  maVaccine: string
  maCoSo: string
  soLo: string
  ngaySanXuat?: Dayjs | null
  hanSuDung: Dayjs
  ngayNhap?: Dayjs | null
  nguonCap: string
  soLuongNhap: number
  soLuongTon: number
  quyCachDongGoi?: string | null
  soLieuMoiLo: number
}

interface Props {
  open: boolean
  /** null = nhập lô mới */
  lo: LoVaccine | null
  onClose: () => void
}

const ngay = (v?: Dayjs | null) => (v ? toDateOnly(v) : null)

export function LoFormModal({ open, lo, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { nhapLo, update } = useKhoMutations()
  const vaccine = useVaccineOptions()
  const coSo = useCoSoQuanTri()

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (lo)
      form.setFieldsValue({
        ...lo,
        ngaySanXuat: lo.ngaySanXuat ? dayjs(lo.ngaySanXuat) : null,
        hanSuDung: dayjs(lo.hanSuDung),
        ngayNhap: dayjs(lo.ngayNhap),
      })
  }, [open, lo, form])

  const onFinish = (v: FormValues) => {
    const callbacks = { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) }
    const chung = {
      soLo: v.soLo,
      ngaySanXuat: ngay(v.ngaySanXuat),
      hanSuDung: toDateOnly(v.hanSuDung),
      nguonCap: v.nguonCap,
      soLuongNhap: v.soLuongNhap,
      quyCachDongGoi: v.quyCachDongGoi,
      soLieuMoiLo: v.soLieuMoiLo,
    }
    if (lo) update.mutate({ id: lo.maLo, data: { ...chung, soLuongTon: v.soLuongTon } }, callbacks)
    else nhapLo.mutate({ ...chung, maVaccine: v.maVaccine, maCoSo: v.maCoSo, ngayNhap: ngay(v.ngayNhap) }, callbacks)
  }

  return (
    <Modal
      open={open}
      title={lo ? `Cập nhật lô ${lo.soLo}` : 'Nhập lô vaccine'}
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={nhapLo.isPending || update.isPending}
      destroyOnHidden
      width={640}
    >
      <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ nguonCap: 'MUA', soLieuMoiLo: 1, ngayNhap: dayjs() }}>
        <Row gutter={16}>
          <Col span={24}>
            <Form.Item name="maVaccine" label="Vaccine" rules={[{ required: true, message: 'Chọn vaccine' }]}>
              <Select showSearch={{ optionFilterProp: 'label' }} options={vaccine.data} loading={vaccine.isLoading} disabled={!!lo} />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="maCoSo" label="Cơ sở nhập kho" rules={[{ required: true, message: 'Chọn cơ sở' }]}>
              <Select
                options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
                loading={coSo.isLoading}
                disabled={!!lo}
              />
            </Form.Item>
          </Col>
          <Col xs={24} md={12}>
            <Form.Item name="soLo" label="Số lô" rules={[{ required: true, message: 'Nhập số lô' }]}>
              <Input />
            </Form.Item>
          </Col>
          <Col xs={24} md={12}>
            <Form.Item name="nguonCap" label="Nguồn cấp" rules={[{ required: true }]}>
              <Select options={toOptions(NGUON_CAP)} />
            </Form.Item>
          </Col>
          <Col xs={24} md={8}>
            <Form.Item name="ngaySanXuat" label="Ngày sản xuất">
              <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabledDate={(d) => d.isAfter(dayjs())} />
            </Form.Item>
          </Col>
          <Col xs={24} md={8}>
            <Form.Item name="hanSuDung" label="Hạn sử dụng" rules={[{ required: true, message: 'Chọn hạn sử dụng' }]}>
              <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          <Col xs={24} md={8}>
            <Form.Item name="ngayNhap" label="Ngày nhập">
              <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabled={!!lo} disabledDate={(d) => d.isAfter(dayjs())} />
            </Form.Item>
          </Col>
          <Col xs={24} md={lo ? 8 : 12}>
            <Form.Item name="soLuongNhap" label="Số lượng nhập (liều)" rules={[{ required: true, message: 'Nhập số lượng' }]}>
              <InputNumber min={1} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          {lo && (
            <Col xs={24} md={8}>
              <Form.Item name="soLuongTon" label="Tồn thực tế" tooltip="Điều chỉnh sau kiểm kê" rules={[{ required: true }]}>
                <InputNumber min={0} style={{ width: '100%' }} />
              </Form.Item>
            </Col>
          )}
          <Col xs={24} md={lo ? 8 : 12}>
            <Form.Item name="soLieuMoiLo" label="Số liều mỗi lọ" rules={[{ required: true }]}>
              <InputNumber min={1} max={100} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          <Col span={24}>
            <Form.Item name="quyCachDongGoi" label="Quy cách đóng gói">
              <Input placeholder="Bơm tiêm nạp sẵn 1 liều" />
            </Form.Item>
          </Col>
        </Row>
      </Form>
    </Modal>
  )
}
