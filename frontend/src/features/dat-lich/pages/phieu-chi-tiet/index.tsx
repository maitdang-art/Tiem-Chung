import { ArrowLeftOutlined, CalendarOutlined, CloseCircleOutlined, CreditCardOutlined } from '@ant-design/icons'
import { Alert, Button, Card, Descriptions, Flex, Result, Spin, Table, Tag, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { PHIEU_DA_THANH_TOAN } from '@/features/dat-lich/constants'
import {
  KET_LUAN_KHAM,
  PHUONG_THUC_THANH_TOAN,
  TRANG_THAI_CHI_TIET,
  TRANG_THAI_PHIEU,
  TRANG_THAI_THANH_TOAN,
  TRANG_THAI_THANH_TOAN_PHIEU,
} from '@/constants/status'
import { usePhieuCuaToi } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import { useThanhToanOnline } from '@/features/dat-lich/hooks/use-thanh-toan-online'
import { DoiLichModal } from '@/features/dat-lich/pages/phieu-chi-tiet/components/doi-lich-modal'
import { HuyPhieuModal } from '@/features/dat-lich/pages/phieu-chi-tiet/components/huy-phieu-modal'
import { PATHS } from '@/app/routes/paths'
import type { ChiTietPhieu, ThanhToanPhieu } from '@/features/dat-lich/types/phieu-cua-toi'
import { formatNgay, formatNgayGio, formatTien } from '@/utils/format'
import { formatLichHen } from '@/features/dat-lich/utils/lich-hen'

const chiTietColumns: TableColumnsType<ChiTietPhieu> = [
  { title: 'Vaccine', dataIndex: 'tenVaccine' },
  { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
  { title: 'Đơn giá', dataIndex: 'donGia', width: 130, align: 'right', render: formatTien },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 150,
    render: (v: string) => <StatusTag map={TRANG_THAI_CHI_TIET} value={v} />,
  },
]

const thanhToanColumns: TableColumnsType<ThanhToanPhieu> = [
  { title: 'Thời gian', dataIndex: 'ngayThanhToan', width: 160, render: formatNgayGio },
  {
    title: 'Phương thức',
    dataIndex: 'phuongThuc',
    width: 130,
    render: (v: string) => <StatusTag map={PHUONG_THUC_THANH_TOAN} value={v} />,
  },
  { title: 'Mã giao dịch', dataIndex: 'maGiaoDich', render: (v: string | null) => v ?? '—' },
  { title: 'Số tiền', dataIndex: 'soTien', width: 130, align: 'right', render: formatTien },
  {
    title: 'Trạng thái',
    width: 200,
    render: (_, t) => (
      <>
        <StatusTag map={TRANG_THAI_THANH_TOAN} value={t.trangThai} />
        {t.soTienHoan != null && `Hoàn ${formatTien(t.soTienHoan)}`}
      </>
    ),
  },
]

export default function PhieuChiTietPage() {
  const { id = '' } = useParams()
  const navigate = useNavigate()
  const { data: p, isError } = usePhieuCuaToi(id)
  const thanhToan = useThanhToanOnline()
  const [moHuy, setMoHuy] = useState(false)
  const [moDoiLich, setMoDoiLich] = useState(false)

  if (isError) return <Result status="404" title="Không tìm thấy phiếu đăng ký" />
  if (!p) return <Spin style={{ display: 'block', margin: '80px auto' }} />
  const laTcmr = p.lichHen.maDot != null

  return (
    <>
      <PageHeader
        title={
          <Flex gap={8} align="center" wrap>
            Phiếu {p.soDon} <StatusTag map={TRANG_THAI_PHIEU} value={p.trangThai} />
            <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={p.trangThaiThanhToan} />
          </Flex>
        }
        description={`Đặt lúc ${formatNgayGio(p.ngayTao)}`}
        extra={
          <>
            <Button icon={<ArrowLeftOutlined />} onClick={() => navigate(PATHS.PHIEU_CUA_TOI)}>
              Danh sách phiếu
            </Button>
            {p.duocDoiLich && (
              <Button icon={<CalendarOutlined />} onClick={() => setMoDoiLich(true)}>
                Đổi lịch hẹn
              </Button>
            )}
            {p.duocHuy && (
              <Button danger icon={<CloseCircleOutlined />} onClick={() => setMoHuy(true)}>
                Hủy phiếu
              </Button>
            )}
            {p.duocThanhToan && (
              <Button
                type="primary"
                icon={<CreditCardOutlined />}
                loading={thanhToan.isPending}
                onClick={() => thanhToan.mutate(p.maPhieu)}
              >
                Thanh toán online
              </Button>
            )}
          </>
        }
      />
      <Flex vertical gap={16}>
        {p.duocThanhToan && (
          <Alert
            type="info"
            showIcon
            title="Bạn có thể thanh toán online ngay hoặc thanh toán tại quầy khi đến tiêm."
          />
        )}
        {p.trangThai === 'DA_DAT_LICH' && (
          <Alert
            type="success"
            showIcon
            title="Lịch hẹn đã được ghi nhận. Vui lòng đến cơ sở đúng ngày hẹn và check-in tại quầy tiếp nhận."
            description={
              p.duocDoiLich || p.duocHuy ? 'Bạn có thể đổi lịch hoặc hủy phiếu trước khi đến cơ sở.' : undefined
            }
          />
        )}
        {p.trangThai === 'QUA_HAN' && (
          <Alert
            type="error"
            showIcon
            title="Phiếu đã quá hạn do không đến tiêm theo lịch hẹn. Vui lòng đặt lịch mới nếu vẫn có nhu cầu."
          />
        )}
        {p.lyDo && <Alert type="warning" showIcon title={`Lý do: ${p.lyDo}`} />}
        <Card title="Thông tin lịch hẹn">
          <Descriptions
            column={{ xs: 1, md: 2 }}
            items={[
              { label: 'Người tiêm', children: `${p.nguoiTiem.hoTen} (sinh ${formatNgay(p.nguoiTiem.ngaySinh)})` },
              {
                label: 'Loại',
                children: laTcmr ? <Tag color="green">Tiêm chủng mở rộng</Tag> : <Tag color="blue">Dịch vụ</Tag>,
              },
              { label: 'Lịch hẹn', children: formatLichHen(p.lichHen) },
              ...(laTcmr ? [{ label: 'Đợt tiêm', children: p.lichHen.tenDot }] : []),
              { label: 'Cơ sở', children: p.coSo.tenCoSo },
              { label: 'Địa chỉ', children: p.coSo.diaChi },
              { label: 'Điện thoại cơ sở', children: p.coSo.soDienThoai ?? '—' },
              { label: 'Tổng tiền', children: formatTien(p.tongTien) },
            ]}
          />
        </Card>
        <Card title="Các mũi tiêm">
          <Table
            rowKey="maChiTiet"
            columns={chiTietColumns}
            dataSource={p.dsChiTiet}
            pagination={false}
            size="middle"
          />
        </Card>
        {p.khamSangLoc && (
          <Card title="Kết quả khám sàng lọc">
            <Descriptions
              column={{ xs: 1, md: 3 }}
              items={[
                { label: 'Kết luận', children: <StatusTag map={KET_LUAN_KHAM} value={p.khamSangLoc.ketLuan} /> },
                { label: 'Bác sĩ', children: p.khamSangLoc.tenBacSi },
                { label: 'Thời gian', children: formatNgayGio(p.khamSangLoc.thoiGianKham) },
                { label: 'Nhiệt độ', children: `${p.khamSangLoc.nhietDo} °C` },
                { label: 'Cân nặng', children: p.khamSangLoc.canNang != null ? `${p.khamSangLoc.canNang} kg` : '—' },
                { label: 'Huyết áp', children: p.khamSangLoc.huyetAp ?? '—' },
                { label: 'Ghi nhận', children: p.khamSangLoc.ketQuaKham || '—', span: 3 },
              ]}
            />
          </Card>
        )}
        {p.dsThanhToan.length > 0 && (
          <Card title="Thanh toán">
            <Table
              rowKey="maThanhToan"
              columns={thanhToanColumns}
              dataSource={p.dsThanhToan}
              pagination={false}
              size="middle"
            />
          </Card>
        )}
      </Flex>
      <DoiLichModal open={moDoiLich} maPhieu={p.maPhieu} onClose={() => setMoDoiLich(false)} />
      <HuyPhieuModal
        open={moHuy}
        maPhieu={p.maPhieu}
        daThanhToan={p.trangThaiThanhToan === PHIEU_DA_THANH_TOAN}
        onClose={() => setMoHuy(false)}
      />
    </>
  )
}
