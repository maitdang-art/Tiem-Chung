import { Button, Empty, Flex, Select, Table, Typography, type TableColumnsType } from 'antd'
import { DieuKienTiemTag } from '@/features/dat-lich/components/dieu-kien-tiem-tag'
import type { GioTiemHoSo, GioTiemVaccine } from '@/features/dat-lich/types/dat-lich'
import { formatTien } from '@/utils/format'

interface Props {
  dsHoSo: GioTiemHoSo[]
  hoSo: GioTiemHoSo
  daChon: string[]
  onDoiHoSo: (maHoSo: string) => void
  onChon: (dsMaVaccine: string[]) => void
  onTiep: () => void
}

/** Bước 1: chọn người tiêm (hồ sơ có vaccine trong giỏ) và các vaccine sẽ tiêm trong lần hẹn này. */
export function ChonVaccineStep({ dsHoSo, hoSo, daChon, onDoiHoSo, onChon, onTiep }: Props) {
  const columns: TableColumnsType<GioTiemVaccine> = [
    { title: 'Vaccine', dataIndex: 'tenVaccine' },
    { title: 'Mũi', width: 70, align: 'center', render: (_, v) => v.dieuKien.muiThu },
    { title: 'Điều kiện', width: 200, render: (_, v) => <DieuKienTiemTag dieuKien={v.dieuKien} /> },
    { title: 'Giá', dataIndex: 'gia', width: 130, align: 'right', render: formatTien },
  ]
  const tongTien = hoSo.dsVaccine.filter((v) => daChon.includes(v.maVaccine)).reduce((s, v) => s + v.gia, 0)

  return (
    <Flex vertical gap={16}>
      <Flex gap={8} align="center" wrap>
        <Typography.Text strong>Người tiêm:</Typography.Text>
        <Select
          value={hoSo.maHoSo}
          onChange={onDoiHoSo}
          style={{ minWidth: 260 }}
          options={dsHoSo.map((h) => ({ value: h.maHoSo, label: `${h.hoTen} (${h.dsVaccine.length} vaccine)` }))}
        />
      </Flex>
      {hoSo.dsVaccine.length === 0 ? (
        <Empty description="Hồ sơ này chưa có vaccine trong danh sách tiêm" />
      ) : (
        <Table
          rowKey="maVaccine"
          columns={columns}
          dataSource={hoSo.dsVaccine}
          pagination={false}
          size="middle"
          rowSelection={{
            selectedRowKeys: daChon,
            onChange: (keys) => onChon(keys as string[]),
            // Vaccine Rule Engine đã từ chối hẳn (không có ngày sớm nhất) thì không cho chọn
            getCheckboxProps: (v) => ({ disabled: !v.dieuKien.duocTiem && !v.dieuKien.ngaySomNhat }),
          }}
        />
      )}
      <Flex justify="flex-end" align="center" gap={16}>
        <Typography.Text strong>Tạm tính: {formatTien(tongTien)}</Typography.Text>
        <Button type="primary" disabled={daChon.length === 0} onClick={onTiep}>
          Tiếp tục
        </Button>
      </Flex>
    </Flex>
  )
}
