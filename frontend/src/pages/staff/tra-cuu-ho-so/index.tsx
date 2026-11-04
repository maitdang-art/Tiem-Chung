import { useQuery } from '@tanstack/react-query'
import { Card, Col, Empty, Input, Row, Table, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/commons/page-header'
import { StatusTag } from '@/components/commons/status-tag'
import { QUAN_HE } from '@/constants/status'
import { HoSoChiTiet } from '@/pages/staff/tra-cuu-ho-so/components/ho-so-chi-tiet'
import traCuuHoSoService from '@/services/tra-cuu-ho-so-service'
import type { HoSoTraCuu } from '@/types/tai-co-so'
import { formatNgay } from '@/utils/format'

const TRA_CUU_KEYS = {
  timKiem: (tuKhoa: string, trang: number) => ['tra-cuu-ho-so', tuKhoa, trang] as const,
}

const columns: TableColumnsType<HoSoTraCuu> = [
  { title: 'Họ tên', dataIndex: 'hoTen' },
  { title: 'Ngày sinh', dataIndex: 'ngaySinh', width: 110, render: formatNgay },
  {
    title: 'Chủ tài khoản',
    key: 'chuTaiKhoan',
    render: (_, h) => (
      <>
        {h.tenChuTaiKhoan} · {h.sdtChuTaiKhoan} <StatusTag map={QUAN_HE} value={h.quanHe} />
      </>
    ),
  },
]

export default function TraCuuHoSoPage() {
  const [tuKhoa, setTuKhoa] = useState('')
  const [trang, setTrang] = useState(1)
  const [maHoSo, setMaHoSo] = useState<string | null>(null)
  const { data, isFetching } = useQuery({
    queryKey: TRA_CUU_KEYS.timKiem(tuKhoa, trang),
    queryFn: async () => (await traCuuHoSoService.timKiem({ filter: tuKhoa, currentPage: trang, perPage: 10 })).data,
    enabled: !!tuKhoa,
  })

  return (
    <>
      <PageHeader
        title="Tra cứu hồ sơ"
        description="Tìm người tiêm theo họ tên, số điện thoại chủ tài khoản hoặc CCCD; xem sổ tiêm và lịch tiêm đề xuất."
      />
      <Row gutter={[16, 16]}>
        <Col xs={24} xl={10}>
          <Card>
            <Input.Search
              allowClear
              enterButton="Tìm"
              placeholder="Họ tên, SĐT hoặc CCCD"
              style={{ marginBottom: 16 }}
              onSearch={(v) => {
                setTuKhoa(v.trim())
                setTrang(1)
              }}
            />
            <Table
              rowKey="maHoSo"
              size="middle"
              columns={columns}
              dataSource={tuKhoa ? data?.data : []}
              loading={isFetching}
              locale={{ emptyText: tuKhoa ? 'Không tìm thấy hồ sơ' : 'Nhập từ khóa để tìm' }}
              onRow={(h) => ({ onClick: () => setMaHoSo(h.maHoSo), style: { cursor: 'pointer' } })}
              rowClassName={(h) => (h.maHoSo === maHoSo ? 'ant-table-row-selected' : '')}
              pagination={{ current: trang, pageSize: 10, total: data?.totalCount, onChange: setTrang, hideOnSinglePage: true }}
            />
          </Card>
        </Col>
        <Col xs={24} xl={14}>
          {maHoSo ? <HoSoChiTiet key={maHoSo} maHoSo={maHoSo} /> : <Card><Empty description="Chọn một hồ sơ để xem chi tiết" /></Card>}
        </Col>
      </Row>
    </>
  )
}
