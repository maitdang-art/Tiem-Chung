import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type { PhieuQuanTri, PhieuQuanTriChiTiet, QuanLyPhieuQuery } from '@/features/dat-lich/types/quan-ly-phieu'

const resource = '/api/quan-tri/phieu'

const quanLyPhieuService = {
  getAll: (params: QuanLyPhieuQuery) => http.get<PaginationResponse<PhieuQuanTri>>(resource, { params: { ...params } }),
  getById: (id: string) => http.get<PhieuQuanTriChiTiet>(`${resource}/${id}`),
  huy: (id: string, lyDo: string) => http.put<boolean>(`${resource}/${id}/huy`, { lyDo }),
}

export default quanLyPhieuService
