import { Table, type TableColumnsType } from 'antd'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_CHI_TIET } from '@/constants/status'
import type { ChiTietPhieu } from '@/features/tai-co-so/types/tai-co-so'
import { formatTien } from '@/utils/format'

const columns: TableColumnsType<ChiTietPhieu> = [
  { title: 'Vaccine', dataIndex: 'tenVaccine' },
  { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
  { title: 'Đơn giá', dataIndex: 'donGia', width: 140, align: 'right', render: formatTien },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 150,
    render: (v: string) => <StatusTag map={TRANG_THAI_CHI_TIET} value={v} />,
  },
]

/** Các mũi trong một phiếu đăng ký – dùng ở tiếp nhận, khám và tiêm. */
export function ChiTietPhieuTable({ data }: { data: ChiTietPhieu[] }) {
  return <Table rowKey="maChiTiet" columns={columns} dataSource={data} pagination={false} size="small" />
}
