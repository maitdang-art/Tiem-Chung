import { useBaseMutation } from '@/hooks/use-base-mutation'
import { DANH_MUC_KEYS } from '@/features/danh-muc/hooks/use-danh-muc'
import danhMucService from '@/features/danh-muc/api/danh-muc-service'
import type { LuuHangSanXuatRequest, LuuNhomBenhRequest } from '@/features/danh-muc/types/danh-muc'

export function useHangMutations() {
  const invalidateQueries = [DANH_MUC_KEYS.hangSanXuat]

  const create = useBaseMutation({
    mutationFn: (data: LuuHangSanXuatRequest) => danhMucService.createHang(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuHangSanXuatRequest }) => danhMucService.updateHang(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => danhMucService.deleteHang(id), invalidateQueries })

  return { create, update, remove }
}

export function useNhomBenhMutations() {
  const invalidateQueries = [DANH_MUC_KEYS.nhomBenh]

  const create = useBaseMutation({
    mutationFn: (data: LuuNhomBenhRequest) => danhMucService.createNhomBenh(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuNhomBenhRequest }) => danhMucService.updateNhomBenh(id, data),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => danhMucService.deleteNhomBenh(id), invalidateQueries })

  return { create, update, remove }
}
