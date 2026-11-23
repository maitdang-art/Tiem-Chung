import { Table, type TableColumnsType } from 'antd'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_LICH_SU, VI_TRI_TIEM } from '@/constants/status'
import type { MuiDaTiem } from '@/features/ho-so/types/ho-so'
import { formatNgay, formatNgayGio } from '@/utils/format'

const columns: TableColumnsType<MuiDaTiem> = [
  { title: 'Ngày tiêm', dataIndex: 'ngayTiem', width: 150, render: formatNgayGio },
  { title: 'Vaccine', dataIndex: 'tenVaccine' },
  { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
  { title: 'Số lô', dataIndex: 'soLo', width: 120 },
  {
    title: 'Vị trí',
    dataIndex: 'viTriTiem',
    width: 120,
    render: (v: string | null) => <StatusTag map={VI_TRI_TIEM} value={v} />,
  },
  { title: 'Cơ sở', dataIndex: 'tenCoSo', responsive: ['lg'] },
  { title: 'Hẹn mũi tiếp', dataIndex: 'ngayHenMuiTiep', width: 130, render: formatNgay },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 130,
    render: (v: string) => <StatusTag map={TRANG_THAI_LICH_SU} value={v} />,
  },
]

/** Sổ tiêm chủng điện tử của một hồ sơ. */
export function SoTiemTable({ data, loading }: { data?: MuiDaTiem[]; loading?: boolean }) {
  return (
    <Table
      rowKey="maLichSu"
      columns={columns}
      dataSource={data}
      loading={loading}
      pagination={false}
      size="middle"
      locale={{ emptyText: 'Chưa có mũi tiêm nào được ghi nhận' }}
    />
  )
}
