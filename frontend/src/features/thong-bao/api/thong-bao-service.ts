import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type { ThongBao, ThongBaoQuery } from '@/features/thong-bao/types/thong-bao'

const resource = '/api/thong-bao'

const thongBaoService = {
  getAll: (params: ThongBaoQuery) => http.get<PaginationResponse<ThongBao>>(resource, { params: { ...params } }),
  demChuaDoc: () => http.get<number>(`${resource}/chua-doc`),
  danhDauDaDoc: (id: string) => http.put<boolean>(`${resource}/${id}/da-doc`),
  danhDauTatCa: () => http.put<boolean>(`${resource}/da-doc-tat-ca`),
}

export default thongBaoService
