import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type {
  CoSoLuaChon,
  DangKyDot,
  DangKyDotQuery,
  DoiTrangThaiDotRequest,
  DotTiem,
  DotTiemQuery,
  LuuDotTiemRequest,
  XemTruocMoiTiem,
} from '@/types/tcmr'

const resource = '/api/quan-tri/dot-tiem'

/** Quản trị đợt tiêm chủng mở rộng + mời tiêm. */
const dotTiemService = {
  getAll: (params: DotTiemQuery) => http.get<PaginationResponse<DotTiem>>(resource, { params: { ...params } }),
  getById: (id: string) => http.get<DotTiem>(`${resource}/${id}`),
  coSo: () => http.get<CoSoLuaChon[]>(`${resource}/co-so`),
  create: (data: LuuDotTiemRequest) => http.post<string>(resource, data),
  update: (id: string, data: LuuDotTiemRequest) => http.put<boolean>(`${resource}/${id}`, data),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
  doiTrangThai: (id: string, data: DoiTrangThaiDotRequest) => http.put<boolean>(`${resource}/${id}/trang-thai`, data),
  dangKy: (id: string, params: DangKyDotQuery) =>
    http.get<PaginationResponse<DangKyDot>>(`${resource}/${id}/dang-ky`, { params: { ...params } }),
  xemTruocMoiTiem: (id: string) => http.get<XemTruocMoiTiem>(`${resource}/${id}/moi-tiem`),
  guiMoiTiem: (id: string) => http.post<number>(`${resource}/${id}/moi-tiem`),
}

export default dotTiemService
