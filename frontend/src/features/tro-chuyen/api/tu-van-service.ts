import { http } from '@/lib/http'
import type {
  ChiTietCuocTroChuyen,
  CuocTroChuyen,
  CuocTroChuyenQuery,
  TinNhan,
} from '@/features/tro-chuyen/types/chat-ai'
import type { PaginationResponse } from '@/types/common'

const resource = '/api/tu-van'

/** Bàn tư vấn trực tuyến của nhân viên. */
const tuVanService = {
  getAll: (params: CuocTroChuyenQuery) =>
    http.get<PaginationResponse<CuocTroChuyen>>(resource, { params: { ...params } }),
  getById: (id: string) => http.get<ChiTietCuocTroChuyen>(`${resource}/${id}`),
  tiepNhan: (id: string) => http.post<CuocTroChuyen>(`${resource}/${id}/tiep-nhan`),
  guiTinNhan: (id: string, noiDung: string) => http.post<TinNhan>(`${resource}/${id}/tin-nhan`, { noiDung }),
  dong: (id: string) => http.post<CuocTroChuyen>(`${resource}/${id}/dong`),
  danhDauDaDoc: (id: string) => http.put<boolean>(`${resource}/${id}/da-doc`),
}

export default tuVanService
