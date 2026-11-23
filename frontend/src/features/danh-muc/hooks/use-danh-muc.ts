import { useQuery } from '@tanstack/react-query'
import coSoService from '@/features/danh-muc/api/co-so-service'
import danhMucService from '@/features/danh-muc/api/danh-muc-service'

/** Query key dùng chung để module khác làm mới danh mục. */
export const DANH_MUC_KEYS = {
  nhomBenh: ['danh-muc', 'nhom-benh'] as const,
  hangSanXuat: ['danh-muc', 'hang-san-xuat'] as const,
  chuongTrinh: ['danh-muc', 'chuong-trinh'] as const,
  coSo: ['co-so'] as const,
  coSoQuanTri: ['co-so', 'quan-tri'] as const,
}

const STALE = 5 * 60 * 1000

export function useNhomBenh() {
  return useQuery({
    queryKey: DANH_MUC_KEYS.nhomBenh,
    queryFn: async () => (await danhMucService.getNhomBenh()).data,
    staleTime: STALE,
  })
}

export function useHangSanXuat() {
  return useQuery({
    queryKey: DANH_MUC_KEYS.hangSanXuat,
    queryFn: async () => (await danhMucService.getHangSanXuat()).data,
    staleTime: STALE,
  })
}

export function useChuongTrinh() {
  return useQuery({
    queryKey: DANH_MUC_KEYS.chuongTrinh,
    queryFn: async () => (await danhMucService.getChuongTrinh()).data,
    staleTime: STALE,
  })
}

/** Cơ sở y tế đang hoạt động (dùng cho mọi chỗ chọn cơ sở phía người dân). */
export function useCoSo() {
  return useQuery({
    queryKey: DANH_MUC_KEYS.coSo,
    queryFn: async () => (await coSoService.getDangHoatDong()).data,
    staleTime: STALE,
  })
}

/** Mọi cơ sở kể cả đã ngừng – chỉ quản trị viên gọi được. */
export function useCoSoQuanTri() {
  return useQuery({ queryKey: DANH_MUC_KEYS.coSoQuanTri, queryFn: async () => (await coSoService.adminGetAll()).data })
}
