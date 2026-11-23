import { CheckCircleOutlined, DeleteOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons'
import { useQuery } from '@tanstack/react-query'
import { App, Button, Card, Flex, Table, Tag, Typography, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { CauHinhFormModal } from '@/features/tro-chuyen/pages/quan-tri-cau-hinh-ai/components/cau-hinh-form-modal'
import cauHinhAiService from '@/features/tro-chuyen/api/cau-hinh-ai-service'
import type { CauHinhAi } from '@/features/tro-chuyen/types/chat-ai'
import { formatNgayGio } from '@/utils/format'

const CAU_HINH_AI_KEYS = { all: ['cau-hinh-ai'] as const }

type ModalState = { open: false } | { open: true; cauHinh: CauHinhAi | null }

export default function AdminCauHinhAiPage() {
  const { modal } = App.useApp()
  const [modalState, setModalState] = useState<ModalState>({ open: false })
  const { data, isLoading } = useQuery({
    queryKey: CAU_HINH_AI_KEYS.all,
    queryFn: async () => (await cauHinhAiService.getAll()).data,
  })
  const invalidateQueries = [CAU_HINH_AI_KEYS.all]
  const kichHoat = useBaseMutation({ mutationFn: (id: string) => cauHinhAiService.kichHoat(id), invalidateQueries })
  const xoa = useBaseMutation({ mutationFn: (id: string) => cauHinhAiService.delete(id), invalidateQueries })

  const xacNhanXoa = (c: CauHinhAi) =>
    modal.confirm({
      title: `Xóa cấu hình "${c.tenCauHinh}"?`,
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => xoa.mutateAsync(c.maCauHinh),
    })

  const columns: TableColumnsType<CauHinhAi> = [
    {
      title: 'Tên cấu hình',
      dataIndex: 'tenCauHinh',
      render: (ten: string, r) => (
        <>
          {ten} {r.dangSuDung && <Tag color="green">Đang dùng</Tag>}
        </>
      ),
    },
    {
      title: 'Mô hình',
      dataIndex: 'moHinhAi',
      width: 180,
      render: (v: string) => <Typography.Text code>{v}</Typography.Text>,
    },
    { title: 'Nhiệt độ', dataIndex: 'nhietDo', width: 90, align: 'center' },
    {
      title: 'Cập nhật',
      dataIndex: 'ngayCapNhat',
      width: 210,
      responsive: ['lg'],
      render: (v: string, r) => `${formatNgayGio(v)} · ${r.tenNguoiCapNhat}`,
    },
    {
      title: '',
      key: 'thao-tac',
      width: 220,
      render: (_, r) => (
        <Flex gap={4} justify="flex-end">
          {!r.dangSuDung && (
            <Button
              size="small"
              icon={<CheckCircleOutlined />}
              loading={kichHoat.isPending && kichHoat.variables === r.maCauHinh}
              onClick={() => kichHoat.mutate(r.maCauHinh)}
            >
              Dùng
            </Button>
          )}
          <Button size="small" icon={<EditOutlined />} onClick={() => setModalState({ open: true, cauHinh: r })}>
            Sửa
          </Button>
          {!r.dangSuDung && (
            <Button size="small" danger icon={<DeleteOutlined />} onClick={() => xacNhanXoa(r)} aria-label="Xóa" />
          )}
        </Flex>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Cấu hình AI"
        description="Mô hình, prompt hệ thống và nhiệt độ của trợ lý tư vấn. Luôn có đúng một cấu hình đang dùng."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setModalState({ open: true, cauHinh: null })}>
            Thêm cấu hình
          </Button>
        }
      />
      <Card>
        <Table
          rowKey="maCauHinh"
          columns={columns}
          dataSource={data}
          loading={isLoading}
          pagination={false}
          expandable={{
            expandedRowRender: (r) => (
              <Typography.Paragraph style={{ whiteSpace: 'pre-line', margin: 0 }}>
                {r.promptHeThong}
              </Typography.Paragraph>
            ),
          }}
        />
      </Card>
      <CauHinhFormModal
        open={modalState.open}
        cauHinh={modalState.open ? modalState.cauHinh : null}
        onClose={() => setModalState({ open: false })}
        invalidateKey={CAU_HINH_AI_KEYS.all}
      />
    </>
  )
}
