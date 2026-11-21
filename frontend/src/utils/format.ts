import dayjs from 'dayjs'

export const formatTien = (v: number | null | undefined) =>
  v === null || v === undefined ? '' : v === 0 ? 'Miễn phí' : `${v.toLocaleString('vi-VN')} đ`

export const formatNgay = (v: string | null | undefined) => (v ? dayjs(v).format('DD/MM/YYYY') : '')

export const formatNgayGio = (v: string | null | undefined) => (v ? dayjs(v).format('HH:mm DD/MM/YYYY') : '')

/** "HH:mm:ss" (TimeOnly) -> "HH:mm" */
export const formatGio = (v: string | null | undefined) => (v ? v.slice(0, 5) : '')

/** Tuổi hiển thị từ số tháng: 5 tháng, 2 tuổi 3 tháng, 30 tuổi. */
export function formatTuoi(thang: number): string {
  if (thang < 1) return 'Dưới 1 tháng'
  if (thang < 24) return `${thang} tháng`
  const nam = Math.floor(thang / 12)
  const du = thang % 12
  return nam < 6 && du > 0 ? `${nam} tuổi ${du} tháng` : `${nam} tuổi`
}

/** Độ tuổi tiêm từ – đến (tháng) của vaccine. */
export function formatDoTuoi(tu: number | null | undefined, den: number | null | undefined): string {
  const t = (m: number) => (m < 24 ? `${m} tháng` : `${Math.floor(m / 12)} tuổi`)
  if (tu == null && den == null) return 'Mọi lứa tuổi'
  if (den == null) return `Từ ${t(tu ?? 0)}`
  if (tu == null || tu === 0) return `Đến ${t(den)}`
  return `${t(tu)} – ${t(den)}`
}

/** Ngày dạng YYYY-MM-DD (DateOnly) cho API. */
export const toDateOnly = (d: dayjs.Dayjs) => d.format('YYYY-MM-DD')

/** Thể tích một liều: 0.5 -> "0.5 ml" */
export const formatLieuLuong = (ml: number | null | undefined) => (ml ? `${Number(ml)} ml` : '')

/** Bỏ dấu tiếng Việt + chữ thường để tìm kiếm: "Hải Châu" → "hai chau". */
export const khongDau = (s: string) =>
  s.normalize('NFD').replace(/\p{M}/gu, '').replace(/đ/g, 'd').replace(/Đ/g, 'D').toLowerCase()
