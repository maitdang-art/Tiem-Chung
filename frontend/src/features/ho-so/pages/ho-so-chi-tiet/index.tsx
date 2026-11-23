import { ArrowLeftOutlined } from '@ant-design/icons'
import { Button, Card, Descriptions, Flex, Result, Spin, Tabs } from 'antd'
import { useNavigate, useParams } from 'react-router'
import { GiaiThichLichButton } from '@/features/tro-chuyen/components/giai-thich-lich-button'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { GiayXacNhanButton } from '@/features/ho-so/components/giay-xac-nhan-button'
import { LichDeXuatTable } from '@/features/ho-so/components/lich-de-xuat-table'
import { SoTiemTable } from '@/features/ho-so/components/so-tiem-table'
import { GIOI_TINH, QUAN_HE } from '@/constants/status'
import { useHoSo, useLichDeXuat, useSoTiem } from '@/features/ho-so/hooks/use-ho-so'
import { usePhuongXa } from '@/features/danh-muc/hooks/use-phuong-xa'
import { PATHS } from '@/app/routes/paths'
import { formatNgay, formatTuoi } from '@/utils/format'

export default function HoSoDetailPage() {
  const { id = '' } = useParams()
  const navigate = useNavigate()
  const hoSo = useHoSo(id)
  const lich = useLichDeXuat(id)
  const soTiem = useSoTiem(id)
  const { diaChiDayDu } = usePhuongXa()

  if (hoSo.isError) return <Result status="404" title="Không tìm thấy hồ sơ" />
  if (!hoSo.data) return <Spin style={{ display: 'block', margin: '80px auto' }} />
  const h = hoSo.data

  return (
    <>
      <PageHeader
        title={h.hoTen}
        description={`${formatTuoi(h.tuoiThang)} · sinh ngày ${formatNgay(h.ngaySinh)}`}
        extra={
          <>
            <Button icon={<ArrowLeftOutlined />} onClick={() => navigate(PATHS.HO_SO)}>
              Danh sách hồ sơ
            </Button>
            <GiayXacNhanButton hoSo={h} soTiem={soTiem.data} />
            <GiaiThichLichButton maHoSo={h.maHoSo} />
          </>
        }
      />
      <Flex vertical gap={16}>
        <Card>
          <Descriptions
            column={{ xs: 1, md: 2, xl: 3 }}
            items={[
              { label: 'Giới tính', children: <StatusTag map={GIOI_TINH} value={h.gioiTinh} /> },
              { label: 'Quan hệ', children: <StatusTag map={QUAN_HE} value={h.quanHe} /> },
              { label: 'Số định danh', children: h.soDinhDanh ?? '—' },
              { label: 'Địa chỉ', children: diaChiDayDu(h) || '—' },
              { label: 'Tiền sử bệnh', children: h.tienSuBenh || '—' },
              { label: 'Dị ứng', children: h.diUng || '—' },
            ]}
          />
        </Card>
        <Card>
          <Tabs
            items={[
              {
                key: 'lich',
                label: 'Lịch tiêm đề xuất',
                children: <LichDeXuatTable data={lich.data} loading={lich.isLoading} />,
              },
              {
                key: 'so-tiem',
                label: 'Sổ tiêm chủng',
                children: <SoTiemTable data={soTiem.data} loading={soTiem.isLoading} />,
              },
            ]}
          />
        </Card>
      </Flex>
    </>
  )
}
