import { CloseOutlined, DollarOutlined, FileTextOutlined, LoginOutlined, UserAddOutlined } from '@ant-design/icons'
import { App, Badge, Button, Card, DatePicker, Flex, Input, Table, Tabs, Typography, type TableColumnsType } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { ChiTietPhieuTable } from '@/features/tai-co-so/components/chi-tiet-phieu-table'
import { formatLichHen } from '@/features/tai-co-so/utils/lich-hen'
import { TRANG_THAI_PHIEU, TRANG_THAI_THANH_TOAN_PHIEU } from '@/constants/status'
import { LOAI_PHIEU, PHIEU_DUOC_THU_TIEN } from '@/features/tai-co-so/constants'
import { DangKyTaiQuayDrawer } from '@/features/tai-co-so/pages/tiep-nhan/components/dang-ky-tai-quay-drawer'
import { HoaDonModal } from '@/features/tai-co-so/pages/tiep-nhan/components/hoa-don-modal'
import { HuyLichHenModal } from '@/features/tai-co-so/pages/tiep-nhan/components/huy-lich-hen-modal'
import { ThuTienModal } from '@/features/tai-co-so/pages/tiep-nhan/components/thu-tien-modal'
import {
  useDemTheoTrangThai,
  usePhieuTiepNhan,
  useTiepNhanMutations,
} from '@/features/tai-co-so/pages/tiep-nhan/hooks/use-tiep-nhan'
import type { PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'
import { formatTien, formatTuoi, toDateOnly } from '@/utils/format'

/** Thứ tự tab trạng thái theo luồng xử lý. */
const TAB_TRANG_THAI = ['DA_DAT_LICH', 'CHO_KHAM', 'CHO_TIEM', 'HOAN_THANH', 'TAM_HOAN', 'QUA_HAN', 'DA_HUY']

type HopThoai = { loai: 'huy' | 'thu-tien' | 'hoa-don'; phieu: PhieuTaiCoSo } | null

/** Check-in chỉ từ "Đã đặt lịch" và đúng ngày hẹn (phiếu TCMR: trong khoảng ngày của đợt). */
const choCheckIn = (p: PhieuTaiCoSo) => {
  const homNay = dayjs().format('YYYY-MM-DD')
  return p.trangThai === 'DA_DAT_LICH' && p.ngayHen <= homNay && homNay <= p.ngayHenDen
}

const choThuTien = (p: PhieuTaiCoSo) =>
  p.loaiPhieu === 'DICH_VU' && p.trangThaiThanhToan === 'CHUA_THANH_TOAN' && PHIEU_DUOC_THU_TIEN.includes(p.trangThai)

export default function TiepNhanPage() {
  const { modal } = App.useApp()
  const [ngay, setNgay] = useState<Dayjs | null>(dayjs())
  const [tuKhoa, setTuKhoa] = useState('')
  const [trangThai, setTrangThai] = useState('')
  const [trang, setTrang] = useState({ currentPage: 1, perPage: 15 })
  const [hopThoai, setHopThoai] = useState<HopThoai>(null)
  const [moDangKy, setMoDangKy] = useState(false)

  const ngayLoc = ngay ? toDateOnly(ngay) : undefined
  const { data, isFetching } = usePhieuTiepNhan({ ...trang, ngay: ngayLoc, filter: tuKhoa, trangThai })
  const { data: dem } = useDemTheoTrangThai(ngayLoc, tuKhoa)
  const { checkIn } = useTiepNhanMutations()

  const doiBoLoc = (fn: () => void) => {
    fn()
    setTrang((t) => ({ ...t, currentPage: 1 }))
  }

  const xacNhanCheckIn = (p: PhieuTaiCoSo) =>
    modal.confirm({
      title: `Check-in cho ${p.hoTen}?`,
      content: 'Người tiêm sẽ được chuyển vào hàng chờ khám sàng lọc.',
      okText: 'Check-in',
      onOk: () => checkIn.mutateAsync(p.maPhieu),
    })

  const thaoTac = (p: PhieuTaiCoSo) => (
    <Flex gap={4} wrap>
      {choCheckIn(p) && (
        <Button size="small" type="primary" icon={<LoginOutlined />} onClick={() => xacNhanCheckIn(p)}>
          Check-in
        </Button>
      )}
      {choThuTien(p) && (
        <Button size="small" icon={<DollarOutlined />} onClick={() => setHopThoai({ loai: 'thu-tien', phieu: p })}>
          Thu tiền
        </Button>
      )}
      {p.loaiPhieu === 'DICH_VU' && p.trangThai === 'HOAN_THANH' && p.soTienPhaiTra > 0 && (
        <Button size="small" icon={<FileTextOutlined />} onClick={() => setHopThoai({ loai: 'hoa-don', phieu: p })}>
          {p.coHoaDon ? 'Xem hóa đơn' : 'Lập hóa đơn'}
        </Button>
      )}
      {p.trangThai === 'DA_DAT_LICH' && (
        <Button size="small" danger icon={<CloseOutlined />} onClick={() => setHopThoai({ loai: 'huy', phieu: p })}>
          Hủy lịch hẹn
        </Button>
      )}
    </Flex>
  )

  const columns: TableColumnsType<PhieuTaiCoSo> = [
    { title: 'Số đơn', dataIndex: 'soDon', width: 170 },
    {
      title: 'Người tiêm',
      key: 'nguoiTiem',
      render: (_, p) => (
        <>
          <Typography.Text strong>{p.hoTen}</Typography.Text>
          <br />
          <Typography.Text type="secondary">{formatTuoi(p.tuoiThang)}</Typography.Text>
        </>
      ),
    },
    {
      title: 'Người đặt',
      key: 'nguoiDat',
      responsive: ['lg'],
      render: (_, p) => (
        <>
          {p.tenNguoiDat}
          <br />
          <Typography.Text type="secondary">{p.sdtNguoiDat}</Typography.Text>
        </>
      ),
    },
    {
      title: 'Lịch hẹn',
      key: 'lichHen',
      render: (_, p) => (
        <>
          <StatusTag map={LOAI_PHIEU} value={p.loaiPhieu} />
          <br />
          {formatLichHen(p)}
        </>
      ),
    },
    {
      title: 'Thanh toán',
      key: 'thanhToan',
      render: (_, p) => (
        <>
          <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={p.trangThaiThanhToan} />
          {p.loaiPhieu === 'DICH_VU' && (
            <>
              <br />
              {formatTien(p.soTienPhaiTra)}
            </>
          )}
        </>
      ),
    },
    {
      title: 'Trạng thái',
      dataIndex: 'trangThai',
      width: 120,
      render: (v: string) => <StatusTag map={TRANG_THAI_PHIEU} value={v} />,
    },
    { title: 'Thao tác', key: 'thaoTac', width: 230, render: (_, p) => thaoTac(p) },
  ]

  const tongSo = Object.values(dem ?? {}).reduce((a, b) => a + b, 0)
  const nhanTab = (label: string, soLuong?: number) => (
    <Flex gap={6} align="center">
      {label}
      <Badge count={soLuong ?? 0} showZero={false} color="#8c8c8c" />
    </Flex>
  )

  return (
    <>
      <PageHeader
        title="Tiếp nhận & thu ngân"
        description="Check-in người đến theo lịch hẹn, đăng ký tiêm cho khách đến trực tiếp, thu tiền tại quầy và lập hóa đơn."
        extra={
          <>
            <Button type="primary" icon={<UserAddOutlined />} onClick={() => setMoDangKy(true)}>
              Đăng ký tại quầy
            </Button>
            <DatePicker
              value={ngay}
              format="DD/MM/YYYY"
              placeholder="Mọi ngày"
              onChange={(d) => doiBoLoc(() => setNgay(d))}
            />
            <Input.Search
              allowClear
              placeholder="Số đơn, SĐT, họ tên"
              style={{ width: 240 }}
              onSearch={(v) => doiBoLoc(() => setTuKhoa(v.trim()))}
            />
          </>
        }
      />
      <Card>
        <Tabs
          activeKey={trangThai}
          onChange={(k) => doiBoLoc(() => setTrangThai(k))}
          items={[
            { key: '', label: nhanTab('Tất cả', tongSo) },
            ...TAB_TRANG_THAI.map((k) => ({ key: k, label: nhanTab(TRANG_THAI_PHIEU[k].label, dem?.[k]) })),
          ]}
        />
        <Table
          rowKey="maPhieu"
          columns={columns}
          dataSource={data?.data}
          loading={isFetching && !data}
          expandable={{ expandedRowRender: (p) => <ChiTietPhieuTable data={p.chiTiet} /> }}
          pagination={{
            current: trang.currentPage,
            pageSize: trang.perPage,
            total: data?.totalCount,
            showSizeChanger: true,
            onChange: (currentPage, perPage) => setTrang({ currentPage, perPage }),
          }}
          scroll={{ x: 900 }}
        />
      </Card>
      <HuyLichHenModal phieu={hopThoai?.loai === 'huy' ? hopThoai.phieu : null} onClose={() => setHopThoai(null)} />
      <DangKyTaiQuayDrawer open={moDangKy} onClose={() => setMoDangKy(false)} />
      <ThuTienModal phieu={hopThoai?.loai === 'thu-tien' ? hopThoai.phieu : null} onClose={() => setHopThoai(null)} />
      <HoaDonModal phieu={hopThoai?.loai === 'hoa-don' ? hopThoai.phieu : null} onClose={() => setHopThoai(null)} />
    </>
  )
}
