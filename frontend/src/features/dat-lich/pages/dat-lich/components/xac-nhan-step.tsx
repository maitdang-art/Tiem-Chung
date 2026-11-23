import { Alert, Button, Descriptions, Flex, Table, Typography, type TableColumnsType } from 'antd'
import type { LichDaChon } from '@/features/dat-lich/pages/dat-lich/hooks/use-dat-lich'
import type { GioTiemHoSo, GioTiemVaccine } from '@/features/dat-lich/types/dat-lich'
import { getApiErrorMessage } from '@/utils/error'
import { formatGio, formatNgay, formatTien, formatTuoi } from '@/utils/format'

interface Props {
  hoSo: GioTiemHoSo
  dsVaccine: GioTiemVaccine[]
  lich: LichDaChon
  loading: boolean
  error: unknown
  onQuayLai: () => void
  onXacNhan: () => void
}

const columns: TableColumnsType<GioTiemVaccine> = [
  { title: 'Vaccine', dataIndex: 'tenVaccine' },
  { title: 'Mũi', width: 70, align: 'center', render: (_, v) => v.dieuKien.muiThu },
  { title: 'Đơn giá', dataIndex: 'gia', width: 140, align: 'right', render: formatTien },
]

/** Bước 3: tóm tắt lịch hẹn + tổng tiền trước khi tạo phiếu. */
export function XacNhanStep({ hoSo, dsVaccine, lich, loading, error, onQuayLai, onXacNhan }: Props) {
  const { coSo, khungGio } = lich
  const tongTien = dsVaccine.reduce((s, v) => s + v.gia, 0)

  return (
    <Flex vertical gap={16}>
      <Descriptions
        bordered
        column={{ xs: 1, md: 2 }}
        items={[
          { label: 'Người tiêm', children: `${hoSo.hoTen} (${formatTuoi(hoSo.tuoiThang)})` },
          {
            label: 'Lịch hẹn',
            children: `${formatGio(khungGio.gioBatDau)}–${formatGio(khungGio.gioKetThuc)} · ${formatNgay(khungGio.ngay)}`,
          },
          { label: 'Cơ sở', children: coSo.tenCoSo },
          { label: 'Địa chỉ', children: coSo.diaChi },
        ]}
      />
      <Table rowKey="maVaccine" columns={columns} dataSource={dsVaccine} pagination={false} size="middle" />
      <Flex justify="flex-end">
        <Typography.Title level={4} style={{ margin: 0 }}>
          Tổng tiền: {formatTien(tongTien)}
        </Typography.Title>
      </Flex>
      <Alert
        type="info"
        showIcon
        title="Lịch hẹn được ghi nhận ngay sau khi đặt (không cần chờ duyệt). Bạn có thể thanh toán online ngay sau khi đặt hoặc thanh toán tại quầy khi đến tiêm."
      />
      {error != null && (
        <Alert type="error" showIcon title="Không đặt được lịch" description={getApiErrorMessage(error)} />
      )}
      <Flex justify="space-between">
        <Button onClick={onQuayLai}>Quay lại</Button>
        <Button type="primary" loading={loading} onClick={onXacNhan}>
          Xác nhận đặt lịch
        </Button>
      </Flex>
    </Flex>
  )
}
