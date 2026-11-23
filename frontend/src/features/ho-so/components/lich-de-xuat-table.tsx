import { Table, Tag, type TableColumnsType } from 'antd'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_MUI_DE_XUAT } from '@/constants/status'
import type { MuiTiemDeXuat } from '@/features/ho-so/types/lich-tiem'
import { formatNgay, formatTuoi } from '@/utils/format'

const columns: TableColumnsType<MuiTiemDeXuat> = [
  {
    title: 'Vaccine',
    dataIndex: 'tenVaccine',
    render: (ten: string, r) => (
      <>
        {ten} {r.thuocTcmr ? <Tag color="green">TCMR</Tag> : <Tag color="blue">Dịch vụ</Tag>}
      </>
    ),
  },
  { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
  {
    title: 'Độ tuổi',
    dataIndex: 'doTuoiThang',
    width: 110,
    render: (v: number | null) => (v == null ? '' : formatTuoi(v)),
  },
  { title: 'Ngày dự kiến', dataIndex: 'ngayDuKien', width: 130, render: formatNgay },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 140,
    render: (v: string) => <StatusTag map={TRANG_THAI_MUI_DE_XUAT} value={v} />,
  },
  { title: 'Ghi chú', dataIndex: 'ghiChu', responsive: ['lg'] },
]

/** Bảng lịch tiêm đề xuất (Rule Engine) – dùng ở hồ sơ người dân và tra cứu của nhân viên. */
export function LichDeXuatTable({ data, loading }: { data?: MuiTiemDeXuat[]; loading?: boolean }) {
  return (
    <Table
      rowKey={(r) => `${r.maVaccine}-${r.muiThu}`}
      columns={columns}
      dataSource={data}
      loading={loading}
      pagination={false}
      size="middle"
      rowClassName={(r) => (r.trangThai === 'DA_TIEM' ? 'row-muted' : '')}
    />
  )
}
