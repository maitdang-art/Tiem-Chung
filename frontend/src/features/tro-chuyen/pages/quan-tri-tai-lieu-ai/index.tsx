import { CloudDownloadOutlined, DeleteOutlined, PlusOutlined } from '@ant-design/icons'
import { useQuery } from '@tanstack/react-query'
import { App, Button, Card, Flex, Input, Select, Switch, Table, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { LOAI_TAI_LIEU, toOptions } from '@/constants/status'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { TaiLenModal } from '@/features/tro-chuyen/pages/quan-tri-tai-lieu-ai/components/tai-len-modal'
import { TimThuCard } from '@/features/tro-chuyen/pages/quan-tri-tai-lieu-ai/components/tim-thu-card'
import taiLieuAiService from '@/features/tro-chuyen/api/tai-lieu-ai-service'
import type { TaiLieuAi, TaiLieuAiQuery } from '@/features/tro-chuyen/types/chat-ai'
import { formatNgayGio } from '@/utils/format'

const TAI_LIEU_AI_KEYS = { all: ['tai-lieu-ai'] as const }
const PER_PAGE = 10

export default function AdminTaiLieuAiPage() {
  const { message, modal } = App.useApp()
  const [query, setQuery] = useState<TaiLieuAiQuery>({ currentPage: 1, perPage: PER_PAGE })
  const [moTaiLen, setMoTaiLen] = useState(false)

  const { data, isLoading } = useQuery({
    queryKey: [...TAI_LIEU_AI_KEYS.all, query],
    queryFn: async () => (await taiLieuAiService.getAll(query)).data,
  })
  const invalidateQueries = [TAI_LIEU_AI_KEYS.all]
  const doiTrangThai = useBaseMutation({
    mutationFn: ({ id, trangThai }: { id: string; trangThai: boolean }) => taiLieuAiService.doiTrangThai(id, trangThai),
    invalidateQueries,
  })
  const xoa = useBaseMutation({ mutationFn: (id: string) => taiLieuAiService.delete(id), invalidateQueries })
  const napMau = useBaseMutation({
    mutationFn: () => taiLieuAiService.napMau(),
    invalidateQueries,
    successMessage: false,
    onSuccess: (soMoi) =>
      soMoi > 0 ? message.success(`Đã nạp ${soMoi} tài liệu mẫu`) : message.info('Tài liệu mẫu đã có sẵn trong kho'),
  })

  const xacNhanXoa = (t: TaiLieuAi) =>
    modal.confirm({
      title: `Xóa tài liệu "${t.tenTaiLieu}"?`,
      content: 'Tệp sẽ bị xóa và trợ lý AI không dùng tài liệu này nữa.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => xoa.mutateAsync(t.maTaiLieu),
    })

  const columns: TableColumnsType<TaiLieuAi> = [
    {
      title: 'Tên tài liệu',
      dataIndex: 'tenTaiLieu',
      render: (ten: string, r) => (
        <a href={`/${r.duongDanFile}`} target="_blank" rel="noreferrer">
          {ten}
        </a>
      ),
    },
    {
      title: 'Loại',
      dataIndex: 'loaiTaiLieu',
      width: 170,
      render: (v: string) => <StatusTag map={LOAI_TAI_LIEU} value={v} />,
    },
    { title: 'Người tạo', dataIndex: 'tenNguoiTao', width: 160, responsive: ['lg'] },
    { title: 'Ngày tạo', dataIndex: 'ngayTao', width: 150, render: formatNgayGio, responsive: ['md'] },
    {
      title: 'Đang dùng',
      dataIndex: 'trangThai',
      width: 100,
      align: 'center',
      render: (v: boolean, r) => (
        <Switch
          size="small"
          checked={v}
          loading={doiTrangThai.isPending && doiTrangThai.variables?.id === r.maTaiLieu}
          onChange={(trangThai) => doiTrangThai.mutate({ id: r.maTaiLieu, trangThai })}
        />
      ),
    },
    {
      title: '',
      key: 'xoa',
      width: 60,
      render: (_, r) => (
        <Button type="text" danger icon={<DeleteOutlined />} onClick={() => xacNhanXoa(r)} aria-label="Xóa" />
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Tài liệu tri thức AI"
        description="Kho tài liệu (RAG) mà trợ lý AI tra cứu khi trả lời. Chỉ tài liệu đang dùng được tìm kiếm."
        extra={
          <>
            <Button icon={<CloudDownloadOutlined />} loading={napMau.isPending} onClick={() => napMau.mutate()}>
              Nạp tài liệu mẫu
            </Button>
            <Button type="primary" icon={<PlusOutlined />} onClick={() => setMoTaiLen(true)}>
              Thêm tài liệu
            </Button>
          </>
        }
      />
      <Flex vertical gap={16}>
        <Card>
          <Flex gap={8} wrap style={{ marginBottom: 16 }}>
            <Input.Search
              placeholder="Tìm theo tên tài liệu"
              allowClear
              style={{ maxWidth: 320 }}
              onSearch={(filter) => setQuery((q) => ({ ...q, filter, currentPage: 1 }))}
            />
            <Select
              placeholder="Loại tài liệu"
              allowClear
              style={{ width: 200 }}
              options={toOptions(LOAI_TAI_LIEU)}
              onChange={(loaiTaiLieu?: string) => setQuery((q) => ({ ...q, loaiTaiLieu, currentPage: 1 }))}
            />
          </Flex>
          <Table
            rowKey="maTaiLieu"
            columns={columns}
            dataSource={data?.data}
            loading={isLoading}
            pagination={{
              current: query.currentPage,
              pageSize: PER_PAGE,
              total: data?.totalCount,
              onChange: (currentPage) => setQuery((q) => ({ ...q, currentPage })),
            }}
          />
        </Card>
        <TimThuCard />
      </Flex>
      <TaiLenModal open={moTaiLen} onClose={() => setMoTaiLen(false)} invalidateKey={TAI_LIEU_AI_KEYS.all} />
    </>
  )
}
