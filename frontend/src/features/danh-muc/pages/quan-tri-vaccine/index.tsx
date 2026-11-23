import { DeleteOutlined, EditOutlined, MedicineBoxOutlined, PlusOutlined } from '@ant-design/icons'
import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { App, Avatar, Button, Flex, Input, Select, Space, Switch, Table, Tag, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { LOAI_CHUONG_TRINH, toOptions } from '@/constants/status'
import { useHangSanXuat } from '@/features/danh-muc/hooks/use-danh-muc'
import { VACCINE_KEYS } from '@/features/danh-muc/hooks/use-vaccine'
import { VaccineFormDrawer } from '@/features/danh-muc/pages/quan-tri-vaccine/components/vaccine-form-drawer'
import { useVaccineMutations } from '@/features/danh-muc/pages/quan-tri-vaccine/hooks/use-vaccine-mutations'
import vaccineService from '@/features/danh-muc/api/vaccine-service'
import type { QuanTriVaccineQuery, VaccineTomTat } from '@/features/danh-muc/types/vaccine'
import { formatDoTuoi, formatTien } from '@/utils/format'
import { toUploadUrl } from '@/utils/upload'

type DrawerState = { open: false } | { open: true; maVaccine: string | null }

export default function AdminVaccinePage() {
  const { modal } = App.useApp()
  const [query, setQuery] = useState<QuanTriVaccineQuery>({ currentPage: 1, perPage: 10 })
  const [drawer, setDrawer] = useState<DrawerState>({ open: false })
  const hang = useHangSanXuat()
  const { setTrangThai, remove } = useVaccineMutations()

  const { data, isFetching } = useQuery({
    queryKey: VACCINE_KEYS.quanTri(query),
    queryFn: async () => (await vaccineService.adminGetAll(query)).data,
    placeholderData: keepPreviousData,
  })

  const loc = (patch: Partial<QuanTriVaccineQuery>) => setQuery((q) => ({ ...q, ...patch, currentPage: 1 }))

  const xacNhanXoa = (v: VaccineTomTat) =>
    modal.confirm({
      title: `Xóa vaccine ${v.tenVaccine}?`,
      content: 'Chỉ xóa được vaccine chưa có phiếu, lô hay lịch sử tiêm. Vaccine đã dùng hãy tắt "Đang cung cấp".',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(v.maVaccine),
    })

  const columns: TableColumnsType<VaccineTomTat> = [
    {
      title: 'Vaccine',
      dataIndex: 'tenVaccine',
      render: (ten: string, v) => (
        <Flex gap={12} align="center">
          <Avatar shape="square" size={40} src={toUploadUrl(v.hinhAnh)} icon={<MedicineBoxOutlined />} />
          <div>
            <div>{ten}</div>
            <small style={{ color: '#8c8c8c' }}>{v.tenHang}</small>
          </div>
        </Flex>
      ),
    },
    {
      title: 'Chương trình',
      dataIndex: 'loaiChuongTrinh',
      width: 150,
      render: (v: string) => <StatusTag map={LOAI_CHUONG_TRINH} value={v} />,
    },
    {
      title: 'Phòng bệnh',
      dataIndex: 'dsNhomBenh',
      responsive: ['lg'],
      render: (ds: VaccineTomTat['dsNhomBenh']) => (
        <Flex wrap gap={4}>
          {ds.map((n) => (
            <Tag key={n.maNhomBenh}>{n.tenNhomBenh}</Tag>
          ))}
        </Flex>
      ),
    },
    { title: 'Độ tuổi', key: 'doTuoi', width: 140, render: (_, v) => formatDoTuoi(v.doTuoiTu, v.doTuoiDen) },
    { title: 'Số mũi', dataIndex: 'soMui', width: 80, align: 'center' },
    { title: 'Giá', dataIndex: 'gia', width: 130, align: 'right', render: formatTien },
    {
      title: 'Đang cung cấp',
      dataIndex: 'trangThai',
      width: 120,
      align: 'center',
      render: (trangThai: boolean, v) => (
        <Switch
          checked={trangThai}
          loading={setTrangThai.isPending && setTrangThai.variables?.id === v.maVaccine}
          onChange={(checked) => setTrangThai.mutate({ id: v.maVaccine, trangThai: checked })}
        />
      ),
    },
    {
      title: '',
      key: 'actions',
      width: 100,
      render: (_, v) => (
        <Space>
          <Button
            type="text"
            icon={<EditOutlined />}
            onClick={() => setDrawer({ open: true, maVaccine: v.maVaccine })}
          />
          <Button type="text" danger icon={<DeleteOutlined />} onClick={() => xacNhanXoa(v)} />
        </Space>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Quản lý vaccine"
        description="Thông tin vaccine, bệnh phòng ngừa, phác đồ tiêm và ảnh minh họa."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setDrawer({ open: true, maVaccine: null })}>
            Thêm vaccine
          </Button>
        }
      />
      <Flex wrap gap={12} style={{ marginBottom: 16 }}>
        <Input.Search
          allowClear
          placeholder="Tên vaccine hoặc bệnh…"
          onSearch={(v) => loc({ filter: v.trim() })}
          style={{ width: 260 }}
        />
        <Select
          allowClear
          placeholder="Chương trình"
          options={toOptions(LOAI_CHUONG_TRINH)}
          onChange={(v) => loc({ loaiChuongTrinh: v })}
          style={{ width: 200 }}
        />
        <Select
          allowClear
          showSearch={{ optionFilterProp: 'label' }}
          placeholder="Hãng sản xuất"
          options={hang.data?.map((h) => ({ value: h.maHang, label: h.tenHang }))}
          onChange={(v) => loc({ maHang: v })}
          style={{ width: 200 }}
        />
        <Select
          allowClear
          placeholder="Trạng thái"
          options={[
            { value: true, label: 'Đang cung cấp' },
            { value: false, label: 'Đã ngừng' },
          ]}
          onChange={(v) => loc({ trangThai: v })}
          style={{ width: 160 }}
        />
      </Flex>
      <Table
        rowKey="maVaccine"
        columns={columns}
        dataSource={data?.data}
        loading={isFetching}
        pagination={{
          current: query.currentPage,
          pageSize: query.perPage,
          total: data?.totalCount,
          onChange: (currentPage, perPage) => setQuery((q) => ({ ...q, currentPage, perPage })),
        }}
      />
      <VaccineFormDrawer
        open={drawer.open}
        maVaccine={drawer.open ? drawer.maVaccine : null}
        onClose={() => setDrawer({ open: false })}
      />
    </>
  )
}
