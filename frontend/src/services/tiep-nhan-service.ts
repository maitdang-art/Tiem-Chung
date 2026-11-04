import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type { PhieuTaiCoSo, PhieuTaiCoSoQuery } from '@/types/tai-co-so'

const resource = '/api/tiep-nhan'

const tiepNhanService = {
  getAll: (params: PhieuTaiCoSoQuery) => http.get<PaginationResponse<PhieuTaiCoSo>>(resource, { params: { ...params } }),
  demTheoTrangThai: (params: { ngay?: string; filter?: string }) =>
    http.get<Record<string, number>>(`${resource}/dem-theo-trang-thai`, { params }),
  duyet: (id: string) => http.post<boolean>(`${resource}/${id}/duyet`),
  tuChoi: (id: string, lyDo: string) => http.post<boolean>(`${resource}/${id}/tu-choi`, { lyDo }),
  yeuCauBoSung: (id: string, lyDo: string) => http.post<boolean>(`${resource}/${id}/yeu-cau-bo-sung`, { lyDo }),
  checkIn: (id: string) => http.post<boolean>(`${resource}/${id}/check-in`),
}

export default tiepNhanService
