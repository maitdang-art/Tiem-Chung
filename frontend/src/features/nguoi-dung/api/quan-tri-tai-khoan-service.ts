import { http } from '@/lib/http'
import type { PaginationResponse } from '@/types/common'
import type {
  CapNhatTaiKhoanRequest,
  TaiKhoan,
  TaiKhoanQuery,
  TaoTaiKhoanRequest,
} from '@/features/nguoi-dung/types/quan-ly-tai-khoan'

const resource = '/api/quan-tri/tai-khoan'

const quanTriTaiKhoanService = {
  getAll: (params: TaiKhoanQuery) => http.get<PaginationResponse<TaiKhoan>>(resource, { params: { ...params } }),
  create: (data: TaoTaiKhoanRequest) => http.post<string>(resource, data),
  update: (id: string, data: CapNhatTaiKhoanRequest) => http.put<boolean>(`${resource}/${id}`, data),
  khoa: (id: string) => http.put<boolean>(`${resource}/${id}/khoa`),
  moKhoa: (id: string) => http.put<boolean>(`${resource}/${id}/mo-khoa`),
  datLaiMatKhau: (id: string, matKhauMoi: string) =>
    http.put<boolean>(`${resource}/${id}/dat-lai-mat-khau`, { matKhauMoi }),
}

export default quanTriTaiKhoanService
