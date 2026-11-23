import { useQuery } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { HANG_CHO_REFETCH_MS } from '@/features/tai-co-so/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import tiemChungService from '@/features/tai-co-so/api/tiem-chung-service'
import type { KetThucTheoDoiRequest, TiemMuiRequest } from '@/features/tai-co-so/types/tai-co-so'

export const TIEM_CHUNG_KEYS = {
  all: ['tiem-chung'] as const,
  hangCho: (filter: string) => ['tiem-chung', 'hang-cho', filter] as const,
  detail: (maPhieu: string) => ['tiem-chung', 'phieu', maPhieu] as const,
  theoDoi: ['tiem-chung', 'theo-doi'] as const,
}

export function useHangChoTiem(filter: string) {
  return useQuery({
    queryKey: TIEM_CHUNG_KEYS.hangCho(filter),
    queryFn: async () => (await tiemChungService.hangCho(filter)).data,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function usePhieuTiem(maPhieu: string | null) {
  return useQuery({
    queryKey: TIEM_CHUNG_KEYS.detail(maPhieu ?? ''),
    queryFn: async () => (await tiemChungService.getById(maPhieu!)).data,
    enabled: !!maPhieu,
  })
}

export function useDangTheoDoi() {
  return useQuery({
    queryKey: TIEM_CHUNG_KEYS.theoDoi,
    queryFn: async () => (await tiemChungService.dangTheoDoi()).data,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function useTiemChungMutations() {
  const invalidateQueries = [TIEM_CHUNG_KEYS.all]

  const tiem = useBaseMutation({
    mutationFn: ({ maChiTiet, data }: { maChiTiet: string; data: TiemMuiRequest }) =>
      tiemChungService.tiem(maChiTiet, data),
    invalidateQueries,
  })
  const huyMui = useBaseMutation({
    mutationFn: (maChiTiet: string) => tiemChungService.huyMui(maChiTiet),
    invalidateQueries,
  })
  const ketThuc = useBaseMutation({
    mutationFn: ({ maTheoDoi, data }: { maTheoDoi: string; data: KetThucTheoDoiRequest }) =>
      tiemChungService.ketThucTheoDoi(maTheoDoi, data),
    invalidateQueries,
  })

  return { tiem, huyMui, ketThuc }
}

/** Thời điểm hiện tại (ms), cập nhật mỗi giây – dùng cho đồng hồ đếm ngược theo dõi sau tiêm. */
export function useNow(intervalMs = 1000) {
  const [now, setNow] = useState(() => Date.now())
  useEffect(() => {
    const id = setInterval(() => setNow(Date.now()), intervalMs)
    return () => clearInterval(id)
  }, [intervalMs])
  return now
}
