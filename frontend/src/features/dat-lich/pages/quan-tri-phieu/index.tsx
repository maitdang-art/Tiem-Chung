import { useQuery } from '@tanstack/react-query'
import { Card, DatePicker, Flex, Input, Select, Table, Typography, type TableColumnsType } from 'antd'
import type { Dayjs } from 'dayjs'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_PHIEU, TRANG_THAI_THANH_TOAN_PHIEU, toOptions } from '@/constants/status'
import { LOAI_PHIEU } from '@/features/tai-co-so'
import { useCoSoQuanTri } from '@/features/danh-muc'
import { PhieuDrawer } from '@/features/dat-lich/pages/quan-tri-phieu/components/phieu-drawer'
import { QUAN_LY_PHIEU_KEYS } from '@/features/dat-lich/pages/quan-tri-phieu/keys'
import quanLyPhieuService from '@/features/dat-lich/api/quan-ly-phieu-service'
import type { PhieuQuanTri, QuanLyPhieuQuery } from '@/features/dat-lich/types/quan-ly-phieu'
import { formatNgay, formatNgayGio, formatTien, toDateOnly } from '@/utils/format'

const columns: TableColumnsType<PhieuQuanTri> = [
  {
    title: 'Số đơn',
    dataIndex: 'soDon',
    render: (v: string, p) => (
      <>
        <Typography.Text strong>{v}</Typography.Text>
        <br />
        <StatusTag map={LOAI_PHIEU} value={p.loaiPhieu} />
      </>
    ),
  },
  {
    title: 'Người tiêm / người đặt',
    key: 'nguoi',
    render: (_, p) => (
      <>
        {p.hoTenNguoiTiem}
        <br />
        <Typography.Text type="secondary">
          {p.tenNguoiDat} · {p.sdtNguoiDat}
        </Typography.Text>
      </>
    ),
  },
  { title: 'Cơ sở', dataIndex: 'tenCoSo', responsive: ['lg'] },
  { title: 'Ngày hẹn', dataIndex: 'ngayHen', width: 110, render: formatNgay },
  {
    title: 'Tiền',
    key: 'tien',
    align: 'right',
    render: (_, p) => (
      <>
        {formatTien(p.tongTien)}
        {p.daHoan > 0 && (
          <>
            <br />
            <Typography.Text type="danger">Hoàn {formatTien(p.daHoan)}</Typography.Text>
          </>
        )}
      </>
    ),
  },
  {
    title: 'Trạng thái',
    key: 'trangThai',
    render: (_, p) => (
      <Flex vertical gap={4} align="flex-start">
        <StatusTag map={TRANG_THAI_PHIEU} value={p.trangThai} />
        <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={p.trangThaiThanhToan} />
      </Flex>
    ),
  },
  { title: 'Ngày đặt', dataIndex: 'ngayTao', width: 150, responsive: ['xl'], render: formatNgayGio },
]

export default function AdminPhieuPage() {
  const [query, setQuery] = useState<QuanLyPhieuQuery>({ currentPage: 1, perPage: 15 })
  const [chon, setChon] = useState<string | null>(null)
  const coSo = useCoSoQuanTri()
  const { data, isFetching } = useQuery({
    queryKey: QUAN_LY_PHIEU_KEYS.list(query),
    queryFn: async () => (await quanLyPhieuService.getAll(query)).data,
  })

  const loc = (patch: Partial<QuanLyPhieuQuery>) => setQuery((q) => ({ ...q, ...patch, currentPage: 1 }))
  const doiKhoangNgay = (r: [Dayjs | null, Dayjs | null] | null) =>
    loc({ tuNgay: r?.[0] ? toDateOnly(r[0]) : undefined, denNgay: r?.[1] ? toDateOnly(r[1]) : undefined })

  return (
    <>
      <PageHeader
        title="Phiếu đăng ký tiêm"
        description="Theo dõi toàn bộ phiếu của mọi cơ sở, tình trạng thanh toán và hoàn tiền."
      />
      <Card>
        <Flex gap={8} wrap style={{ marginBottom: 16 }}>
          <Input.Search
            placeholder="Số đơn, SĐT, tên người tiêm"
            allowClear
            style={{ width: 260 }}
            onSearch={(filter) => loc({ filter })}
          />
          <Select
            placeholder="Cơ sở"
            allowClear
            style={{ width: 240 }}
            options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
            onChange={(maCoSo) => loc({ maCoSo })}
          />
          <Select
            placeholder="Loại"
            allowClear
            style={{ width: 130 }}
            options={toOptions(LOAI_PHIEU)}
            onChange={(loaiPhieu) => loc({ loaiPhieu })}
          />
          <Select
            placeholder="Trạng thái"
            allowClear
            style={{ width: 160 }}
            options={toOptions(TRANG_THAI_PHIEU)}
            onChange={(trangThai) => loc({ trangThai })}
          />
          <Select
            placeholder="Thanh toán"
            allowClear
            style={{ width: 170 }}
            options={toOptions(TRANG_THAI_THANH_TOAN_PHIEU)}
            onChange={(trangThaiThanhToan) => loc({ trangThaiThanhToan })}
          />
          <DatePicker.RangePicker
            format="DD/MM/YYYY"
            placeholder={['Hẹn từ ngày', 'đến ngày']}
            onChange={doiKhoangNgay}
          />
        </Flex>
        <Table
          rowKey="maPhieu"
          columns={columns}
          dataSource={data?.data}
          loading={isFetching}
          onRow={(p) => ({ onClick: () => setChon(p.maPhieu), style: { cursor: 'pointer' } })}
          pagination={{
            current: query.currentPage,
            pageSize: query.perPage,
            total: data?.totalCount,
            showSizeChanger: true,
            onChange: (currentPage, perPage) => setQuery((q) => ({ ...q, currentPage, perPage })),
          }}
        />
      </Card>
      <PhieuDrawer maPhieu={chon} onClose={() => setChon(null)} />
    </>
  )
}
