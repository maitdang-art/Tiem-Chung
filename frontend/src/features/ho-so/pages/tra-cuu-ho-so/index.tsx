import { useQuery } from '@tanstack/react-query'
import { Card, Col, Empty, Input, Row, Table, Tag, Typography, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { QUAN_HE } from '@/constants/status'
import { HoSoChiTiet } from '@/features/ho-so/pages/tra-cuu-ho-so/components/ho-so-chi-tiet'
import traCuuHoSoService from '@/features/ho-so/api/tra-cuu-ho-so-service'
import type { HoSoTraCuu } from '@/features/tai-co-so/types/tai-co-so'
import { formatNgay } from '@/utils/format'

const TRA_CUU_KEYS = {
  timKiem: (tuKhoa: string, trang: number) => ['tra-cuu-ho-so', tuKhoa, trang] as const,
}

const columns: TableColumnsType<HoSoTraCuu> = [
  { title: 'Họ tên', dataIndex: 'hoTen' },
  { title: 'Ngày sinh', dataIndex: 'ngaySinh', width: 110, render: formatNgay },
  {
    title: 'Liên hệ',
    key: 'lienHe',
    render: (_, h) => (
      <>
        {[h.tenLienHe, h.sdtLienHe].filter(Boolean).join(' · ') || '—'}{' '}
        {h.coTaiKhoan ? <StatusTag map={QUAN_HE} value={h.quanHe} /> : <Tag color="orange">Chưa có tài khoản</Tag>}
        {h.soDinhDanh && (
          <>
            <br />
            <Typography.Text type="secondary">Số định danh: {h.soDinhDanh}</Typography.Text>
          </>
        )}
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
        description="Tìm người tiêm theo họ tên, số định danh, số điện thoại tài khoản hoặc số điện thoại liên hệ; xem sổ tiêm và lịch tiêm đề xuất."
      />
      <Row gutter={[16, 16]}>
        <Col xs={24} xl={10}>
          <Card>
            <Input.Search
              allowClear
              enterButton="Tìm"
              placeholder="Họ tên, SĐT hoặc số định danh"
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
              pagination={{
                current: trang,
                pageSize: 10,
                total: data?.totalCount,
                onChange: setTrang,
                hideOnSinglePage: true,
              }}
            />
          </Card>
        </Col>
        <Col xs={24} xl={14}>
          {maHoSo ? (
            <HoSoChiTiet key={maHoSo} maHoSo={maHoSo} />
          ) : (
            <Card>
              <Empty description="Chọn một hồ sơ để xem chi tiết" />
            </Card>
          )}
        </Col>
      </Row>
    </>
  )
}
