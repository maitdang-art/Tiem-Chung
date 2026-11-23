import { CheckCircleOutlined, SearchOutlined, UserAddOutlined } from '@ant-design/icons'
import { useQuery } from '@tanstack/react-query'
import {
  Alert,
  Button,
  Card,
  Col,
  DatePicker,
  Descriptions,
  Drawer,
  Flex,
  Form,
  Input,
  Radio,
  Result,
  Row,
  Select,
  Steps,
  Table,
  Tabs,
  Tag,
  Typography,
  type TableColumnsType,
} from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { PhuongXaSelect } from '@/features/danh-muc/components/phuong-xa-select'
import { GIOI_TINH, LOAI_CHUONG_TRINH } from '@/constants/status'
import { useVaccineSearch } from '@/features/danh-muc/hooks/use-vaccine'
import { useKhungGioHomNay, useTiepNhanMutations } from '@/features/tai-co-so/pages/tiep-nhan/hooks/use-tiep-nhan'
import traCuuHoSoService from '@/features/ho-so/api/tra-cuu-ho-so-service'
import type { DangKyTaiQuayResponse, HoSoTraCuu, TaoHoSoTaiQuayRequest } from '@/features/tai-co-so/types/tai-co-so'
import { applyFormErrors } from '@/utils/error'
import { formatGio, formatNgay, formatTien, formatTuoi, toDateOnly } from '@/utils/format'

/** Người tiêm đã chọn ở bước 1 (từ kết quả tra cứu hoặc hồ sơ vừa tạo). */
interface NguoiTiem {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  gioiTinh: string
  coTaiKhoan: boolean
}

type HoSoFormValues = Omit<TaoHoSoTaiQuayRequest, 'ngaySinh'> & { ngaySinh: Dayjs }

interface Props {
  open: boolean
  onClose: () => void
}

/** Lễ tân đăng ký tiêm cho khách đến trực tiếp: chọn/tạo hồ sơ → chọn vaccine (+ khung giờ) → phiếu vào thẳng hàng chờ khám. */
export function DangKyTaiQuayDrawer({ open, onClose }: Props) {
  const [buoc, setBuoc] = useState(0)
  const [nguoiTiem, setNguoiTiem] = useState<NguoiTiem | null>(null)
  const [ketQua, setKetQua] = useState<DangKyTaiQuayResponse | null>(null)

  const dong = () => {
    setBuoc(0)
    setNguoiTiem(null)
    setKetQua(null)
    onClose()
  }

  const chonNguoiTiem = (n: NguoiTiem) => {
    setNguoiTiem(n)
    setBuoc(1)
  }

  return (
    <Drawer open={open} onClose={dong} size="large" title="Đăng ký tiêm tại quầy" destroyOnHidden>
      <Steps
        current={buoc}
        size="small"
        style={{ marginBottom: 24 }}
        items={[{ title: 'Người tiêm' }, { title: 'Vaccine & khung giờ' }, { title: 'Hoàn tất' }]}
      />
      {buoc === 0 && <ChonNguoiTiem onChon={chonNguoiTiem} />}
      {buoc === 1 && nguoiTiem && (
        <ChonVaccine
          nguoiTiem={nguoiTiem}
          onQuayLai={() => setBuoc(0)}
          onXong={(kq) => {
            setKetQua(kq)
            setBuoc(2)
          }}
        />
      )}
      {buoc === 2 && ketQua && nguoiTiem && (
        <Result
          status="success"
          title={`Đã đăng ký phiếu ${ketQua.soDon}`}
          subTitle={`${nguoiTiem.hoTen} · Tổng tiền ${formatTien(ketQua.tongTien)}. Phiếu đã vào hàng chờ khám sàng lọc.`}
          extra={[
            <Button
              key="tiep"
              onClick={() => {
                setBuoc(0)
                setNguoiTiem(null)
                setKetQua(null)
              }}
            >
              Đăng ký khách khác
            </Button>,
            <Button key="dong" type="primary" onClick={dong}>
              Đóng
            </Button>,
          ]}
        >
          {ketQua.maLienKet && (
            <Alert
              type="warning"
              showIcon
              title={
                <>
                  Mã liên kết hồ sơ:{' '}
                  <Typography.Text strong copyable style={{ fontSize: 22, letterSpacing: 2 }}>
                    {ketQua.maLienKet}
                  </Typography.Text>
                </>
              }
              description="Đưa cho khách để sau này liên kết hồ sơ vào tài khoản khi đăng ký trên website."
            />
          )}
        </Result>
      )}
    </Drawer>
  )
}

