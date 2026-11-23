import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type {
  LuuVaccineRequest,
  QuanTriVaccineQuery,
  VaccineChiTiet,
  VaccineQuery,
  VaccineTomTat,
} from '@/features/danh-muc/types/vaccine'

const resource = '/api/vaccine'
const adminResource = '/api/quan-tri/vaccine'

const vaccineService = {
  // Công khai
  search: (params: VaccineQuery) => http.get<PaginationResponse<VaccineTomTat>>(resource, { params: { ...params } }),
  getById: (id: string) => http.get<VaccineChiTiet>(`${resource}/${id}`),

  // Quản trị
  adminGetAll: (params: QuanTriVaccineQuery) =>
    http.get<PaginationResponse<VaccineTomTat>>(adminResource, { params: { ...params } }),
  adminGetById: (id: string) => http.get<VaccineChiTiet>(`${adminResource}/${id}`),
  create: (data: LuuVaccineRequest) => http.post<string>(adminResource, data),
  update: (id: string, data: LuuVaccineRequest) => http.put<boolean>(`${adminResource}/${id}`, data),
  setTrangThai: (id: string, trangThai: boolean) =>
    http.put<boolean>(`${adminResource}/${id}/trang-thai`, { trangThai }),
  delete: (id: string) => http.del<boolean>(`${adminResource}/${id}`),
  uploadHinhAnh: (id: string, file: File) => {
    const form = new FormData()
    form.append('tep', file)
    return http.post<string>(`${adminResource}/${id}/hinh-anh`, form)
  },
}

export default vaccineService
