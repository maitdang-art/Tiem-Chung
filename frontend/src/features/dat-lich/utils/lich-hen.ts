import type { LichHen } from '@/features/dat-lich/types/phieu-cua-toi'
import { formatGio, formatNgay } from '@/utils/format'

/** "07:30–08:30 · 05/11/2026" (khung giờ) hoặc "07:30–11:00 · 05/11/2026 – 07/11/2026" (đợt TCMR nhiều ngày). */
export function formatLichHen(l: LichHen): string {
  const ngay = l.tuNgay === l.denNgay ? formatNgay(l.tuNgay) : `${formatNgay(l.tuNgay)} – ${formatNgay(l.denNgay)}`
  return `${formatGio(l.gioBatDau)}–${formatGio(l.gioKetThuc)} · ${ngay}`
}