const traCuuColumns = (onChon: (h: HoSoTraCuu) => void): TableColumnsType<HoSoTraCuu> => [
  {
    title: 'Người tiêm',
    key: 'hoTen',
    render: (_, h) => (
      <>
        <Typography.Text strong>{h.hoTen}</Typography.Text>
        <br />
        <Typography.Text type="secondary">
          {formatNgay(h.ngaySinh)} · {formatTuoi(h.tuoiThang)}
        </Typography.Text>
      </>
    ),
  },
  {
    title: 'Liên hệ',
    key: 'lienHe',
    render: (_, h) => (
      <>
        {[h.tenLienHe, h.sdtLienHe].filter(Boolean).join(' · ') || '—'}
        {!h.coTaiKhoan && (
          <>
            <br />
            <Tag color="orange">Chưa có tài khoản</Tag>
          </>
        )}
      </>
    ),
  },
  {
    key: 'chon',
    width: 80,
    render: (_, h) => (
      <Button size="small" type="primary" onClick={() => onChon(h)}>
        Chọn
      </Button>
    ),
  },
]

function ChonNguoiTiem({ onChon }: { onChon: (n: NguoiTiem) => void }) {
  const [tuKhoa, setTuKhoa] = useState('')
  const [form] = Form.useForm<HoSoFormValues>()
  const { taoHoSo } = useTiepNhanMutations()
  const { data, isFetching } = useQuery({
    queryKey: ['tra-cuu-ho-so', 'tai-quay', tuKhoa],
    queryFn: async () => (await traCuuHoSoService.timKiem({ filter: tuKhoa, currentPage: 1, perPage: 10 })).data,
    enabled: !!tuKhoa,
  })

  const onTaoHoSo = (v: HoSoFormValues) => {
    const data: TaoHoSoTaiQuayRequest = {
      ...v,
      ngaySinh: toDateOnly(v.ngaySinh),
      soDinhDanh: v.soDinhDanh?.trim() || null,
    }
    taoHoSo.mutate(data, {
      onSuccess: (res) =>
        onChon({
          maHoSo: res.data.maHoSo,
          hoTen: res.data.hoTen,
          ngaySinh: res.data.ngaySinh,
          gioiTinh: res.data.gioiTinh,
          coTaiKhoan: false,
        }),
      onError: (e) => applyFormErrors(form, e),
    })
  }

  return (
    <Tabs
      items={[
        {
          key: 'tim',
          label: (
            <>
              <SearchOutlined /> Tìm hồ sơ có sẵn
            </>
          ),
          children: (
            <>
              <Input.Search
                allowClear
                enterButton="Tìm"
                placeholder="Họ tên, số định danh, SĐT tài khoản hoặc SĐT liên hệ"
                style={{ marginBottom: 16 }}
                onSearch={(v) => setTuKhoa(v.trim())}
              />
              <Table
                rowKey="maHoSo"
                size="small"
                columns={traCuuColumns((h) =>
                  onChon({
                    maHoSo: h.maHoSo,
                    hoTen: h.hoTen,
                    ngaySinh: h.ngaySinh,
                    gioiTinh: h.gioiTinh,
                    coTaiKhoan: h.coTaiKhoan,
                  }),
                )}
                dataSource={tuKhoa ? data?.data : []}
                loading={isFetching}
                pagination={false}
                locale={{
                  emptyText: tuKhoa ? 'Không tìm thấy hồ sơ – chuyển sang "Tạo hồ sơ mới"' : 'Nhập từ khóa để tìm',
                }}
              />
            </>
          ),
        },
        {
          key: 'tao',
          label: (
            <>
              <UserAddOutlined /> Tạo hồ sơ mới
            </>
          ),
          children: (
            <Form form={form} layout="vertical" onFinish={onTaoHoSo} initialValues={{ gioiTinh: 'NAM' }}>
              <Row gutter={16}>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="hoTen"
                    label="Họ tên người tiêm"
                    rules={[{ required: true, whitespace: true, message: 'Nhập họ tên' }]}
                  >
                    <Input maxLength={100} />
                  </Form.Item>
                </Col>
                <Col xs={12} md={6}>
                  <Form.Item name="ngaySinh" label="Ngày sinh" rules={[{ required: true, message: 'Chọn ngày sinh' }]}>
                    <DatePicker
                      format="DD/MM/YYYY"
                      style={{ width: '100%' }}
                      disabledDate={(d) => d.isAfter(dayjs())}
                    />
                  </Form.Item>
                </Col>
                <Col xs={12} md={6}>
                  <Form.Item name="gioiTinh" label="Giới tính">
                    <Radio.Group
                      options={[
                        { value: 'NAM', label: 'Nam' },
                        { value: 'NU', label: 'Nữ' },
                      ]}
                    />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="soDinhDanh"
                    label="Số định danh cá nhân / CCCD"
                    rules={[{ pattern: /^\d{12}$/, message: 'Gồm 12 chữ số' }]}
                  >
                    <Input maxLength={12} />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="maPhuongXa"
                    label="Phường/xã thường trú"
                    tooltip="Để trạm y tế phường/xã mời tiêm chủng mở rộng (gọi điện cho người liên hệ)"
                    rules={[{ required: true, message: 'Chọn phường/xã' }]}
                  >
                    <PhuongXaSelect />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item name="diaChi" label="Số nhà, tên đường">
                    <Input maxLength={255} />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="hoTenNguoiLienHe"
                    label="Người liên hệ / người giám hộ"
                    rules={[{ required: true, whitespace: true, message: 'Nhập họ tên người liên hệ' }]}
                  >
                    <Input maxLength={100} />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item
                    name="sdtNguoiLienHe"
                    label="SĐT liên hệ"
                    rules={[
                      { required: true, message: 'Nhập số điện thoại liên hệ' },
                      { pattern: /^0\d{9}$/, message: 'Gồm 10 số, bắt đầu bằng 0' },
                    ]}
                  >
                    <Input maxLength={10} />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item name="tienSuBenh" label="Tiền sử bệnh">
                    <Input.TextArea rows={2} />
                  </Form.Item>
                </Col>
                <Col xs={24} md={12}>
                  <Form.Item name="diUng" label="Dị ứng">
                    <Input.TextArea rows={2} />
                  </Form.Item>
                </Col>
              </Row>
              <Flex justify="end">
                <Button type="primary" htmlType="submit" loading={taoHoSo.isPending}>
                  Tạo hồ sơ & tiếp tục
                </Button>
              </Flex>
            </Form>
          ),
        },
      ]}
    />
  )
}

