import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { HANG_CHO_REFETCH_MS } from '@/constants/tai-co-so'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import thuNganService from '@/services/thu-ngan-service'
import tiepNhanService from '@/services/tiep-nhan-service'
import type { PhieuTaiCoSoQuery, ThuTienRequest } from '@/types/tai-co-so'

export const TIEP_NHAN_KEYS = {
  all: ['tiep-nhan'] as const,
  list: (query: PhieuTaiCoSoQuery) => ['tiep-nhan', 'list', query] as const,
  dem: (ngay?: string, filter?: string) => ['tiep-nhan', 'dem', ngay, filter] as const,
  hoaDon: (maPhieu: string) => ['tiep-nhan', 'hoa-don', maPhieu] as const,
}

export function usePhieuTiepNhan(query: PhieuTaiCoSoQuery) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.list(query),
    queryFn: async () => (await tiepNhanService.getAll(query)).data,
    placeholderData: keepPreviousData,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function useDemTheoTrangThai(ngay?: string, filter?: string) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.dem(ngay, filter),
    queryFn: async () => (await tiepNhanService.demTheoTrangThai({ ngay, filter })).data,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function useHoaDon(maPhieu: string | null) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.hoaDon(maPhieu ?? ''),
    queryFn: async () => (await thuNganService.getHoaDon(maPhieu!)).data,
    enabled: !!maPhieu,
    retry: false,
  })
}

export function useTiepNhanMutations() {
  const invalidateQueries = [TIEP_NHAN_KEYS.all]

  const duyet = useBaseMutation({ mutationFn: (id: string) => tiepNhanService.duyet(id), invalidateQueries })
  const tuChoi = useBaseMutation({
    mutationFn: ({ id, lyDo }: { id: string; lyDo: string }) => tiepNhanService.tuChoi(id, lyDo),
    invalidateQueries,
  })
  const yeuCauBoSung = useBaseMutation({
    mutationFn: ({ id, lyDo }: { id: string; lyDo: string }) => tiepNhanService.yeuCauBoSung(id, lyDo),
    invalidateQueries,
  })
  const checkIn = useBaseMutation({ mutationFn: (id: string) => tiepNhanService.checkIn(id), invalidateQueries })
  const thuTien = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: ThuTienRequest }) => thuNganService.thuTien(id, data),
    invalidateQueries,
  })
  const lapHoaDon = useBaseMutation({
    mutationFn: ({ id, thueSuat }: { id: string; thueSuat: number }) => thuNganService.lapHoaDon(id, thueSuat),
    invalidateQueries,
  })

  return { duyet, tuChoi, yeuCauBoSung, checkIn, thuTien, lapHoaDon }
}
