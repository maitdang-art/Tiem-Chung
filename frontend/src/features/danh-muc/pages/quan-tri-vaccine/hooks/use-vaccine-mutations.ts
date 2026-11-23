import { useBaseMutation } from '@/hooks/use-base-mutation'
import { VACCINE_KEYS } from '@/features/danh-muc/hooks/use-vaccine'
import vaccineService from '@/features/danh-muc/api/vaccine-service'
import type { LuuVaccineRequest } from '@/features/danh-muc/types/vaccine'

export function useVaccineMutations() {
  const invalidateQueries = [VACCINE_KEYS.all]

  const create = useBaseMutation({
    mutationFn: (data: LuuVaccineRequest) => vaccineService.create(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: LuuVaccineRequest }) => vaccineService.update(id, data),
    invalidateQueries,
  })
  const setTrangThai = useBaseMutation({
    mutationFn: ({ id, trangThai }: { id: string; trangThai: boolean }) => vaccineService.setTrangThai(id, trangThai),
    invalidateQueries,
  })
  const remove = useBaseMutation({ mutationFn: (id: string) => vaccineService.delete(id), invalidateQueries })
  const uploadHinhAnh = useBaseMutation({
    mutationFn: ({ id, file }: { id: string; file: File }) => vaccineService.uploadHinhAnh(id, file),
    invalidateQueries,
  })

  return { create, update, setTrangThai, remove, uploadHinhAnh }
}
