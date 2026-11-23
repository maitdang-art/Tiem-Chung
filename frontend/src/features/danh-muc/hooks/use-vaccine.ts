import { keepPreviousData, useQuery } from '@tanstack/react-query'
import vaccineService from '@/features/danh-muc/api/vaccine-service'
import type { QuanTriVaccineQuery, VaccineQuery } from '@/features/danh-muc/types/vaccine'

/** Query key dùng chung để module khác làm mới danh mục vaccine. */
export const VACCINE_KEYS = {
  all: ['vaccine'] as const,
  search: (query: VaccineQuery) => ['vaccine', 'search', query] as const,
  detail: (id: string) => ['vaccine', id] as const,
  quanTri: (query: QuanTriVaccineQuery) => ['vaccine', 'quan-tri', query] as const,
  quanTriDetail: (id: string) => ['vaccine', 'quan-tri', id] as const,
}

export function useVaccineSearch(query: VaccineQuery) {
  return useQuery({
    queryKey: VACCINE_KEYS.search(query),
    queryFn: async () => (await vaccineService.search(query)).data,
    placeholderData: keepPreviousData,
  })
}

export function useVaccine(id: string) {
  return useQuery({ queryKey: VACCINE_KEYS.detail(id), queryFn: async () => (await vaccineService.getById(id)).data })
}

/** Toàn bộ vaccine (kể cả đã ngừng) cho ô chọn của quản trị viên. */
export function useVaccineOptions() {
  const query: QuanTriVaccineQuery = { perPage: 100 }
  return useQuery({
    queryKey: VACCINE_KEYS.quanTri(query),
    queryFn: async () => (await vaccineService.adminGetAll(query)).data.data,
    select: (ds) => ds.map((v) => ({ value: v.maVaccine, label: v.tenVaccine })),
  })
}
