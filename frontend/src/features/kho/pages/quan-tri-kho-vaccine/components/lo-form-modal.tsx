import { useQuery } from '@tanstack/react-query'
import {
  Alert,
  Col,
  DatePicker,
  Descriptions,
  Form,
  Input,
  InputNumber,
  Modal,
  Row,
  Select,
  Typography,
  type FormInstance,
} from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useEffect, useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { DON_VI_TINH, NGUON_CAP, toOptions } from '@/constants/status'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import { VACCINE_KEYS, useVaccineOptions } from '@/features/danh-muc/hooks/use-vaccine'
import { KHO_KEYS, useKhoMutations } from '@/features/kho/pages/quan-tri-kho-vaccine/hooks/use-kho-mutations'
import quanTriKhoService from '@/features/kho/api/quan-tri-kho-service'
import vaccineService from '@/features/danh-muc/api/vaccine-service'
import type { LoVaccine } from '@/features/kho/types/kho-vaccine'
import { applyFormErrors } from '@/utils/error'
import { toDateOnly } from '@/utils/format'

interface FormValues {
  maVaccine: string
  maCoSo: string
  soLo: string
  ngaySanXuat?: Dayjs | null
  hanSuDung: Dayjs
  ngayNhap?: Dayjs | null
  donViTinh: string
  soLieuMoiDonVi: number
  soDonVi: number
}

interface Props {
  open: boolean
  /** null = nhập lô mới; có lô = chỉ sửa các ngày */
  lo: LoVaccine | null
  onClose: () => void
}

const ngay = (v?: Dayjs | null) => (v ? toDateOnly(v) : null)

export function LoFormModal({ open, lo, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const { nhapLo, update } = useKhoMutations()

  useEffect(() => {
    if (!open) return
    form.resetFields()
    if (lo)
      form.setFieldsValue({
        ngaySanXuat: lo.ngaySanXuat ? dayjs(lo.ngaySanXuat) : null,
        hanSuDung: dayjs(lo.hanSuDung),
        ngayNhap: dayjs(lo.ngayNhap),
      })
  }, [open, lo, form])

  const onFinishSua = (v: FormValues) =>
    update.mutate(
      {
        id: lo!.maLo,
        data: {
          ngaySanXuat: ngay(v.ngaySanXuat),
          hanSuDung: toDateOnly(v.hanSuDung),
          ngayNhap: toDateOnly(v.ngayNhap ?? dayjs()),
        },
      },
      { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) },
    )

  return (
    <Modal
      open={open}
      title={lo ? `Cập nhật lô ${lo.soLo}` : 'Nhập lô vaccine'}
      okText="Lưu"
      onOk={() => form.submit()}
      onCancel={onClose}
      confirmLoading={nhapLo.isPending || update.isPending}
      destroyOnHidden
      width={680}
    >
      {lo ? (
        <>
          <Descriptions
            size="small"
            column={1}
            style={{ marginBottom: 16 }}
            items={[
              { label: 'Vaccine', children: lo.tenVaccine },
              { label: 'Cơ sở', children: lo.tenCoSo },
              { label: 'Quy cách', children: lo.quyCach },
              { label: 'Tồn / nhập', children: `${lo.soLuongTon} / ${lo.soLuongNhap} liều` },
            ]}
          />
          <Typography.Paragraph type="secondary">
            Sau khi nhập chỉ sửa được các ngày (khi gõ nhầm). Liều hỏng / vỡ / hết hạn dùng chức năng "Báo hủy liều".
          </Typography.Paragraph>
          <Form form={form} layout="vertical" onFinish={onFinishSua}>
            <CacNgay />
          </Form>
        </>
      ) : (
        <NhapLoForm form={form} onClose={onClose} />
      )}
    </Modal>
  )
}

