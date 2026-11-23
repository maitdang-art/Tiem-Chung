import { http } from '@/lib/http'
import type {
  KetThucTheoDoiRequest,
  PhieuTaiCoSo,
  PhieuTiem,
  TheoDoi,
  TiemMuiRequest,
} from '@/features/tai-co-so/types/tai-co-so'

const resource = '/api/tiem-chung'

const tiemChungService = {
  hangCho: (filter?: string) => http.get<PhieuTaiCoSo[]>(resource, { params: { filter } }),
  getById: (maPhieu: string) => http.get<PhieuTiem>(`${resource}/${maPhieu}`),
  tiem: (maChiTiet: string, data: TiemMuiRequest) => http.post<string>(`${resource}/chi-tiet/${maChiTiet}/tiem`, data),
  huyMui: (maChiTiet: string) => http.post<boolean>(`${resource}/chi-tiet/${maChiTiet}/huy`),
  dangTheoDoi: () => http.get<TheoDoi[]>(`${resource}/theo-doi`),
  ketThucTheoDoi: (maTheoDoi: string, data: KetThucTheoDoiRequest) =>
    http.post<boolean>(`${resource}/theo-doi/${maTheoDoi}/ket-thuc`, data),
}

export default tiemChungService
