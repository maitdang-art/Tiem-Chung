import { useQuery } from '@tanstack/react-query'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import chuongTrinhService from '@/features/tcmr/api/chuong-trinh-service'
import type { CapNhatChuongTrinhRequest, LuuLichTcmrRequest } from '@/features/tcmr/types/tcmr'

export const CHUONG_TRINH_KEYS = {
  all: ['chuong-trinh'] as const,
  lich: ['chuong-trinh', 'lich-tcmr'] as const,
  vaccineTcmr: ['chuong-trinh', 'vaccine-tcmr'] as const,
}

export function useChuongTrinhList() {
  return useQuery({ queryKey: CHUONG_TRINH_KEYS.all, queryFn: async () => (await chuongTrinhService.getAll()).data })
}

export function useLichTcmr() {
  return useQuery({ queryKey: CHUONG_TRINH_KEYS.lich, queryFn: async () => (await chuongTrinhService.lich()).data })
}

/** Vắc xin thuộc TCMR – dùng cả ở form lịch TCMR và form đợt tiêm. */
export function useVaccineTcmr() {
  return useQuery({
    queryKey: CHUONG_TRINH_KEYS.vaccineTcmr,
    queryFn: async () => (await chuongTrinhService.vaccineTcmr()).data,
  })
}

export function useLichTcmrMutations() {
  const invalidateQueries = [CHUONG_TRINH_KEYS.all]

  const updateChuongTrinh = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: CapNhatChuongTrinhRequest }) => chuongTrinhService.update(id, data),
    invalidateQueries,
  })
  const create = useBaseMutation({
    mutationFn: (data: LuuLichTcmrRequest) => chuongTrinhService.createLich(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuLichTcmrRequest }) => chuongTrinhService.updateLich(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => chuongTrinhService.deleteLich(id), invalidateQueries })

  return { updateChuongTrinh, create, update, remove }
}