/** NSX / HSD / Ngày nhập – dùng chung cho nhập mới và sửa. */
function CacNgay({ khoaNgay = false }: { khoaNgay?: boolean }) {
  return (
    <Row gutter={16}>
      <Col xs={24} md={8}>
        <Form.Item name="ngaySanXuat" label="Ngày sản xuất">
          <DatePicker
            format="DD/MM/YYYY"
            style={{ width: '100%' }}
            disabled={khoaNgay}
            disabledDate={(d) => d.isAfter(dayjs())}
          />
        </Form.Item>
      </Col>
      <Col xs={24} md={8}>
        <Form.Item name="hanSuDung" label="Hạn sử dụng" rules={[{ required: true, message: 'Chọn hạn sử dụng' }]}>
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabled={khoaNgay} />
        </Form.Item>
      </Col>
      <Col xs={24} md={8}>
        <Form.Item name="ngayNhap" label="Ngày nhập" rules={[{ required: true, message: 'Chọn ngày nhập' }]}>
          <DatePicker format="DD/MM/YYYY" style={{ width: '100%' }} disabledDate={(d) => d.isAfter(dayjs())} />
        </Form.Item>
      </Col>
    </Row>
  )
}

function NhapLoForm({ form, onClose }: { form: FormInstance<FormValues>; onClose: () => void }) {
  const { nhapLo } = useKhoMutations()
  const vaccine = useVaccineOptions()
  const coSo = useCoSoQuanTri()

  const maVaccine = Form.useWatch('maVaccine', form)
  const maCoSo = Form.useWatch('maCoSo', form)
  const soLo = Form.useWatch('soLo', form)
  const donViTinh = Form.useWatch('donViTinh', form)
  const soLieuMoiDonVi = Form.useWatch('soLieuMoiDonVi', form)
  const soDonVi = Form.useWatch('soDonVi', form)

  // Tra cứu số lô sau khi ngừng gõ một chút
  const [soLoTraCuu, setSoLoTraCuu] = useState('')
  useEffect(() => {
    const t = setTimeout(() => setSoLoTraCuu(soLo?.trim() ?? ''), 400)
    return () => clearTimeout(t)
  }, [soLo])

  const chiTietVaccine = useQuery({
    queryKey: VACCINE_KEYS.quanTriDetail(maVaccine ?? ''),
    queryFn: async () => (await vaccineService.adminGetById(maVaccine)).data,
    enabled: !!maVaccine,
  })
  const traCuu = useQuery({
    queryKey: [...KHO_KEYS.all, 'so-lo', maVaccine, soLoTraCuu, maCoSo ?? ''],
    queryFn: async () => (await quanTriKhoService.traCuuSoLo({ maVaccine, soLo: soLoTraCuu, maCoSo })).data,
    enabled: !!maVaccine && !!soLoTraCuu,
  })
  const loDaCo = maVaccine && soLoTraCuu ? traCuu.data : null
  const v = chiTietVaccine.data

  // Số lô đã có trong hệ thống: điền sẵn & khóa NSX/HSD, quy cách; chưa có: lấy quy cách mặc định của vaccine
  useEffect(() => {
    if (loDaCo)
      form.setFieldsValue({
        ngaySanXuat: loDaCo.ngaySanXuat ? dayjs(loDaCo.ngaySanXuat) : null,
        hanSuDung: dayjs(loDaCo.hanSuDung),
        donViTinh: loDaCo.donViTinh,
        soLieuMoiDonVi: loDaCo.soLieuMoiDonVi,
      })
    else if (v) form.setFieldsValue({ donViTinh: v.donViTinh, soLieuMoiDonVi: v.soLieuMoiDonVi })
  }, [loDaCo, v, form])

  const congDon = !!loDaCo?.maLoTaiCoSo
  const tenDonVi = donViTinh ? (DON_VI_TINH[donViTinh]?.label ?? donViTinh).toLowerCase() : 'đơn vị'
  const tongLieu = (soDonVi ?? 0) * (soLieuMoiDonVi ?? 0)

  const onFinish = (f: FormValues) =>
    nhapLo.mutate(
      {
        maVaccine: f.maVaccine,
        maCoSo: f.maCoSo,
        soLo: f.soLo.trim(),
        ngaySanXuat: ngay(f.ngaySanXuat),
        hanSuDung: toDateOnly(f.hanSuDung),
        ngayNhap: ngay(f.ngayNhap),
        soDonVi: f.soDonVi,
        donViTinh: f.donViTinh,
        soLieuMoiDonVi: f.soLieuMoiDonVi,
        congDon,
      },
      { onSuccess: onClose, onError: (e: unknown) => applyFormErrors(form, e) },
    )

  return (
    <Form form={form} layout="vertical" onFinish={onFinish} initialValues={{ ngayNhap: dayjs(), soDonVi: 1 }}>
      <Row gutter={16}>
        <Col span={24}>
          <Form.Item
            name="maVaccine"
            label="Vaccine"
            rules={[{ required: true, message: 'Chọn vaccine' }]}
            extra={
              v && (
                <>
                  Nguồn cấp: <StatusTag map={NGUON_CAP} value={v.loaiChuongTrinh === 'TCMR' ? 'NHA_NUOC_CAP' : 'MUA'} />{' '}
                  (theo chương trình của vaccine)
                </>
              )
            }
          >
            <Select showSearch={{ optionFilterProp: 'label' }} options={vaccine.data} loading={vaccine.isLoading} />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item name="maCoSo" label="Cơ sở nhập kho" rules={[{ required: true, message: 'Chọn cơ sở' }]}>
            <Select options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))} loading={coSo.isLoading} />
          </Form.Item>
        </Col>
        <Col span={24}>
          <Form.Item
            name="soLo"
            label="Số lô"
            rules={[{ required: true, whitespace: true, message: 'Nhập số lô' }, { max: 50 }]}
            extra={
              loDaCo && !congDon
                ? 'Số lô đã có trong hệ thống – ngày sản xuất, hạn dùng và quy cách được lấy theo lô đó.'
                : undefined
            }
          >
            <Input maxLength={50} />
          </Form.Item>
        </Col>
      </Row>
      {congDon && (
        <Alert
          type="info"
          showIcon
          style={{ marginBottom: 16 }}
          title={`Lô này đã có tại cơ sở (còn ${loDaCo?.soLuongTonTaiCoSo ?? 0} liều) – số lượng sẽ được cộng thêm`}
        />
      )}
      <CacNgay khoaNgay={!!loDaCo} />
      <Row gutter={16}>
        <Col xs={24} md={8}>
          <Form.Item name="donViTinh" label="Đơn vị tính" rules={[{ required: true, message: 'Chọn đơn vị tính' }]}>
            <Select options={toOptions(DON_VI_TINH)} disabled={!!loDaCo} />
          </Form.Item>
        </Col>
        <Col xs={24} md={8}>
          <Form.Item
            name="soLieuMoiDonVi"
            label="Số liều mỗi đơn vị"
            rules={[{ required: true, message: 'Nhập số liều' }]}
          >
            <InputNumber min={1} max={100} precision={0} style={{ width: '100%' }} disabled={!!loDaCo} />
          </Form.Item>
        </Col>
        <Col xs={24} md={8}>
          <Form.Item name="soDonVi" label="Số lượng (đơn vị)" rules={[{ required: true, message: 'Nhập số lượng' }]}>
            <InputNumber min={1} max={100_000} precision={0} style={{ width: '100%' }} />
          </Form.Item>
        </Col>
      </Row>
      {tongLieu > 0 && (
        <Typography.Text strong>
          {soDonVi} {tenDonVi} × {soLieuMoiDonVi} liều = {tongLieu.toLocaleString('vi-VN')} liều
          {congDon &&
            loDaCo?.soLuongTonTaiCoSo != null &&
            ` (tồn sau nhập: ${(loDaCo.soLuongTonTaiCoSo + tongLieu).toLocaleString('vi-VN')} liều)`}
        </Typography.Text>
      )}
    </Form>
  )
}
