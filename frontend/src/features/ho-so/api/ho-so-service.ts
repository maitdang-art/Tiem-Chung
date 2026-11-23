import { http } from '@/lib/http'
import type { HoSo, LienKetHoSoRequest, LuuHoSoRequest, MuiDaTiem } from '@/features/ho-so/types/ho-so'
import type { MuiTiemDeXuat } from '@/features/ho-so/types/lich-tiem'

const resource = '/api/ho-so'

const hoSoService = {
  getAll: () => http.get<HoSo[]>(resource),
  getById: (id: string) => http.get<HoSo>(`${resource}/${id}`),
  create: (data: LuuHoSoRequest) => http.post<string>(resource, data),
  lienKet: (data: LienKetHoSoRequest) => http.post<string>(`${resource}/lien-ket`, data),
  update: (id: string, data: LuuHoSoRequest) => http.put<boolean>(`${resource}/${id}`, data),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
  soTiem: (id: string) => http.get<MuiDaTiem[]>(`${resource}/${id}/so-tiem`),
  lichDeXuat: (id: string) => http.get<MuiTiemDeXuat[]>(`${resource}/${id}/lich-de-xuat`),
}

export default hoSoService
