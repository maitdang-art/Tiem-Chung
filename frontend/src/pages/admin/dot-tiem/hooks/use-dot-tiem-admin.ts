import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import dotTiemService from '@/services/dot-tiem-service'
import type { DangKyDotQuery, DoiTrangThaiDotRequest, DotTiemQuery, LuuDotTiemRequest } from '@/types/tcmr'

export const DOT_TIEM_ADMIN_KEYS = {
  all: ['quan-tri', 'dot-tiem'] as const,
  list: (query: DotTiemQuery) => ['quan-tri', 'dot-tiem', 'list', query] as const,
  coSo: ['quan-tri', 'dot-tiem', 'co-so'] as const,
  dangKy: (id: string, query: DangKyDotQuery) => ['quan-tri', 'dot-tiem', id, 'dang-ky', query] as const,
  moiTiem: (id: string) => ['quan-tri', 'dot-tiem', id, 'moi-tiem'] as const,
}

export function useDotTiemList(query: DotTiemQuery) {
  return useQuery({
    queryKey: DOT_TIEM_ADMIN_KEYS.list(query),
    queryFn: async () => (await dotTiemService.getAll(query)).data,
    placeholderData: keepPreviousData,
  })
}

export function useCoSoLuaChon() {
  return useQuery({ queryKey: DOT_TIEM_ADMIN_KEYS.coSo, queryFn: async () => (await dotTiemService.coSo()).data })
}

export function useDangKyDot(id: string | null, query: DangKyDotQuery) {
  return useQuery({
    queryKey: DOT_TIEM_ADMIN_KEYS.dangKy(id ?? '', query),
    queryFn: async () => (await dotTiemService.dangKy(id!, query)).data,
    enabled: !!id,
    placeholderData: keepPreviousData,
  })
}

/** Danh sách mời tiêm do Rule Engine tính – luôn lấy mới khi mở. */
export function useXemTruocMoiTiem(id: string | null) {
  return useQuery({
    queryKey: DOT_TIEM_ADMIN_KEYS.moiTiem(id ?? ''),
    queryFn: async () => (await dotTiemService.xemTruocMoiTiem(id!)).data,
    enabled: !!id,
    staleTime: 0,
  })
}

export function useDotTiemMutations() {
  const invalidateQueries = [DOT_TIEM_ADMIN_KEYS.all]

  const create = useBaseMutation({ mutationFn: (data: LuuDotTiemRequest) => dotTiemService.create(data), invalidateQueries })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuDotTiemRequest }) => dotTiemService.update(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => dotTiemService.delete(id), invalidateQueries })
  const doiTrangThai = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: DoiTrangThaiDotRequest }) => dotTiemService.doiTrangThai(id, data),
    invalidateQueries,
  })
  const guiMoiTiem = useBaseMutation({ mutationFn: (id: string) => dotTiemService.guiMoiTiem(id), invalidateQueries })

  return { create, update, remove, doiTrangThai, guiMoiTiem }
}
