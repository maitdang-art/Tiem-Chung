import { DeleteOutlined, PlusOutlined } from '@ant-design/icons'
import { Alert, Button, Col, DatePicker, Flex, Form, Input, InputNumber, Modal, Row, Select, TimePicker } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect } from 'react'
import { PhuongXaSelect } from '@/features/danh-muc/components/phuong-xa-select'
import { useXacNhanCanhBao } from '@/hooks/use-xac-nhan-canh-bao'
import { useVaccineTcmr } from '@/features/tcmr/pages/quan-tri-chuong-trinh/hooks/use-lich-tcmr'
import { useCoSoLuaChon, useDotTiemMutations } from '@/features/tcmr/pages/quan-tri-dot-tiem/hooks/use-dot-tiem-admin'
import type { DotTiem, LuuDotTiemRequest } from '@/features/tcmr/types/tcmr'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

/** Trạm y tế phường/xã (mã TYT-…): đợt chỉ mời trẻ thuộc phường/xã của trạm. */
const laTramYTe = (maCoSo?: string) => !!maCoSo?.startsWith('TYT-')

type FormValues = Omit<LuuDotTiemRequest, 'ngayBatDau' | 'ngayKetThuc' | 'gioBatDau' | 'gioKetThuc'> & {
  ngay: [Dayjs, Dayjs]
  gio: [Dayjs, Dayjs]
}

interface Props {
  open: boolean
  /** null = tạo mới */
  dot: DotTiem | null
  onClose: () => void
}

const toTimeOnly = (d: Dayjs) => d.format('HH:mm:00')

