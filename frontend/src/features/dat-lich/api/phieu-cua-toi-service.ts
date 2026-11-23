import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type {
  HuyPhieuRequest,
  PhieuChiTiet,
  PhieuCuaToiQuery,
  PhieuTomTat,
} from '@/features/dat-lich/types/phieu-cua-toi'

const resource = '/api/phieu-cua-toi'

const phieuCuaToiService = {
  getAll: (params: PhieuCuaToiQuery) => http.get<PaginationResponse<PhieuTomTat>>(resource, { params: { ...params } }),
  getById: (id: string) => http.get<PhieuChiTiet>(`${resource}/${id}`),
  huy: (id: string, data: HuyPhieuRequest) => http.put<boolean>(`${resource}/${id}/huy`, data),
  doiLich: (id: string, maKhungGio: string) => http.put<boolean>(`${resource}/${id}/doi-lich`, { maKhungGio }),
}

export default phieuCuaToiService
