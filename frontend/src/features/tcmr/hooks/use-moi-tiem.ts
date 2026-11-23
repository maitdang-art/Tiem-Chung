import { useQuery } from '@tanstack/react-query'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import moiTiemService from '@/features/tcmr/api/moi-tiem-service'
import type { CapNhatLienHeMoiTiemRequest } from '@/features/tcmr/types/tcmr'

export const MOI_TIEM_KEYS = {
  all: ['moi-tiem'] as const,
  dot: ['moi-tiem', 'dot'] as const,
  xemTruoc: (maDot: string) => ['moi-tiem', 'xem-truoc', maDot] as const,
  canLienHe: (maDot: string) => ['moi-tiem', 'can-lien-he', maDot] as const,
}

/** Đợt đang mở (lễ tân: của cơ sở mình) kèm số đã mời / cần liên hệ. */
export function useDotMoiTiem() {
  return useQuery({ queryKey: MOI_TIEM_KEYS.dot, queryFn: async () => (await moiTiemService.dot()).data })
}

/** Đối tượng mời do Rule Engine tính – luôn lấy mới khi mở. */
export function useXemTruocMoiTiem(maDot: string | null) {
  return useQuery({
    queryKey: MOI_TIEM_KEYS.xemTruoc(maDot ?? ''),
    queryFn: async () => (await moiTiemService.xemTruoc(maDot!)).data,
    enabled: !!maDot,
    staleTime: 0,
  })
}

export function useCanLienHe(maDot: string | null) {
  return useQuery({
    queryKey: MOI_TIEM_KEYS.canLienHe(maDot ?? ''),
    queryFn: async () => (await moiTiemService.canLienHe(maDot!)).data,
    enabled: !!maDot,
  })
}

export function useMoiTiemMutations() {
  // Gửi mời làm thay đổi cả số liệu của danh sách đợt quản trị
  const invalidateQueries = [MOI_TIEM_KEYS.all, ['quan-tri', 'dot-tiem']]
  const gui = useBaseMutation({ mutationFn: (maDot: string) => moiTiemService.gui(maDot), invalidateQueries })
  const capNhatLienHe = useBaseMutation({
    mutationFn: ({ maMoiTiem, data }: { maMoiTiem: string; data: CapNhatLienHeMoiTiemRequest }) =>
      moiTiemService.capNhatLienHe(maMoiTiem, data),
    invalidateQueries,
  })
  return { gui, capNhatLienHe }
}
