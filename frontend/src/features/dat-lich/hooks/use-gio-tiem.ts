import { useQuery } from '@tanstack/react-query'
import gioTiemService from '@/features/dat-lich/api/gio-tiem-service'

/** Query key giỏ tiêm – làm mới sau khi thêm/xóa vaccine hoặc đặt lịch. */
export const GIO_TIEM_KEYS = {
  all: ['gio-tiem'] as const,
  soLuong: ['gio-tiem', 'so-luong'] as const,
}

export function useGioTiem() {
  return useQuery({ queryKey: GIO_TIEM_KEYS.all, queryFn: async () => (await gioTiemService.getAll()).data })
}

export function useSoLuongGioTiem() {
  return useQuery({ queryKey: GIO_TIEM_KEYS.soLuong, queryFn: async () => (await gioTiemService.demSoLuong()).data })
}
