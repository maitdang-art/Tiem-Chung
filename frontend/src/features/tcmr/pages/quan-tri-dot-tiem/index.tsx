import { DeleteOutlined, EditOutlined, MoreOutlined, PlusOutlined, SendOutlined, TeamOutlined } from '@ant-design/icons'
import {
  App,
  Button,
  Card,
  Dropdown,
  Flex,
  Input,
  Progress,
  Select,
  Table,
  Typography,
  type MenuProps,
  type TableColumnsType,
} from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_DOT, toOptions } from '@/constants/status'
import { CHUYEN_TRANG_THAI_DOT, THAO_TAC_TRANG_THAI_DOT, TRANG_THAI_DOT_SUA_DUOC } from '@/features/tcmr/constants'
import { DangKyDrawer } from '@/features/tcmr/pages/quan-tri-dot-tiem/components/dang-ky-drawer'
import {
  DoiTrangThaiModal,
  type DoiTrangThaiState,
} from '@/features/tcmr/pages/quan-tri-dot-tiem/components/doi-trang-thai-modal'
import { DotTiemFormModal } from '@/features/tcmr/pages/quan-tri-dot-tiem/components/dot-tiem-form-modal'
import { MoiTiemModal } from '@/features/tcmr/pages/quan-tri-dot-tiem/components/moi-tiem-modal'
import { useDotTiemList, useDotTiemMutations } from '@/features/tcmr/pages/quan-tri-dot-tiem/hooks/use-dot-tiem-admin'
import type { DotTiem, DotTiemQuery } from '@/features/tcmr/types/tcmr'
import { formatDoTuoi, formatGio, formatNgay } from '@/utils/format'

type FormState = { open: false } | { open: true; dot: DotTiem | null }

const DANG_MO = ['SAP_DIEN_RA', 'DANG_DIEN_RA']

