import { keepPreviousData, useQuery } from '@tanstack/react-query'
import phieuCuaToiService from '@/features/dat-lich/api/phieu-cua-toi-service'
import type { PhieuCuaToiQuery } from '@/features/dat-lich/types/phieu-cua-toi'

export const PHIEU_CUA_TOI_KEYS = {
  all: ['phieu-cua-toi'] as const,
  list: (query: PhieuCuaToiQuery) => ['phieu-cua-toi', 'list', query] as const,
  detail: (id: string) => ['phieu-cua-toi', id] as const,
}

export function usePhieuCuaToiList(query: PhieuCuaToiQuery) {
  return useQuery({
    queryKey: PHIEU_CUA_TOI_KEYS.list(query),
    queryFn: async () => (await phieuCuaToiService.getAll(query)).data,
    placeholderData: keepPreviousData,
  })
}

export function usePhieuCuaToi(id: string) {
  return useQuery({
    queryKey: PHIEU_CUA_TOI_KEYS.detail(id),
    queryFn: async () => (await phieuCuaToiService.getById(id)).data,
  })
}