export function DotTiemFormModal({ open, dot, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const coSo = useCoSoLuaChon()
  const vaccine = useVaccineTcmr()
  const { create, update } = useDotTiemMutations()
  const xacNhanCanhBao = useXacNhanCanhBao()
  const maCoSo = Form.useWatch('maCoSo', form)
  const coSoChon = coSo.data?.find((c) => c.maCoSo === maCoSo)

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (dot)
      form.setFieldsValue({
        ...dot,
        ngay: [dayjs(dot.ngayBatDau), dayjs(dot.ngayKetThuc)],
        gio: [dayjs(dot.gioBatDau, 'HH:mm:ss'), dayjs(dot.gioKetThuc, 'HH:mm:ss')],
        vaccine: dot.vaccine.map((v) => ({ maVaccine: v.maVaccine, soLuongCap: v.soLuongCap })),
        phamVi: dot.phamVi.map((p) => p.maPhuongXa),
      })
  }, [open, dot, form])

  const onFinish = ({ ngay, gio, ...v }: FormValues) => {
    const data: LuuDotTiemRequest = {
      ...v,
      ngayBatDau: toDateOnly(ngay[0]),
      ngayKetThuc: toDateOnly(ngay[1]),
      gioBatDau: toTimeOnly(gio[0]),
      gioKetThuc: toTimeOnly(gio[1]),
      phamVi: laTramYTe(v.maCoSo) ? [] : (v.phamVi ?? []),
    }
    gui(data)
  }

  const gui = (data: LuuDotTiemRequest) => {
    const callbacks = {
      onSuccess: onClose,
      onError: (e: unknown) => {
        if (!xacNhanCanhBao(e, () => gui({ ...data, boQuaCanhBao: true }))) applyFormErrors(form, e)
      },
    }
    if (dot) update.mutate({ id: dot.maDot, data }, callbacks)
    else create.mutate(data, callbacks)
  }

  return (
    <Modal
      open={open}
      title={dot ? 'Cập nhật đợt tiêm' : 'Tạo đợt tiêm chủng mở rộng'}
      okText="Lưu"
      width={760}
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={create.isPending || update.isPending}
      destroyOnHidden
    >
      <Form
        form={form}
        layout="vertical"
        onFinish={onFinish}
        initialValues={{
          doTuoiTuThang: 0,
          doTuoiDenThang: 72,
          soLuongToiDa: 80,
          gio: [dayjs('07:30', 'HH:mm'), dayjs('11:00', 'HH:mm')],
          vaccine: [{ soLuongCap: 100 }],
        }}
      >
        <Form.Item name="tenDot" label="Tên đợt" rules={[{ required: true, message: 'Nhập tên đợt tiêm' }]}>
          <Input placeholder="VD: Tiêm chủng mở rộng tháng 11/2026 – Trạm Y tế phường Thanh Khê" />
        </Form.Item>
        <Form.Item name="maCoSo" label="Cơ sở tổ chức" rules={[{ required: true, message: 'Chọn cơ sở y tế' }]}>
          <Select
            loading={coSo.isLoading}
            showSearch={{ optionFilterProp: 'label' }}
            options={coSo.data?.map((c) => ({ value: c.maCoSo, label: `${c.tenCoSo} – ${c.tenPhuongXa}` }))}
          />
        </Form.Item>
        {laTramYTe(maCoSo) ? (
          <Alert
            type="info"
            showIcon
            style={{ marginBottom: 16 }}
            title={`Phạm vi mời tiêm: ${coSoChon?.tenPhuongXa ?? 'phường/xã của trạm'}`}
            description="Tiêm chủng mở rộng quản lý theo địa bàn: đợt của trạm y tế chỉ mời trẻ thường trú tại phường/xã của trạm. Người ngoài địa bàn vẫn có thể tự đăng ký."
          />
        ) : (
          <Form.Item
            name="phamVi"
            label="Phạm vi địa bàn mời tiêm"
            extra="Để trống = mời trên toàn thành phố (ví dụ chiến dịch tiêm bổ sung)."
          >
            <PhuongXaSelect mode="multiple" placeholder="Toàn thành phố" maxTagCount="responsive" />
          </Form.Item>
        )}
        <Row gutter={16}>
          <Col xs={24} md={12}>
            <Form.Item name="ngay" label="Ngày tổ chức" rules={[{ required: true, message: 'Chọn ngày tổ chức' }]}>
              <DatePicker.RangePicker
                format="DD/MM/YYYY"
                style={{ width: '100%' }}
                disabledDate={(d) => d.isBefore(dayjs(), 'day')}
              />
            </Form.Item>
          </Col>
          <Col xs={24} md={12}>
            <Form.Item name="gio" label="Giờ tiêm" rules={[{ required: true, message: 'Chọn giờ tiêm' }]}>
              <TimePicker.RangePicker format="HH:mm" minuteStep={15} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          <Col xs={12} md={8}>
            <Form.Item name="doTuoiTuThang" label="Tuổi từ (tháng)">
              <InputNumber min={0} max={1200} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          <Col xs={12} md={8}>
            <Form.Item name="doTuoiDenThang" label="Tuổi đến (tháng)">
              <InputNumber min={0} max={1200} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
          <Col xs={24} md={8}>
            <Form.Item
              name="soLuongToiDa"
              label="Số người tối đa"
              rules={[{ required: true, message: 'Nhập số lượng' }]}
            >
              <InputNumber min={1} style={{ width: '100%' }} />
            </Form.Item>
          </Col>
        </Row>
        <Form.Item label="Vắc xin trong đợt" required>
          <Form.List
            name="vaccine"
            rules={[
              {
                validator: async (_, v) =>
                  v?.length ? undefined : Promise.reject(new Error('Chọn ít nhất một vắc xin')),
              },
            ]}
          >
            {(fields, { add, remove }, { errors }) => (
              <Flex vertical gap={8}>
                {fields.map(({ key, name }) => (
                  <Flex key={key} gap={8} align="flex-start">
                    <Form.Item
                      name={[name, 'maVaccine']}
                      rules={[{ required: true, message: 'Chọn vắc xin' }]}
                      style={{ flex: 1, margin: 0 }}
                    >
                      <Select
                        placeholder="Vắc xin TCMR"
                        loading={vaccine.isLoading}
                        options={vaccine.data?.map((v) => ({ value: v.maVaccine, label: v.tenVaccine }))}
                      />
                    </Form.Item>
                    <Form.Item
                      name={[name, 'soLuongCap']}
                      rules={[{ required: true, message: 'Nhập số liều' }]}
                      style={{ margin: 0 }}
                    >
                      <InputNumber min={1} placeholder="Số liều cấp" style={{ width: 140 }} suffix="liều" />
                    </Form.Item>
                    <Button type="text" danger icon={<DeleteOutlined />} onClick={() => remove(name)} />
                  </Flex>
                ))}
                <Button type="dashed" icon={<PlusOutlined />} onClick={() => add({ soLuongCap: 100 })}>
                  Thêm vắc xin
                </Button>
                <Form.ErrorList errors={errors} />
              </Flex>
            )}
          </Form.List>
        </Form.Item>
      </Form>
    </Modal>
  )
}
