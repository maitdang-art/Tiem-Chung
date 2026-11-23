import { useQuery } from '@tanstack/react-query'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import quanTriKhungGioService from '@/features/danh-muc/api/quan-tri-khung-gio-service'
import type { KhungGioQuery, SinhKhungGioRequest, TaoKhungGioRequest } from '@/features/danh-muc/types/danh-muc'

export const KHUNG_GIO_KEYS = {
  all: ['khung-gio', 'quan-tri'] as const,
  list: (query: KhungGioQuery) => ['khung-gio', 'quan-tri', query] as const,
}

export function useKhungGioList(query: KhungGioQuery | null) {
  return useQuery({
    queryKey: KHUNG_GIO_KEYS.list(query ?? { maCoSo: '' }),
    queryFn: async () => (await quanTriKhungGioService.getAll(query!)).data,
    enabled: !!query,
  })
}

export function useKhungGioMutations() {
  const invalidateQueries = [KHUNG_GIO_KEYS.all]

  const create = useBaseMutation({
    mutationFn: (d: TaoKhungGioRequest) => quanTriKhungGioService.create(d),
    invalidateQueries,
  })
  const sinhHangLoat = useBaseMutation({
    mutationFn: (d: SinhKhungGioRequest) => quanTriKhungGioService.sinhHangLoat(d),
    invalidateQueries,
  })
  const updateSucChua = useBaseMutation({
    mutationFn: ({ id, soLuongToiDa }: { id: string; soLuongToiDa: number }) =>
      quanTriKhungGioService.updateSucChua(id, soLuongToiDa),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => quanTriKhungGioService.delete(id), invalidateQueries })

  return { create, sinhHangLoat, updateSucChua, remove }
}

/** "HH:mm" (Dayjs/Select) -> "HH:mm:ss" (TimeOnly). */
export const toTimeOnly = (hhmm: string) => (hhmm.length === 5 ? `${hhmm}:00` : hhmm)