export default function AdminDotTiemPage() {
  const { modal } = App.useApp()
  const [query, setQuery] = useState<DotTiemQuery>({ currentPage: 1, perPage: 10 })
  const { data, isFetching } = useDotTiemList(query)
  const { remove } = useDotTiemMutations()
  const [formState, setFormState] = useState<FormState>({ open: false })
  const [doiTrangThai, setDoiTrangThai] = useState<DoiTrangThaiState | null>(null)
  const [xemDangKy, setXemDangKy] = useState<DotTiem | null>(null)
  const [moiTiem, setMoiTiem] = useState<DotTiem | null>(null)

  const xacNhanXoa = (d: DotTiem) =>
    modal.confirm({
      title: `Xóa đợt "${d.tenDot}"?`,
      content: 'Chỉ xóa được đợt chưa có người đăng ký và chưa gửi lời mời; còn lại hãy hủy đợt.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(d.maDot),
    })

  const menu = (d: DotTiem): MenuProps => ({
    items: [
      { key: 'dang-ky', icon: <TeamOutlined />, label: 'Danh sách đăng ký' },
      { key: 'moi-tiem', icon: <SendOutlined />, label: 'Mời tiêm', disabled: !DANG_MO.includes(d.trangThai) },
      { key: 'sua', icon: <EditOutlined />, label: 'Sửa', disabled: !TRANG_THAI_DOT_SUA_DUOC.includes(d.trangThai) },
      ...(CHUYEN_TRANG_THAI_DOT[d.trangThai]?.length ? [{ type: 'divider' as const }] : []),
      ...(CHUYEN_TRANG_THAI_DOT[d.trangThai] ?? []).map((t) => ({
        key: `trang-thai:${t}`,
        label: THAO_TAC_TRANG_THAI_DOT[t],
        danger: t === 'DA_HUY',
      })),
      { type: 'divider' as const },
      { key: 'xoa', icon: <DeleteOutlined />, label: 'Xóa', danger: true },
    ],
    onClick: ({ key }) => {
      if (key === 'dang-ky') setXemDangKy(d)
      else if (key === 'moi-tiem') setMoiTiem(d)
      else if (key === 'sua') setFormState({ open: true, dot: d })
      else if (key === 'xoa') xacNhanXoa(d)
      else if (key.startsWith('trang-thai:')) setDoiTrangThai({ dot: d, trangThai: key.split(':')[1] })
    },
  })

  const columns: TableColumnsType<DotTiem> = [
    {
      title: 'Đợt tiêm',
      dataIndex: 'tenDot',
      render: (ten: string, d) => (
        <>
          <Typography.Text strong>{ten}</Typography.Text>
          <div>
            <Typography.Text type="secondary">{d.tenCoSo}</Typography.Text>
          </div>
          <small style={{ color: '#8c8c8c' }}>
            Địa bàn: {d.phamVi.length ? d.phamVi.map((p) => p.tenPhuongXa).join(', ') : 'toàn thành phố'}
          </small>
        </>
      ),
    },
    {
      title: 'Thời gian',
      width: 190,
      render: (_, d) => (
        <>
          <div>
            {formatNgay(d.ngayBatDau)}
            {d.ngayKetThuc !== d.ngayBatDau && ` – ${formatNgay(d.ngayKetThuc)}`}
          </div>
          <Typography.Text type="secondary">
            {formatGio(d.gioBatDau)} – {formatGio(d.gioKetThuc)}
          </Typography.Text>
        </>
      ),
    },
    {
      title: 'Độ tuổi',
      width: 140,
      responsive: ['lg'],
      render: (_, d) => formatDoTuoi(d.doTuoiTuThang, d.doTuoiDenThang),
    },
    {
      title: 'Vắc xin',
      dataIndex: 'vaccine',
      width: 90,
      align: 'center',
      responsive: ['xl'],
      render: (v: DotTiem['vaccine']) => <span title={v.map((x) => x.tenVaccine).join('\n')}>{v.length}</span>,
    },
    {
      title: 'Đã đăng ký',
      width: 160,
      render: (_, d) => (
        <>
          {d.soDaDangKy}/{d.soLuongToiDa}
          <Progress percent={Math.round((d.soDaDangKy * 100) / d.soLuongToiDa)} showInfo={false} size="small" />
        </>
      ),
    },
    {
      title: 'Trạng thái',
      dataIndex: 'trangThai',
      width: 130,
      render: (v: string) => <StatusTag map={TRANG_THAI_DOT} value={v} />,
    },
    {
      title: '',
      width: 56,
      render: (_, d) => (
        <Dropdown menu={menu(d)} trigger={['click']}>
          <Button type="text" icon={<MoreOutlined />} />
        </Dropdown>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Đợt tiêm chủng mở rộng"
        description="Lập đợt tiêm theo lịch cố định tại trạm y tế, mời trẻ đến hạn và theo dõi danh sách đăng ký."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setFormState({ open: true, dot: null })}>
            Tạo đợt tiêm
          </Button>
        }
      />
      <Card>
        <Flex gap={8} wrap style={{ marginBottom: 16 }}>
          <Input.Search
            allowClear
            placeholder="Tên đợt, cơ sở"
            style={{ maxWidth: 320 }}
            onSearch={(filter) => setQuery((q) => ({ ...q, filter, currentPage: 1 }))}
          />
          <Select
            allowClear
            placeholder="Trạng thái"
            style={{ width: 180 }}
            options={toOptions(TRANG_THAI_DOT)}
            onChange={(trangThai?: string) => setQuery((q) => ({ ...q, trangThai, currentPage: 1 }))}
          />
        </Flex>
        <Table
          rowKey="maDot"
          columns={columns}
          dataSource={data?.data}
          loading={isFetching}
          size="middle"
          pagination={{
            current: query.currentPage,
            pageSize: query.perPage,
            total: data?.totalCount,
            showTotal: (t) => `${t} đợt`,
            onChange: (currentPage, perPage) => setQuery((q) => ({ ...q, currentPage, perPage })),
          }}
        />
      </Card>
      <DotTiemFormModal
        open={formState.open}
        dot={formState.open ? formState.dot : null}
        onClose={() => setFormState({ open: false })}
      />
      <DoiTrangThaiModal state={doiTrangThai} onClose={() => setDoiTrangThai(null)} />
      <DangKyDrawer dot={xemDangKy} onClose={() => setXemDangKy(null)} />
      <MoiTiemModal dot={moiTiem} onClose={() => setMoiTiem(null)} />
    </>
  )
}
