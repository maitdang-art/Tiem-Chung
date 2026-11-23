import { useQuery } from '@tanstack/react-query'
import hoSoService from '@/features/ho-so/api/ho-so-service'

/** Query key dùng chung để module khác làm mới danh sách hồ sơ. */
export const HO_SO_KEYS = {
  all: ['ho-so'] as const,
  detail: (id: string) => ['ho-so', id] as const,
  soTiem: (id: string) => ['ho-so', id, 'so-tiem'] as const,
  lichDeXuat: (id: string) => ['ho-so', id, 'lich-de-xuat'] as const,
}

/** Danh sách hồ sơ người tiêm của tài khoản đang đăng nhập (dùng cho mọi chỗ cần chọn "tiêm cho ai"). */
export function useHoSoList(enabled = true) {
  return useQuery({ queryKey: HO_SO_KEYS.all, queryFn: async () => (await hoSoService.getAll()).data, enabled })
}

export function useHoSo(id: string) {
  return useQuery({ queryKey: HO_SO_KEYS.detail(id), queryFn: async () => (await hoSoService.getById(id)).data })
}

export function useSoTiem(id: string) {
  return useQuery({ queryKey: HO_SO_KEYS.soTiem(id), queryFn: async () => (await hoSoService.soTiem(id)).data })
}

export function useLichDeXuat(id: string) {
  return useQuery({ queryKey: HO_SO_KEYS.lichDeXuat(id), queryFn: async () => (await hoSoService.lichDeXuat(id)).data })
}
