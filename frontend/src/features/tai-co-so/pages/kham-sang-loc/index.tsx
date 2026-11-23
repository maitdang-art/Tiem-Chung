import { MedicineBoxOutlined } from '@ant-design/icons'
import { Button, Card, Input, Table, Typography, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { formatLichHen } from '@/features/tai-co-so/utils/lich-hen'
import { LOAI_PHIEU } from '@/features/tai-co-so/constants'
import { KhamDrawer } from '@/features/tai-co-so/pages/kham-sang-loc/components/kham-drawer'
import { useHangChoKham } from '@/features/tai-co-so/pages/kham-sang-loc/hooks/use-kham-sang-loc'
import type { PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'
import { formatNgayGio, formatTuoi } from '@/utils/format'

export default function KhamSangLocPage() {
  const [tuKhoa, setTuKhoa] = useState('')
  const [maPhieu, setMaPhieu] = useState<string | null>(null)
  const { data, isLoading } = useHangChoKham(tuKhoa)

  const columns: TableColumnsType<PhieuTaiCoSo> = [
    { title: 'STT', key: 'stt', width: 60, align: 'center', render: (_, __, i) => i + 1 },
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
    { title: 'Số đơn', dataIndex: 'soDon', width: 170 },
    {
      title: 'Vaccine',
      key: 'vaccine',
      render: (_, p) =>
        p.chiTiet
          .filter((c) => c.trangThai === 'CHO_TIEM')
          .map((c) => `${c.tenVaccine} (mũi ${c.muiThu})`)
          .join(', '),
    },
    {
      title: 'Lịch hẹn',
      key: 'lichHen',
      responsive: ['lg'],
      render: (_, p) => (
        <>
          <StatusTag map={LOAI_PHIEU} value={p.loaiPhieu} /> {formatLichHen(p)}
        </>
      ),
    },
    { title: 'Check-in', dataIndex: 'ngayCapNhat', width: 150, render: formatNgayGio },
    {
      title: '',
      key: 'thaoTac',
      width: 110,
      render: (_, p) => (
        <Button type="primary" icon={<MedicineBoxOutlined />} onClick={() => setMaPhieu(p.maPhieu)}>
          Khám
        </Button>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Khám sàng lọc"
        description="Người đã check-in, chờ khám – đến trước khám trước. Danh sách tự cập nhật."
        extra={
          <Input.Search
            allowClear
            placeholder="Số đơn, SĐT, họ tên"
            style={{ width: 240 }}
            onSearch={(v) => setTuKhoa(v.trim())}
          />
        }
      />
      <Card>
        <Table
          rowKey="maPhieu"
          columns={columns}
          dataSource={data}
          loading={isLoading}
          pagination={false}
          locale={{ emptyText: 'Chưa có người chờ khám' }}
          scroll={{ x: 800 }}
        />
      </Card>
      <KhamDrawer maPhieu={maPhieu} onClose={() => setMaPhieu(null)} />
    </>
  )
}
