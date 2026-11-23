import { useQuery } from '@tanstack/react-query'
import { HANG_CHO_REFETCH_MS } from '@/features/tai-co-so/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import khamSangLocService from '@/features/tai-co-so/api/kham-sang-loc-service'
import type { KhamSangLocRequest } from '@/features/tai-co-so/types/tai-co-so'

export const KHAM_SANG_LOC_KEYS = {
  all: ['kham-sang-loc'] as const,
  hangCho: (filter: string) => ['kham-sang-loc', 'hang-cho', filter] as const,
  detail: (maPhieu: string) => ['kham-sang-loc', maPhieu] as const,
}

export function useHangChoKham(filter: string) {
  return useQuery({
    queryKey: KHAM_SANG_LOC_KEYS.hangCho(filter),
    queryFn: async () => (await khamSangLocService.hangCho(filter)).data,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function usePhieuKham(maPhieu: string | null) {
  return useQuery({
    queryKey: KHAM_SANG_LOC_KEYS.detail(maPhieu ?? ''),
    queryFn: async () => (await khamSangLocService.getById(maPhieu!)).data,
    enabled: !!maPhieu,
  })
}

export function useKhamMutation(onSuccess: () => void) {
  return useBaseMutation({
    mutationFn: ({ maPhieu, data }: { maPhieu: string; data: KhamSangLocRequest }) =>
      khamSangLocService.kham(maPhieu, data),
    invalidateQueries: [KHAM_SANG_LOC_KEYS.all],
    onSuccess,
  })
}
