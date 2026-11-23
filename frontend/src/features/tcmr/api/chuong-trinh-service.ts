import { http } from '@/lib/http'
import type {
  CapNhatChuongTrinhRequest,
  ChuongTrinh,
  LichTcmr,
  LuuLichTcmrRequest,
  VaccineTcmr,
} from '@/features/tcmr/types/tcmr'

const resource = '/api/quan-tri/chuong-trinh'
const lichResource = '/api/quan-tri/lich-tcmr'

/** Chương trình tiêm chủng + lịch TCMR quốc gia (quản trị). */
const chuongTrinhService = {
  getAll: () => http.get<ChuongTrinh[]>(resource),
  update: (id: string, data: CapNhatChuongTrinhRequest) => http.put<boolean>(`${resource}/${id}`, data),
  vaccineTcmr: () => http.get<VaccineTcmr[]>(`${resource}/tcmr/vaccine`),
  lich: () => http.get<LichTcmr[]>(lichResource),
  createLich: (data: LuuLichTcmrRequest) => http.post<string>(lichResource, data),
  updateLich: (id: string, data: LuuLichTcmrRequest) => http.put<boolean>(`${lichResource}/${id}`, data),
  deleteLich: (id: string) => http.del<boolean>(`${lichResource}/${id}`),
}

export default chuongTrinhService
