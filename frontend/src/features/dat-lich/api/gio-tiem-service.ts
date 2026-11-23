import { http } from '@/lib/http'
import type { GioTiemHoSo, ThemVaoGioRequest } from '@/features/dat-lich/types/dat-lich'

const resource = '/api/gio-tiem'

const gioTiemService = {
  getAll: () => http.get<GioTiemHoSo[]>(resource),
  demSoLuong: () => http.get<number>(`${resource}/so-luong`),
  them: (data: ThemVaoGioRequest) => http.post<boolean>(resource, data),
  xoa: (maHoSo: string, maVaccine: string) => http.del<boolean>(`${resource}/${maHoSo}/${maVaccine}`),
}

export default gioTiemService
