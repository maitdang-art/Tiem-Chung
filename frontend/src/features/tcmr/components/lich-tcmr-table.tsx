import { Table, Tag, type TableColumnsType } from 'antd'
import type { LichTcmr } from '@/features/tcmr/types/tcmr'
import { formatTuoi } from '@/utils/format'

interface Props {
  /** Đã sắp theo tháng tuổi (backend trả sẵn). */
  data?: LichTcmr[]
  loading?: boolean
  /** Cột thao tác thêm ở cuối (trang quản trị). */
  extraColumn?: TableColumnsType<LichTcmr>[number]
}

const nhanTuoi = (thang: number) => (thang === 0 ? 'Sơ sinh' : formatTuoi(thang))

/** Số dòng cần gộp ở cột độ tuổi: dòng đầu của mỗi nhóm tuổi gộp cả nhóm, các dòng sau ẩn. */
function rowSpanTheoTuoi(data: LichTcmr[], index: number) {
  const tuoi = data[index].doTuoiThang
  if (index > 0 && data[index - 1].doTuoiThang === tuoi) return 0
  let n = 1
  while (index + n < data.length && data[index + n].doTuoiThang === tuoi) n++
  return n
}

/** Lịch tiêm chủng mở rộng quốc gia, gộp các mũi cùng độ tuổi – dùng ở trang người dân và quản trị. */
export function LichTcmrTable({ data = [], loading, extraColumn }: Props) {
  const columns: TableColumnsType<LichTcmr> = [
    {
      title: 'Độ tuổi',
      dataIndex: 'doTuoiThang',
      width: 130,
      render: (v: number) => <strong>{nhanTuoi(v)}</strong>,
      onCell: (_, index) => ({ rowSpan: index === undefined ? 1 : rowSpanTheoTuoi(data, index) }),
    },
    { title: 'Vắc xin', dataIndex: 'tenVaccine' },
    { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
    {
      title: 'Loại',
      dataIndex: 'batBuoc',
      width: 120,
      render: (v: boolean) => (v ? <Tag color="green">Bắt buộc</Tag> : <Tag>Khuyến cáo</Tag>),
    },
    { title: 'Ghi chú', dataIndex: 'ghiChu', responsive: ['md'] },
    ...(extraColumn ? [extraColumn] : []),
  ]

  return (
    <Table
      rowKey="maLichCt"
      columns={columns}
      dataSource={data}
      loading={loading}
      pagination={false}
      size="middle"
      bordered
    />
  )
}
