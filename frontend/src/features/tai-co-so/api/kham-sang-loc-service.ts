import { http } from '@/lib/http'
import type { KhamSangLocRequest, PhieuKham, PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'

const resource = '/api/kham-sang-loc'

const khamSangLocService = {
  hangCho: (filter?: string) => http.get<PhieuTaiCoSo[]>(resource, { params: { filter } }),
  getById: (maPhieu: string) => http.get<PhieuKham>(`${resource}/${maPhieu}`),
  kham: (maPhieu: string, data: KhamSangLocRequest) => http.post<string>(`${resource}/${maPhieu}`, data),
}

export default khamSangLocService
