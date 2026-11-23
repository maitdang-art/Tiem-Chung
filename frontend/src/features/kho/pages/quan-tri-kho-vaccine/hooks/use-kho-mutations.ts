import { useBaseMutation } from '@/hooks/use-base-mutation'
import quanTriKhoService from '@/features/kho/api/quan-tri-kho-service'
import type { BaoHuyLieuRequest, CapNhatLoRequest, NhapLoRequest } from '@/features/kho/types/kho-vaccine'

export const KHO_KEYS = {
  all: ['kho-vaccine'] as const,
  canhBao: (maCoSo?: string) => ['kho-vaccine', 'canh-bao', maCoSo ?? ''] as const,
}

export function useKhoMutations() {
  const invalidateQueries = [KHO_KEYS.all]

  const nhapLo = useBaseMutation({
    mutationFn: (data: NhapLoRequest) => quanTriKhoService.nhapLo(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: CapNhatLoRequest }) => quanTriKhoService.update(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => quanTriKhoService.delete(id), invalidateQueries })
  const baoHuy = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: BaoHuyLieuRequest }) => quanTriKhoService.baoHuy(id, data),
    invalidateQueries,
  })

  return { nhapLo, update, remove, baoHuy }
}
