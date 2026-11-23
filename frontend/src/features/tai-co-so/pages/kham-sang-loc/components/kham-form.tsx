import {
  Alert,
  Button,
  Card,
  Checkbox,
  Col,
  Flex,
  Form,
  Input,
  InputNumber,
  Radio,
  Row,
  Select,
  Typography,
} from 'antd'
import { KET_LUAN_KHAM, toOptions } from '@/constants/status'
import { NHIET_DO_SOT, QUYET_DINH_KHAM } from '@/features/tai-co-so/constants'
import { useKhamMutation } from '@/features/tai-co-so/pages/kham-sang-loc/hooks/use-kham-sang-loc'
import type { KhamSangLocRequest, PhieuKham } from '@/features/tai-co-so/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'
import { formatNgay } from '@/utils/format'

type FormValues = Omit<KhamSangLocRequest, 'chiDinh'> & { chiDinh: Record<string, string> }

interface Props {
  data: PhieuKham
  onDone: () => void
}

/** Phiếu khám sàng lọc: dấu hiệu sinh tồn, chỉ định từng mũi (kèm kết quả Rule Engine), kết luận và cam kết. */
export function KhamForm({ data, onDone }: Props) {
  const [form] = Form.useForm<FormValues>()
  const kham = useKhamMutation(onDone)
  const nhietDo = Form.useWatch('nhietDo', form)
  const chiDinh = Form.useWatch('chiDinh', form)
  const ketLuan = Form.useWatch('ketLuan', form)

  const choChiDinh = data.phieu.chiTiet.filter((c) => c.trangThai === 'CHO_TIEM')
  const kiemTra = Object.fromEntries(data.kiemTra.map((k) => [k.maChiTiet, k]))
  const coMuiDuocTiem = Object.values(chiDinh ?? {}).includes('DUOC_CHI_DINH')
  const sot = (nhietDo ?? 0) >= NHIET_DO_SOT

  const initialValues: Partial<FormValues> = {
    ketLuan: data.kiemTra.some((k) => k.ketQua.duocTiem) ? 'DU_DIEU_KIEN' : 'TAM_HOAN',
    camKetTiem: false,
    boQuaCanhBaoSot: false,
    chiDinh: Object.fromEntries(
      choChiDinh.map((c) => [c.maChiTiet, kiemTra[c.maChiTiet]?.ketQua.duocTiem ? 'DUOC_CHI_DINH' : 'TAM_HOAN']),
    ),
  }

  // Kết luận không đủ điều kiện thì không mũi nào được chỉ định tiêm
  const onValuesChange = (changed: Partial<FormValues>, all: FormValues) => {
    if (!changed.ketLuan || changed.ketLuan === 'DU_DIEU_KIEN') return
    const thay = changed.ketLuan === 'CHONG_CHI_DINH' ? 'CHONG_CHI_DINH' : 'TAM_HOAN'
    form.setFieldValue(
      'chiDinh',
      Object.fromEntries(Object.entries(all.chiDinh ?? {}).map(([ma, v]) => [ma, v === 'DUOC_CHI_DINH' ? thay : v])),
    )
  }

  const onFinish = (v: FormValues) => {
    const request: KhamSangLocRequest = {
      ...v,
      boQuaCanhBaoSot: sot && coMuiDuocTiem && !!v.boQuaCanhBaoSot,
      chiDinh: Object.entries(v.chiDinh).map(([maChiTiet, trangThai]) => ({ maChiTiet, trangThai })),
    }
    kham.mutate({ maPhieu: data.phieu.maPhieu, data: request }, { onError: (e) => applyFormErrors(form, e) })
  }

  return (
    <Form
      form={form}
      layout="vertical"
      initialValues={initialValues}
      onValuesChange={onValuesChange}
      onFinish={onFinish}
    >
      <Row gutter={12}>
        <Col xs={12} md={6}>
          <Form.Item name="nhietDo" label="Nhiệt độ (°C)" rules={[{ required: true, message: 'Nhập nhiệt độ' }]}>
            <InputNumber min={34} max={43} step={0.1} style={{ width: '100%' }} />
          </Form.Item>
        </Col>
        <Col xs={12} md={6}>
          <Form.Item name="canNang" label="Cân nặng (kg)">
            <InputNumber min={0.5} max={300} step={0.1} style={{ width: '100%' }} />
          </Form.Item>
        </Col>
        <Col xs={12} md={6}>
          <Form.Item
            name="huyetAp"
            label="Huyết áp"
            rules={[{ pattern: /^\d{2,3}\/\d{2,3}$/, message: 'Dạng 120/80' }]}
          >
            <Input placeholder="120/80" />
          </Form.Item>
        </Col>
        <Col xs={12} md={6}>
          <Form.Item name="nhipTim" label="Nhịp tim (lần/phút)">
            <InputNumber min={30} max={250} style={{ width: '100%' }} />
          </Form.Item>
        </Col>
      </Row>

      <Typography.Title level={5}>Chỉ định từng mũi</Typography.Title>
      <Flex vertical gap={8} style={{ marginBottom: 16 }}>
        {choChiDinh.map((c) => {
          const kt = kiemTra[c.maChiTiet]
          return (
            <Card key={c.maChiTiet} size="small" title={`${c.tenVaccine} – mũi ${c.muiThu}`}>
              {kt && (
                <Alert
                  type={kt.ketQua.duocTiem ? 'success' : 'warning'}
                  showIcon
                  style={{ marginBottom: 8 }}
                  title={
                    kt.ketQua.duocTiem
                      ? `Rule Engine: đủ điều kiện tiêm mũi ${kt.ketQua.muiThu}`
                      : 'Rule Engine: chưa đủ điều kiện'
                  }
                  description={
                    kt.ketQua.duocTiem
                      ? undefined
                      : [
                          ...kt.ketQua.lyDo,
                          kt.ketQua.ngaySomNhat ? `Sớm nhất: ${formatNgay(kt.ketQua.ngaySomNhat)}.` : '',
                        ]
                          .filter(Boolean)
                          .join(' ')
                  }
                />
              )}
              {kt?.chongChiDinhVaccine && (
                <Typography.Paragraph type="danger" style={{ marginBottom: 8 }}>
                  Chống chỉ định: {kt.chongChiDinhVaccine}
                </Typography.Paragraph>
              )}
              <Form.Item name={['chiDinh', c.maChiTiet]} noStyle>
                <Radio.Group
                  optionType="button"
                  options={toOptions(QUYET_DINH_KHAM).map((o) => ({
                    ...o,
                    disabled: o.value === 'DUOC_CHI_DINH' && (ketLuan !== 'DU_DIEU_KIEN' || !kt?.ketQua.duocTiem),
                  }))}
                />
              </Form.Item>
            </Card>
          )
        })}
      </Flex>

      {sot && coMuiDuocTiem && (
        <Alert
          type="error"
          showIcon
          style={{ marginBottom: 12 }}
          title={`Thân nhiệt từ ${NHIET_DO_SOT} °C – nên tạm hoãn tiêm`}
          description={
            <>
              <Form.Item name="boQuaCanhBaoSot" valuePropName="checked" style={{ margin: '8px 0' }}>
                <Checkbox>Vẫn chỉ định tiêm (ghi rõ lý do)</Checkbox>
              </Form.Item>
              <Form.Item name="lyDoBoQuaCanhBaoSot" style={{ margin: 0 }}>
                <Input placeholder="Ví dụ: đo lại sau nghỉ ngơi 37,2 °C" maxLength={500} />
              </Form.Item>
            </>
          }
        />
      )}

      <Form.Item name="ketQuaKham" label="Kết quả khám">
        <Input.TextArea rows={3} placeholder="Tim phổi, tình trạng toàn thân, tiền sử phản ứng sau tiêm…" />
      </Form.Item>
      <Row gutter={12}>
        <Col xs={24} md={12}>
          <Form.Item name="ketLuan" label="Kết luận" rules={[{ required: true, message: 'Chọn kết luận' }]}>
            <Select options={toOptions(KET_LUAN_KHAM)} />
          </Form.Item>
        </Col>
        <Col xs={24} md={12}>
          <Form.Item name="camKetTiem" label="Cam kết" valuePropName="checked">
            <Checkbox>Người được tiêm / người giám hộ đã đồng ý tiêm</Checkbox>
          </Form.Item>
        </Col>
      </Row>
      <Button type="primary" htmlType="submit" loading={kham.isPending} block>
        Lưu kết quả khám
      </Button>
    </Form>
  )
}
