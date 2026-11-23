import { EditOutlined, KeyOutlined, LockOutlined, PlusOutlined, UnlockOutlined } from '@ant-design/icons'
import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { App, Button, Flex, Input, Select, Space, Table, Tooltip, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { VAI_TRO_TAG } from '@/features/danh-muc/constants'
import { TRANG_THAI_TAI_KHOAN, toOptions } from '@/constants/status'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import { DatLaiMatKhauModal } from '@/features/nguoi-dung/pages/quan-tri-tai-khoan/components/dat-lai-mat-khau-modal'
import { TaiKhoanFormModal } from '@/features/nguoi-dung/pages/quan-tri-tai-khoan/components/tai-khoan-form-modal'
import {
  TAI_KHOAN_KEYS,
  useTaiKhoanMutations,
} from '@/features/nguoi-dung/pages/quan-tri-tai-khoan/hooks/use-tai-khoan-mutations'
import quanTriTaiKhoanService from '@/features/nguoi-dung/api/quan-tri-tai-khoan-service'
import type { TaiKhoan, TaiKhoanQuery } from '@/features/nguoi-dung/types/quan-ly-tai-khoan'
import { formatNgay } from '@/utils/format'

type FormState = { open: false } | { open: true; taiKhoan: TaiKhoan | null }

export default function AdminTaiKhoanPage() {
  const { modal } = App.useApp()
  const { user } = useAuth()
  const [query, setQuery] = useState<TaiKhoanQuery>({ currentPage: 1, perPage: 10 })
  const [formState, setFormState] = useState<FormState>({ open: false })
  const [datLai, setDatLai] = useState<TaiKhoan | null>(null)
  const coSo = useCoSoQuanTri()
  const { khoa, moKhoa } = useTaiKhoanMutations()

  const { data, isFetching } = useQuery({
    queryKey: [...TAI_KHOAN_KEYS.all, query],
    queryFn: async () => (await quanTriTaiKhoanService.getAll(query)).data,
    placeholderData: keepPreviousData,
  })

  const loc = (patch: Partial<TaiKhoanQuery>) => setQuery((q) => ({ ...q, ...patch, currentPage: 1 }))

  const xacNhanKhoa = (tk: TaiKhoan) =>
    modal.confirm({
      title: `Khóa tài khoản ${tk.hoTen}?`,
      content: 'Người dùng sẽ bị đăng xuất và không thể đăng nhập cho đến khi được mở khóa.',
      okText: 'Khóa',
      okButtonProps: { danger: true },
      onOk: () => khoa.mutateAsync(tk.maTaiKhoan),
    })

  const columns: TableColumnsType<TaiKhoan> = [
    { title: 'Họ tên', dataIndex: 'hoTen' },
    { title: 'Số điện thoại', dataIndex: 'soDienThoai', width: 130 },
    { title: 'Email', dataIndex: 'email', responsive: ['lg'] },
    {
      title: 'Vai trò',
      dataIndex: 'vaiTro',
      width: 170,
      render: (v: string) => <StatusTag map={VAI_TRO_TAG} value={v} />,
    },
    { title: 'Cơ sở', dataIndex: 'tenCoSo', responsive: ['xl'] },
    {
      title: 'Trạng thái',
      dataIndex: 'trangThai',
      width: 140,
      render: (v: string) => <StatusTag map={TRANG_THAI_TAI_KHOAN} value={v} />,
    },
    { title: 'Ngày tạo', dataIndex: 'ngayTao', width: 110, render: formatNgay, responsive: ['md'] },
    {
      title: '',
      key: 'actions',
      width: 140,
      render: (_, tk) => {
        const laToi = tk.maTaiKhoan === user?.maTaiKhoan
        return (
          <Space>
            <Tooltip title="Sửa">
              <Button type="text" icon={<EditOutlined />} onClick={() => setFormState({ open: true, taiKhoan: tk })} />
            </Tooltip>
            <Tooltip title="Đặt lại mật khẩu">
              <Button type="text" icon={<KeyOutlined />} onClick={() => setDatLai(tk)} />
            </Tooltip>
            {tk.trangThai === 'BI_KHOA' ? (
              <Tooltip title="Mở khóa">
                <Button type="text" icon={<UnlockOutlined />} onClick={() => moKhoa.mutate(tk.maTaiKhoan)} />
              </Tooltip>
            ) : (
              <Tooltip title={laToi ? 'Không thể tự khóa tài khoản của mình' : 'Khóa'}>
                <Button type="text" danger icon={<LockOutlined />} disabled={laToi} onClick={() => xacNhanKhoa(tk)} />
              </Tooltip>
            )}
          </Space>
        )
      },
    },
  ]

  return (
    <>
      <PageHeader
        title="Quản lý tài khoản"
        description="Tạo tài khoản nhân viên, phân quyền theo cơ sở, khóa/mở khóa và đặt lại mật khẩu."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setFormState({ open: true, taiKhoan: null })}>
            Tạo tài khoản
          </Button>
        }
      />
      <Flex wrap gap={12} style={{ marginBottom: 16 }}>
        <Input.Search
          allowClear
          placeholder="Họ tên, SĐT, email, CCCD…"
          onSearch={(v) => loc({ filter: v.trim() })}
          style={{ width: 260 }}
        />
        <Select
          allowClear
          placeholder="Vai trò"
          options={toOptions(VAI_TRO_TAG)}
          onChange={(v) => loc({ vaiTro: v })}
          style={{ width: 190 }}
        />
        <Select
          allowClear
          placeholder="Trạng thái"
          options={toOptions(TRANG_THAI_TAI_KHOAN)}
          onChange={(v) => loc({ trangThai: v })}
          style={{ width: 170 }}
        />
        <Select
          allowClear
          placeholder="Cơ sở"
          options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
          onChange={(v) => loc({ maCoSo: v })}
          style={{ width: 260 }}
        />
      </Flex>
      <Table
        rowKey="maTaiKhoan"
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
      <TaiKhoanFormModal
        open={formState.open}
        taiKhoan={formState.open ? formState.taiKhoan : null}
        onClose={() => setFormState({ open: false })}
      />
      <DatLaiMatKhauModal taiKhoan={datLai} onClose={() => setDatLai(null)} />
    </>
  )
}
