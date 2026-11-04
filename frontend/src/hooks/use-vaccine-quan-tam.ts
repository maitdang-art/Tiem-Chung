import { useQuery } from '@tanstack/react-query'
import vaccineQuanTamService from '@/services/vaccine-quan-tam-service'

export const VACCINE_QUAN_TAM_KEYS = { all: ['vaccine-quan-tam'] as const }

/** Vaccine người dân đang quan tâm (chỉ bật khi đã đăng nhập bằng tài khoản người dân). */
export function useVaccineQuanTam(enabled = true) {
  return useQuery({
    queryKey: VACCINE_QUAN_TAM_KEYS.all,
    queryFn: async () => (await vaccineQuanTamService.getAll()).data,
    enabled,
  })
}
