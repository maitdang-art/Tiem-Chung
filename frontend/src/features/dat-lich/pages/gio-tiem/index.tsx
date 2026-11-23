import { CalendarOutlined, DeleteOutlined } from '@ant-design/icons'
import { App, Button, Card, Empty, Flex, Spin, Table, Typography, type TableColumnsType } from 'antd'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { DieuKienTiemTag } from '@/features/dat-lich/components/dieu-kien-tiem-tag'
import { QUAN_HE } from '@/constants/status'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { GIO_TIEM_KEYS, useGioTiem } from '@/features/dat-lich/hooks/use-gio-tiem'
import { PATHS } from '@/app/routes/paths'
import gioTiemService from '@/features/dat-lich/api/gio-tiem-service'
import type { GioTiemHoSo, GioTiemVaccine } from '@/features/dat-lich/types/dat-lich'
import { formatTien, formatTuoi } from '@/utils/format'

export default function GioTiemPage() {
  const navigate = useNavigate()
  const { modal } = App.useApp()
  const { data, isLoading } = useGioTiem()
  const xoa = useBaseMutation({
    mutationFn: ({ maHoSo, maVaccine }: { maHoSo: string; maVaccine: string }) => gioTiemService.xoa(maHoSo, maVaccine),
    invalidateQueries: [GIO_TIEM_KEYS.all],
  })

  const xacNhanXoa = (h: GioTiemHoSo, v: GioTiemVaccine) =>
    modal.confirm({
      title: `Bỏ ${v.tenVaccine} khỏi danh sách tiêm của ${h.hoTen}?`,
      okText: 'Bỏ',
      okButtonProps: { danger: true },
      onOk: () => xoa.mutateAsync({ maHoSo: h.maHoSo, maVaccine: v.maVaccine }),
    })

  const columns = (h: GioTiemHoSo): TableColumnsType<GioTiemVaccine> => [
    { title: 'Vaccine', dataIndex: 'tenVaccine' },
    { title: 'Mũi', width: 70, align: 'center', render: (_, v) => v.dieuKien.muiThu },
    { title: 'Điều kiện', width: 200, render: (_, v) => <DieuKienTiemTag dieuKien={v.dieuKien} /> },
    { title: 'Giá', dataIndex: 'gia', width: 130, align: 'right', render: formatTien },
    {
      key: 'xoa',
      width: 60,
      render: (_, v) => (
        <Button type="text" danger icon={<DeleteOutlined />} aria-label="Bỏ" onClick={() => xacNhanXoa(h, v)} />
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Danh sách đăng ký tiêm"
        description="Vaccine dịch vụ bạn đã chọn cho từng người. Chọn “Đặt lịch” để chọn cơ sở và khung giờ tiêm."
      />
      <Spin spinning={isLoading}>
        {data?.length === 0 && (
          <Empty description="Danh sách đăng ký tiêm đang trống">
            <Button type="primary" onClick={() => navigate(PATHS.VACCINE)}>
              Xem danh mục vaccine
            </Button>
          </Empty>
        )}
        <Flex vertical gap={16}>
          {data?.map((h) => (
            <Card
              key={h.maHoSo}
              title={
                <Flex gap={8} align="center" wrap>
                  {h.hoTen} <StatusTag map={QUAN_HE} value={h.quanHe} />
                  <Typography.Text type="secondary" style={{ fontWeight: 'normal' }}>
                    {formatTuoi(h.tuoiThang)}
                  </Typography.Text>
                </Flex>
              }
              extra={
                <Button
                  type="primary"
                  icon={<CalendarOutlined />}
                  onClick={() => navigate(`${PATHS.DAT_LICH}?maHoSo=${h.maHoSo}`)}
                >
                  Đặt lịch
                </Button>
              }
            >
              <Table
                rowKey="maVaccine"
                columns={columns(h)}
                dataSource={h.dsVaccine}
                pagination={false}
                size="middle"
              />
              <Flex justify="flex-end" style={{ marginTop: 12 }}>
                <Typography.Text strong>Tạm tính: {formatTien(h.tongTien)}</Typography.Text>
              </Flex>
            </Card>
          ))}
        </Flex>
      </Spin>
    </>
  )
}
