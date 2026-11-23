import type { PhieuTaiCoSo } from '@/types/tai-co-so'
import { formatGio, formatNgay } from '@/utils/format'

/** "08:00–09:00 04/11/2026"; phiếu TCMR có đợt nhiều ngày thì ghi khoảng ngày. */
export function formatLichHen(p: PhieuTaiCoSo): string {
  const gio = `${formatGio(p.gioBatDau)}–${formatGio(p.gioKetThuc)}`
  const ngay =
    p.ngayHen === p.ngayHenDen ? formatNgay(p.ngayHen) : `${formatNgay(p.ngayHen)} – ${formatNgay(p.ngayHenDen)}`
  return `${gio} ${ngay}`
}
