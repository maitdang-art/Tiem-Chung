import { DeleteOutlined, EditOutlined, PlusOutlined } from '@ant-design/icons'
import { App, Button, Card, Descriptions, Flex, Tag, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { LichTcmrTable } from '@/features/tcmr/components/lich-tcmr-table'
import { ChuongTrinhFormModal } from '@/features/tcmr/pages/quan-tri-chuong-trinh/components/chuong-trinh-form-modal'
import { LichTcmrFormModal } from '@/features/tcmr/pages/quan-tri-chuong-trinh/components/lich-tcmr-form-modal'
import {
  useChuongTrinhList,
  useLichTcmr,
  useLichTcmrMutations,
} from '@/features/tcmr/pages/quan-tri-chuong-trinh/hooks/use-lich-tcmr'
import type { ChuongTrinh, LichTcmr } from '@/features/tcmr/types/tcmr'
import { formatDoTuoi } from '@/utils/format'

type ModalState = { open: false } | { open: true; lich: LichTcmr | null }

export default function AdminLichTcmrPage() {
  const { modal } = App.useApp()
  const chuongTrinh = useChuongTrinhList()
  const lich = useLichTcmr()
  const { remove } = useLichTcmrMutations()
  const [modalState, setModalState] = useState<ModalState>({ open: false })
  const [dangSua, setDangSua] = useState<ChuongTrinh | null>(null)

  const tcmr = chuongTrinh.data?.find((c) => c.loaiChuongTrinh === 'TCMR')

  const xacNhanXoa = (l: LichTcmr) =>
    modal.confirm({
      title: `Xóa mũi ${l.muiThu} ${l.tenVaccine} khỏi lịch?`,
      content: 'Rule Engine sẽ không còn tính mũi này khi xét lịch tiêm, mời tiêm và nhận đăng ký đợt.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(l.maLichCt),
    })

  const thaoTac: TableColumnsType<LichTcmr>[number] = {
    title: '',
    key: 'thao-tac',
    width: 96,
    render: (_, r) => (
      <Flex gap={4}>
        <Button type="text" icon={<EditOutlined />} onClick={() => setModalState({ open: true, lich: r })} />
        <Button type="text" danger icon={<DeleteOutlined />} onClick={() => xacNhanXoa(r)} />
      </Flex>
    ),
  }

  return (
    <>
      <PageHeader
        title="Lịch tiêm chủng mở rộng"
        description="Lịch TCMR quốc gia – căn cứ để Rule Engine xác định mũi đến hạn, mời tiêm và nhận đăng ký đợt tiêm."
        extra={
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setModalState({ open: true, lich: null })}>
            Thêm mũi
          </Button>
        }
      />
      <Flex vertical gap={16}>
        <Card
          loading={chuongTrinh.isLoading}
          title={tcmr?.tenChuongTrinh ?? 'Chương trình tiêm chủng mở rộng'}
          extra={
            tcmr && (
              <Button icon={<EditOutlined />} onClick={() => setDangSua(tcmr)}>
                Sửa thông tin
              </Button>
            )
          }
        >
          {tcmr && (
            <Descriptions
              column={{ xs: 1, md: 2, xl: 4 }}
              items={[
                { label: 'Cơ quan ban hành', children: tcmr.coQuanBanHanh ?? '—' },
                { label: 'Độ tuổi', children: formatDoTuoi(tcmr.doTuoiTuThang, tcmr.doTuoiDenThang) },
                { label: 'Chi phí', children: tcmr.mienPhi ? 'Miễn phí' : 'Có thu phí' },
                {
                  label: 'Trạng thái',
                  children: tcmr.trangThai ? <Tag color="green">Đang áp dụng</Tag> : <Tag>Ngừng áp dụng</Tag>,
                },
                { label: 'Số vắc xin', children: tcmr.soVaccine },
                { label: 'Số mũi trong lịch', children: tcmr.soMuiTrongLich },
                { label: 'Mô tả', children: tcmr.moTa ?? '—', span: 2 },
              ]}
            />
          )}
        </Card>
        <Card title="Lịch tiêm theo độ tuổi">
          <LichTcmrTable data={lich.data} loading={lich.isLoading} extraColumn={thaoTac} />
        </Card>
      </Flex>
      <LichTcmrFormModal
        open={modalState.open}
        lich={modalState.open ? modalState.lich : null}
        onClose={() => setModalState({ open: false })}
      />
      <ChuongTrinhFormModal chuongTrinh={dangSua} onClose={() => setDangSua(null)} />
    </>
  )
}
