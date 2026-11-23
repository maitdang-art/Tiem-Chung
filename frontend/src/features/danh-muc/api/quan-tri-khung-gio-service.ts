import { http } from '@/lib/http'
import type {
  KhungGio,
  KhungGioQuery,
  SinhKhungGioRequest,
  SinhKhungGioResponse,
  TaoKhungGioRequest,
} from '@/features/danh-muc/types/danh-muc'

const resource = '/api/quan-tri/khung-gio'

const quanTriKhungGioService = {
  getAll: (params: KhungGioQuery) => http.get<KhungGio[]>(resource, { params: { ...params } }),
  create: (data: TaoKhungGioRequest) => http.post<string>(resource, data),
  sinhHangLoat: (data: SinhKhungGioRequest) => http.post<SinhKhungGioResponse>(`${resource}/sinh-hang-loat`, data),
  updateSucChua: (id: string, soLuongToiDa: number) => http.put<boolean>(`${resource}/${id}`, { soLuongToiDa }),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
}

export default quanTriKhungGioService
