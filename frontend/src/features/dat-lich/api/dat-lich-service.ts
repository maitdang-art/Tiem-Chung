import { http } from '@/lib/http'
import type {
  CoSoDatLich,
  DatLichRequest,
  DatLichResponse,
  KhungGioQuery,
  KhungGioTrong,
} from '@/features/dat-lich/types/dat-lich'

const resource = '/api/dat-lich'

const datLichService = {
  coSo: () => http.get<CoSoDatLich[]>(`${resource}/co-so`),
  khungGio: (maCoSo: string, params: KhungGioQuery) =>
    http.get<KhungGioTrong[]>(`${resource}/co-so/${maCoSo}/khung-gio`, { params: { ...params } }),
  datLich: (data: DatLichRequest) => http.post<DatLichResponse>(resource, data),
}

export default datLichService