interface ChonVaccineProps {
  nguoiTiem: NguoiTiem
  onQuayLai: () => void
  onXong: (kq: DangKyTaiQuayResponse) => void
}

function ChonVaccine({ nguoiTiem, onQuayLai, onXong }: ChonVaccineProps) {
  const [dsMaVaccine, setDsMaVaccine] = useState<string[]>([])
  const [maKhungGio, setMaKhungGio] = useState<string | undefined>()
  const { data: vaccine, isLoading } = useVaccineSearch({ perPage: 100 }) // API giới hạn tối đa 100 dòng mỗi trang
  const { dangKy } = useTiepNhanMutations()

  const dsVaccine = vaccine?.data ?? []
  const daChon = dsVaccine.filter((v) => dsMaVaccine.includes(v.maVaccine))
  // Không đăng ký chung vaccine TCMR với vaccine dịch vụ trong một phiếu
  const loaiDaChon = daChon[0]?.loaiChuongTrinh
  const laDichVu = loaiDaChon === 'DICH_VU'
  const khungGio = useKhungGioHomNay(laDichVu)
  const tongTien = daChon.reduce((t, v) => t + (v.loaiChuongTrinh === 'DICH_VU' ? v.gia : 0), 0)

  const submit = () =>
    dangKy.mutate(
      { maHoSo: nguoiTiem.maHoSo, dsMaVaccine, maKhungGio: laDichVu ? (maKhungGio ?? null) : null },
      { onSuccess: (res) => onXong(res.data) },
    )

  return (
    <Flex vertical gap={16}>
      <Card size="small">
        <Descriptions
          size="small"
          column={{ xs: 1, md: 3 }}
          items={[
            { label: 'Người tiêm', children: <Typography.Text strong>{nguoiTiem.hoTen}</Typography.Text> },
            { label: 'Ngày sinh', children: formatNgay(nguoiTiem.ngaySinh) },
            {
              label: 'Giới tính',
              children: (
                <>
                  <StatusTag map={GIOI_TINH} value={nguoiTiem.gioiTinh} />
                  {!nguoiTiem.coTaiKhoan && <Tag color="orange">Chưa có tài khoản</Tag>}
                </>
              ),
            },
          ]}
        />
      </Card>
      <div>
        <Typography.Text strong>Vaccine</Typography.Text>
        <Select
          mode="multiple"
          showSearch
          loading={isLoading}
          placeholder="Chọn vaccine cần tiêm"
          style={{ width: '100%', marginTop: 8 }}
          value={dsMaVaccine}
          onChange={(v: string[]) => setDsMaVaccine(v)}
          optionFilterProp="label"
          options={dsVaccine.map((v) => ({
            value: v.maVaccine,
            label: `${v.tenVaccine} · ${v.loaiChuongTrinh === 'TCMR' ? 'TCMR – miễn phí' : formatTien(v.gia)}`,
            disabled: !!loaiDaChon && v.loaiChuongTrinh !== loaiDaChon,
          }))}
        />
        <Typography.Text type="secondary" style={{ display: 'block', marginTop: 4 }}>
          Không đăng ký chung vaccine tiêm chủng mở rộng (miễn phí, theo đợt đang diễn ra hôm nay) với vaccine dịch vụ
          trong một phiếu.
        </Typography.Text>
      </div>
      {loaiDaChon && (
        <Flex gap={8} align="center">
          <StatusTag map={LOAI_CHUONG_TRINH} value={loaiDaChon} />
          {laDichVu && <Typography.Text>Tổng tiền: {formatTien(tongTien)}</Typography.Text>}
        </Flex>
      )}
      {laDichVu && (
        <div>
          <Typography.Text strong>Khung giờ hôm nay</Typography.Text>
          <Select
            allowClear
            loading={khungGio.isLoading}
            placeholder="Để trống – hệ thống chọn khung giờ hiện tại / gần nhất còn chỗ"
            style={{ width: '100%', marginTop: 8 }}
            value={maKhungGio}
            onChange={(v?: string) => setMaKhungGio(v)}
            notFoundContent="Hôm nay cơ sở không có khung giờ"
            options={khungGio.data?.map((k) => ({
              value: k.maKhungGio,
              label: `${formatGio(k.gioBatDau)}–${formatGio(k.gioKetThuc)} · ${k.conLai > 0 ? `còn ${k.conLai} chỗ` : 'đã đủ chỗ'}`,
              disabled: k.conLai <= 0,
            }))}
          />
        </div>
      )}
      {loaiDaChon === 'TCMR' && (
        <Alert
          type="info"
          showIcon
          title="Phiếu tiêm chủng mở rộng được gắn vào đợt tiêm đang diễn ra hôm nay tại cơ sở."
        />
      )}
      <Flex justify="space-between">
        <Button onClick={onQuayLai}>Quay lại</Button>
        <Button
          type="primary"
          icon={<CheckCircleOutlined />}
          disabled={!dsMaVaccine.length}
          loading={dangKy.isPending}
          onClick={submit}
        >
          Đăng ký & chuyển chờ khám
        </Button>
      </Flex>
    </Flex>
  )
}
