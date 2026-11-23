import { Drawer, Flex, Input, Select, Table, Tag, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_PHIEU, toOptions } from '@/constants/status'
import { useDangKyDot } from '@/features/tcmr/pages/quan-tri-dot-tiem/hooks/use-dot-tiem-admin'
import type { DangKyDot, DangKyDotQuery, DotTiem } from '@/features/tcmr/types/tcmr'
import { formatNgay, formatNgayGio } from '@/utils/format'

const columns: TableColumnsType<DangKyDot> = [
  { title: 'Số phiếu', dataIndex: 'soDon', width: 170 },
  {
    title: 'Người tiêm',
    dataIndex: 'hoTen',
    render: (ten: string, r) => (
      <>
        <div>{ten}</div>
        <small style={{ color: '#8c8c8c' }}>Sinh {formatNgay(r.ngaySinh)}</small>
      </>
    ),
  },
  {
    title: 'Chủ tài khoản',
    dataIndex: 'chuTaiKhoan',
    responsive: ['lg'],
    render: (ten: string, r) => (
      <>
        <div>{ten}</div>
        <small style={{ color: '#8c8c8c' }}>{r.soDienThoai}</small>
      </>
    ),
  },
  {
    title: 'Mũi đăng ký',
    dataIndex: 'mui',
    render: (mui: DangKyDot['mui']) => (
      <Flex wrap gap={4}>
        {mui.map((m) => (
          <Tag key={m.maVaccine}>
            {m.tenVaccine} – mũi {m.muiThu}
          </Tag>
        ))}
      </Flex>
    ),
  },
  { title: 'Đăng ký lúc', dataIndex: 'ngayTao', width: 150, responsive: ['xl'], render: formatNgayGio },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 120,
    render: (v: string, r) => (
      <span title={r.lyDo ?? undefined}>
        <StatusTag map={TRANG_THAI_PHIEU} value={v} />
      </span>
    ),
  },
]

/** Danh sách đăng ký của một đợt (tìm theo tên, số phiếu, SĐT; lọc trạng thái). */
export function DangKyDrawer({ dot, onClose }: { dot: DotTiem | null; onClose: () => void }) {
  const [query, setQuery] = useState<DangKyDotQuery>({ currentPage: 1, perPage: 15 })
  const { data, isFetching } = useDangKyDot(dot?.maDot ?? null, query)

  return (
    <Drawer
      open={!!dot}
      onClose={onClose}
      size={1000}
      title={dot ? `Đăng ký: ${dot.tenDot}` : ''}
      afterOpenChange={(open) => !open && setQuery({ currentPage: 1, perPage: 15 })}
      destroyOnHidden
    >
      <Flex gap={8} wrap style={{ marginBottom: 16 }}>
        <Input.Search
          allowClear
          placeholder="Họ tên, số phiếu, số điện thoại"
          style={{ maxWidth: 320 }}
          onSearch={(filter) => setQuery((q) => ({ ...q, filter, currentPage: 1 }))}
        />
        <Select
          allowClear
          placeholder="Trạng thái phiếu"
          style={{ width: 180 }}
          options={toOptions(TRANG_THAI_PHIEU)}
          onChange={(trangThai?: string) => setQuery((q) => ({ ...q, trangThai, currentPage: 1 }))}
        />
      </Flex>
      <Table
        rowKey="maPhieu"
        columns={columns}
        dataSource={data?.data}
        loading={isFetching}
        size="middle"
        pagination={{
          current: query.currentPage,
          pageSize: query.perPage,
          total: data?.totalCount,
          showTotal: (t) => `${t} phiếu`,
          onChange: (currentPage, perPage) => setQuery((q) => ({ ...q, currentPage, perPage })),
        }}
      />
    </Drawer>
  )
}
