import { useQuery } from '@tanstack/react-query'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import tcmrService from '@/features/tcmr/api/tcmr-service'
import type { DangKyDotRequest } from '@/features/tcmr/types/tcmr'

export const TCMR_KEYS = {
  all: ['tcmr'] as const,
  dot: ['tcmr', 'dot'] as const,
  lich: ['tcmr', 'lich'] as const,
  hoSoTrongDot: (maDot: string) => ['tcmr', 'dot', maDot, 'ho-so'] as const,
}

/** Đợt sắp diễn ra / đang diễn ra (công khai). */
export function useDotDangMo() {
  return useQuery({ queryKey: TCMR_KEYS.dot, queryFn: async () => (await tcmrService.dotDangMo()).data })
}

export function useLichQuocGia() {
  return useQuery({ queryKey: TCMR_KEYS.lich, queryFn: async () => (await tcmrService.lichQuocGia()).data })
}

/** Hồ sơ của tôi xét với một đợt (mũi đến hạn trong đợt, phiếu đã đăng ký). */
export function useHoSoTrongDot(maDot: string, enabled: boolean) {
  return useQuery({
    queryKey: TCMR_KEYS.hoSoTrongDot(maDot),
    queryFn: async () => (await tcmrService.hoSoTrongDot(maDot)).data,
    enabled,
  })
}

export function useDangKyTcmrMutations() {
  const invalidateQueries = [TCMR_KEYS.dot]

  const dangKy = useBaseMutation({
    mutationFn: ({ maDot, data }: { maDot: string; data: DangKyDotRequest }) => tcmrService.dangKy(maDot, data),
    invalidateQueries,
  })
  const huy = useBaseMutation({ mutationFn: (maPhieu: string) => tcmrService.huy(maPhieu), invalidateQueries })

  return { dangKy, huy }
}
