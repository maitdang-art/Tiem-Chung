import { http } from '@/lib/http'
import type { GiaiThichLich } from '@/features/ho-so/types/giai-thich-lich'

const url = (maHoSo: string) => `/api/ho-so/${maHoSo}/giai-thich-lich`

/** AI tra cứu & giải thích lịch tiêm của một hồ sơ. */
const giaiThichLichService = {
  tao: (maHoSo: string, maCuocTroChuyen: string | null = null) =>
    http.post<GiaiThichLich>(url(maHoSo), { maCuocTroChuyen }),
  lichSu: (maHoSo: string) => http.get<GiaiThichLich[]>(url(maHoSo)),
}

export default giaiThichLichService
