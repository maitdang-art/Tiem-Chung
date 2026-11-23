import { DeleteOutlined, EditOutlined, LinkOutlined, PlusOutlined, UserOutlined } from '@ant-design/icons'
import { Alert, App, Avatar, Button, Card, Col, Empty, Flex, Row, Spin, Typography } from 'antd'
import { useState } from 'react'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { QUAN_HE } from '@/constants/status'
import { useHoSoList } from '@/features/ho-so/hooks/use-ho-so'
import { HoSoFormModal } from '@/features/ho-so/pages/ho-so/components/ho-so-form-modal'
import { LienKetHoSoModal } from '@/features/ho-so/pages/ho-so/components/lien-ket-ho-so-modal'
import { useHoSoMutations } from '@/features/ho-so/pages/ho-so/hooks/use-ho-so-mutations'
import { PATHS, toPath } from '@/app/routes/paths'
import type { HoSo } from '@/features/ho-so/types/ho-so'
import { formatNgay, formatTuoi } from '@/utils/format'

type ModalState = { open: false } | { open: true; hoSo: HoSo | null }

export default function HoSoPage() {
  const navigate = useNavigate()
  const { modal } = App.useApp()
  const { data, isLoading } = useHoSoList()
  const { remove } = useHoSoMutations()
  const [modalState, setModalState] = useState<ModalState>({ open: false })
  const [moLienKet, setMoLienKet] = useState(false)
  const chuaKhaiPhuong = data?.filter((h) => !h.maPhuongXa) ?? []

  const xacNhanXoa = (h: HoSo) =>
    modal.confirm({
      title: `Xóa hồ sơ ${h.hoTen}?`,
      content: 'Chỉ xóa được hồ sơ chưa có phiếu đăng ký hoặc lịch sử tiêm.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(h.maHoSo),
    })

  return (
    <>
      <PageHeader
        title="Hồ sơ người tiêm"
        description="Quản lý hồ sơ của bạn và người thân; xem sổ tiêm chủng và lịch tiêm đề xuất của từng người."
        extra={
          <>
            <Button icon={<LinkOutlined />} onClick={() => setMoLienKet(true)}>
              Liên kết hồ sơ đã đăng ký tại cơ sở
            </Button>
            <Button type="primary" icon={<PlusOutlined />} onClick={() => setModalState({ open: true, hoSo: null })}>
              Thêm hồ sơ
            </Button>
          </>
        }
      />
      {chuaKhaiPhuong.length > 0 && (
        <Alert
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
          title={`Bổ sung phường/xã thường trú cho: ${chuaKhaiPhuong.map((h) => h.hoTen).join(', ')}`}
          description="Tiêm chủng mở rộng được tổ chức theo địa bàn: trạm y tế phường/xã chỉ gửi lời mời tiêm miễn phí cho hồ sơ thuộc phường/xã của mình."
          action={
            <Button size="small" onClick={() => setModalState({ open: true, hoSo: chuaKhaiPhuong[0] })}>
              Cập nhật ngay
            </Button>
          }
        />
      )}
      <Spin spinning={isLoading}>
        {data?.length === 0 && <Empty description="Chưa có hồ sơ nào. Thêm hồ sơ để bắt đầu đặt lịch tiêm." />}
        <Row gutter={[16, 16]}>
          {data?.map((h) => (
            <Col key={h.maHoSo} xs={24} md={12} xl={8}>
              <Card
                hoverable
                onClick={() => navigate(toPath(PATHS.HO_SO_CHI_TIET, { id: h.maHoSo }))}
                actions={[
                  <EditOutlined
                    key="edit"
                    onClick={(e) => {
                      e.stopPropagation()
                      setModalState({ open: true, hoSo: h })
                    }}
                  />,
                  <DeleteOutlined
                    key="delete"
                    onClick={(e) => {
                      e.stopPropagation()
                      xacNhanXoa(h)
                    }}
                  />,
                ]}
              >
                <Flex gap={16} align="center">
                  <Avatar
                    size={56}
                    icon={<UserOutlined />}
                    style={{ background: h.gioiTinh === 'NU' ? '#eb2f96' : 'var(--tc-color-primary)' }}
                  />
                  <div>
                    <Typography.Title level={5} style={{ margin: 0 }}>
                      {h.hoTen} <StatusTag map={QUAN_HE} value={h.quanHe} />
                    </Typography.Title>
                    <Typography.Text type="secondary">
                      {formatNgay(h.ngaySinh)} · {formatTuoi(h.tuoiThang)}
                    </Typography.Text>
                  </div>
                </Flex>
              </Card>
            </Col>
          ))}
        </Row>
      </Spin>
      <HoSoFormModal
        open={modalState.open}
        hoSo={modalState.open ? modalState.hoSo : null}
        onClose={() => setModalState({ open: false })}
      />
      <LienKetHoSoModal open={moLienKet} onClose={() => setMoLienKet(false)} />
    </>
  )
}
