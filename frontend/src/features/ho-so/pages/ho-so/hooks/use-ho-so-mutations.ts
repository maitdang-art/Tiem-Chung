import { useBaseMutation } from '@/hooks/use-base-mutation'
import { HO_SO_KEYS } from '@/features/ho-so/hooks/use-ho-so'
import hoSoService from '@/features/ho-so/api/ho-so-service'
import type { LienKetHoSoRequest, LuuHoSoRequest } from '@/features/ho-so/types/ho-so'

export function useHoSoMutations() {
  const invalidateQueries = [HO_SO_KEYS.all]

  const create = useBaseMutation({ mutationFn: (data: LuuHoSoRequest) => hoSoService.create(data), invalidateQueries })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuHoSoRequest }) => hoSoService.update(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => hoSoService.delete(id), invalidateQueries })
  const lienKet = useBaseMutation({
    mutationFn: (data: LienKetHoSoRequest) => hoSoService.lienKet(data),
    invalidateQueries,
  })

  return { create, update, remove, lienKet }
}
