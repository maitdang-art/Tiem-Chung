import { http } from '@/lib/http'
import type { HoaDon, ThuTienRequest } from '@/features/tai-co-so/types/tai-co-so'

const resource = '/api/thu-ngan'

const thuNganService = {
  thuTien: (maPhieu: string, data: ThuTienRequest) => http.post<string>(`${resource}/${maPhieu}/thu-tien`, data),
  lapHoaDon: (maPhieu: string, thueSuat: number) => http.post<HoaDon>(`${resource}/${maPhieu}/hoa-don`, { thueSuat }),
  getHoaDon: (maPhieu: string) => http.get<HoaDon>(`${resource}/${maPhieu}/hoa-don`),
}

export default thuNganService
