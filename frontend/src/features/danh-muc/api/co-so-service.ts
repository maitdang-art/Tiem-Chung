import { http } from '@/lib/http'
import type { CoSo, LuuCoSoRequest } from '@/features/danh-muc/types/danh-muc'

const resource = '/api/co-so'
const adminResource = '/api/quan-tri/co-so'

const coSoService = {
  /** Cơ sở đang hoạt động (công khai). */
  getDangHoatDong: () => http.get<CoSo[]>(resource),

  adminGetAll: () => http.get<CoSo[]>(adminResource),
  create: (data: LuuCoSoRequest) => http.post<string>(adminResource, data),
  update: (id: string, data: LuuCoSoRequest) => http.put<boolean>(`${adminResource}/${id}`, data),
  setTrangThai: (id: string, trangThai: boolean) =>
    http.put<boolean>(`${adminResource}/${id}/trang-thai`, { trangThai }),
  delete: (id: string) => http.del<boolean>(`${adminResource}/${id}`),
}

export default coSoService
