import { useQuery } from '@tanstack/react-query'
import { useMemo } from 'react'
import phuongXaService from '@/features/danh-muc/api/phuong-xa-service'

/** Danh mục phường/xã – dữ liệu tĩnh, tải 1 lần mỗi phiên. */
export function usePhuongXa() {
  const query = useQuery({
    queryKey: ['phuong-xa'],
    queryFn: async () => (await phuongXaService.getAll()).data,
    staleTime: Infinity,
    gcTime: Infinity,
  })
  const theoMa = useMemo(() => new Map((query.data ?? []).map((p) => [p.maPhuongXa, p])), [query.data])
  /** Tên phường/xã theo mã ("" nếu chưa có). */
  const tenPhuongXa = (ma?: string | null) => (ma ? (theoMa.get(ma)?.tenPhuongXa ?? ma) : '')
  /** "45 Hà Huy Tập, Phường Thanh Khê" – ghép số nhà/đường với phường/xã. */
  const diaChiDayDu = (h: { diaChi?: string | null; maPhuongXa?: string | null }) =>
    [h.diaChi, tenPhuongXa(h.maPhuongXa)].filter(Boolean).join(', ')
  return { ...query, tenPhuongXa, diaChiDayDu }
}
