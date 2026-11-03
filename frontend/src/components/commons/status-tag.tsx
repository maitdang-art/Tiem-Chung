import { Tag } from 'antd'
import type { StatusMap } from '@/constants/status'

/** Tag màu cho giá trị trạng thái: <StatusTag map={TRANG_THAI_PHIEU} value={phieu.trangThai} /> */
export function StatusTag({ map, value }: { map: StatusMap; value: string | null | undefined }) {
  if (!value) return null
  const info = map[value]
  return <Tag color={info?.color ?? 'default'}>{info?.label ?? value}</Tag>
}
