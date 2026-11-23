import { PlusOutlined } from '@ant-design/icons'
import { Button, Card, Flex, Input, Select, Table, Tag, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_PHIEU, TRANG_THAI_THANH_TOAN_PHIEU, toOptions } from '@/constants/status'
import { useHoSoList } from '@/features/ho-so/hooks/use-ho-so'
import { usePhieuCuaToiList } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import { PATHS, toPath } from '@/app/routes/paths'
import type { PhieuCuaToiQuery, PhieuTomTat } from '@/features/dat-lich/types/phieu-cua-toi'
import { formatTien } from '@/utils/format'
import { formatLichHen } from '@/features/dat-lich/utils/lich-hen'

const PER_PAGE = 10

const columns: TableColumnsType<PhieuTomTat> = [
  {
    title: 'Số phiếu',
    dataIndex: 'soDon',
    width: 170,
    render: (soDon: string, p) => (
      <Flex vertical gap={4} align="flex-start">
        {soDon}
        {p.lichHen.maDot ? <Tag color="green">TCMR</Tag> : <Tag color="blue">Dịch vụ</Tag>}
      </Flex>
    ),
  },
  { title: 'Người tiêm', dataIndex: 'hoTenNguoiTiem', width: 160 },
  { title: 'Vaccine', dataIndex: 'dsTenVaccine', render: (ds: string[]) => ds.join(', ') },
  {
    title: 'Lịch hẹn',
    width: 230,
    render: (_, p) => (
      <Flex vertical>
        {formatLichHen(p.lichHen)}
        <span style={{ color: '#8c8c8c' }}>{p.tenCoSo}</span>
      </Flex>
    ),
  },
  { title: 'Tổng tiền', dataIndex: 'tongTien', width: 120, align: 'right', render: formatTien },
  {
    title: 'Trạng thái',
    width: 150,
    render: (_, p) => (
      <Flex vertical gap={4} align="flex-start">
        <StatusTag map={TRANG_THAI_PHIEU} value={p.trangThai} />
        <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={p.trangThaiThanhToan} />
      </Flex>
    ),
  },
]

export default function PhieuCuaToiPage() {
  const navigate = useNavigate()
  const [query, setQuery] = useState<PhieuCuaToiQuery>({ currentPage: 1, perPage: PER_PAGE })
  const { data, isFetching } = usePhieuCuaToiList(query)
  const hoSo = useHoSoList()

  const loc = (thayDoi: Partial<PhieuCuaToiQuery>) => setQuery((q) => ({ ...q, ...thayDoi, currentPage: 1 }))

  return (
    <>
      <PageHeader
        title="Phiếu đăng ký của tôi"
        description="Theo dõi lịch hẹn, trạng thái và thanh toán của các phiếu tiêm dịch vụ và tiêm chủng mở rộng."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => navigate(PATHS.GIO_TIEM)}>
            Đặt lịch mới
          </Button>
        }
      />
      <Card>
        <Flex gap={12} wrap style={{ marginBottom: 16 }}>
          <Input.Search
            placeholder="Tìm số phiếu, tên người tiêm"
            allowClear
            style={{ width: 260 }}
            onSearch={(filter) => loc({ filter })}
          />
          <Select
            placeholder="Trạng thái"
            allowClear
            style={{ width: 180 }}
            options={toOptions(TRANG_THAI_PHIEU)}
            onChange={(trangThai?: string) => loc({ trangThai })}
          />
          <Select
            placeholder="Người tiêm"
            allowClear
            style={{ width: 220 }}
            loading={hoSo.isLoading}
            options={hoSo.data?.map((h) => ({ value: h.maHoSo, label: h.hoTen }))}
            onChange={(maHoSo?: string) => loc({ maHoSo })}
          />
        </Flex>
        <Table
          rowKey="maPhieu"
          columns={columns}
          dataSource={data?.data}
          loading={isFetching}
          scroll={{ x: 900 }}
          onRow={(p) => ({
            onClick: () => navigate(toPath(PATHS.PHIEU_CHI_TIET, { id: p.maPhieu })),
            style: { cursor: 'pointer' },
          })}
          pagination={{
            current: query.currentPage,
            pageSize: PER_PAGE,
            total: data?.totalCount,
            showSizeChanger: false,
            onChange: (currentPage) => setQuery((q) => ({ ...q, currentPage })),
          }}
        />
      </Card>
    </>
  )
}
