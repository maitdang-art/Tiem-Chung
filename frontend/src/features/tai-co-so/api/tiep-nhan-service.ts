import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type { HoSo } from '@/features/ho-so/types/ho-so'
import type {
  DangKyTaiQuayRequest,
  DangKyTaiQuayResponse,
  KhungGioHomNay,
  PhieuTaiCoSo,
  PhieuTaiCoSoQuery,
  TaoHoSoTaiQuayRequest,
} from '@/features/tai-co-so/types/tai-co-so'

const resource = '/api/tiep-nhan'

const tiepNhanService = {
  getAll: (params: PhieuTaiCoSoQuery) =>
    http.get<PaginationResponse<PhieuTaiCoSo>>(resource, { params: { ...params } }),
  demTheoTrangThai: (params: { ngay?: string; filter?: string }) =>
    http.get<Record<string, number>>(`${resource}/dem-theo-trang-thai`, { params }),
  checkIn: (id: string) => http.post<boolean>(`${resource}/${id}/check-in`),
  huy: (id: string, lyDo: string) => http.post<boolean>(`${resource}/${id}/huy`, { lyDo }),
  khungGioHomNay: () => http.get<KhungGioHomNay[]>(`${resource}/khung-gio-hom-nay`),
  taoHoSo: (data: TaoHoSoTaiQuayRequest) => http.post<HoSo>(`${resource}/ho-so`, data),
  dangKy: (data: DangKyTaiQuayRequest) => http.post<DangKyTaiQuayResponse>(`${resource}/dang-ky`, data),
}

export default tiepNhanService
