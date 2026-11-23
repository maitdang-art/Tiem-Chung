import { Tag, Tooltip } from 'antd'
import type { KiemTraTiem } from '@/features/dat-lich/types/dat-lich'
import { formatNgay } from '@/utils/format'

/** Điều kiện tiêm của một vaccine trong giỏ theo Rule Engine (tính cho lịch hẹn từ hôm nay). */
export function DieuKienTiemTag({ dieuKien }: { dieuKien: KiemTraTiem }) {
  if (dieuKien.duocTiem) return <Tag color="green">Đủ điều kiện tiêm</Tag>
  const lyDo = dieuKien.lyDo.join(' ')
  if (dieuKien.ngaySomNhat)
    return (
      <Tooltip title={lyDo}>
        <Tag color="gold">Tiêm được từ {formatNgay(dieuKien.ngaySomNhat)}</Tag>
      </Tooltip>
    )
  return (
    <Tooltip title={lyDo}>
      <Tag color="red">Không đủ điều kiện</Tag>
    </Tooltip>
  )
}
