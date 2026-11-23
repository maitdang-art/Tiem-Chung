import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type {
  BaoHuyLieuRequest,
  CanhBaoKho,
  CapNhatLoRequest,
  KhoVaccineQuery,
  LoVaccine,
  NhapLoRequest,
  TraCuuSoLo,
} from '@/features/kho/types/kho-vaccine'

const resource = '/api/quan-tri/kho-vaccine'

const quanTriKhoService = {
  getAll: (params: KhoVaccineQuery) => http.get<PaginationResponse<LoVaccine>>(resource, { params: { ...params } }),
  getCanhBao: (maCoSo?: string) => http.get<CanhBaoKho>(`${resource}/canh-bao`, { params: { maCoSo } }),
  traCuuSoLo: (params: { maVaccine: string; soLo: string; maCoSo?: string }) =>
    http.get<TraCuuSoLo | null>(`${resource}/so-lo`, { params }),
  baoHuy: (id: string, data: BaoHuyLieuRequest) => http.post<boolean>(`${resource}/${id}/bao-huy`, data),
  nhapLo: (data: NhapLoRequest) => http.post<string>(resource, data),
  update: (id: string, data: CapNhatLoRequest) => http.put<boolean>(`${resource}/${id}`, data),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
}

export default quanTriKhoService
