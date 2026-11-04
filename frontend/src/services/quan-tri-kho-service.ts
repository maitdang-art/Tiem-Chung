import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type { CanhBaoKho, CapNhatLoRequest, KhoVaccineQuery, LoVaccine, NhapLoRequest } from '@/types/kho-vaccine'

const resource = '/api/quan-tri/kho-vaccine'

const quanTriKhoService = {
  getAll: (params: KhoVaccineQuery) => http.get<PaginationResponse<LoVaccine>>(resource, { params: { ...params } }),
  getCanhBao: (maCoSo?: string) => http.get<CanhBaoKho>(`${resource}/canh-bao`, { params: { maCoSo } }),
  nhapLo: (data: NhapLoRequest) => http.post<string>(resource, data),
  update: (id: string, data: CapNhatLoRequest) => http.put<boolean>(`${resource}/${id}`, data),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
}

export default quanTriKhoService
