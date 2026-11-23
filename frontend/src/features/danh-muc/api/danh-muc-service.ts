import { http } from '@/lib/http'
import type {
  ChuongTrinh,
  HangSanXuat,
  LuuHangSanXuatRequest,
  LuuNhomBenhRequest,
  NhomBenh,
} from '@/features/danh-muc/types/danh-muc'

const resource = '/api/danh-muc'
const adminResource = '/api/quan-tri'

const danhMucService = {
  getNhomBenh: () => http.get<NhomBenh[]>(`${resource}/nhom-benh`),
  getHangSanXuat: () => http.get<HangSanXuat[]>(`${resource}/hang-san-xuat`),
  getChuongTrinh: () => http.get<ChuongTrinh[]>(`${resource}/chuong-trinh`),

  createHang: (data: LuuHangSanXuatRequest) => http.post<string>(`${adminResource}/hang-san-xuat`, data),
  updateHang: (id: string, data: LuuHangSanXuatRequest) =>
    http.put<boolean>(`${adminResource}/hang-san-xuat/${id}`, data),
  deleteHang: (id: string) => http.del<boolean>(`${adminResource}/hang-san-xuat/${id}`),

  createNhomBenh: (data: LuuNhomBenhRequest) => http.post<string>(`${adminResource}/nhom-benh`, data),
  updateNhomBenh: (id: string, data: LuuNhomBenhRequest) => http.put<boolean>(`${adminResource}/nhom-benh/${id}`, data),
  deleteNhomBenh: (id: string) => http.del<boolean>(`${adminResource}/nhom-benh/${id}`),
}

export default danhMucService
