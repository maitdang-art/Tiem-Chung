import { useQuery } from '@tanstack/react-query'
import dayjs from 'dayjs'
import { SO_NGAY_XEM_KHUNG_GIO } from '@/features/dat-lich/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { GIO_TIEM_KEYS } from '@/features/dat-lich/hooks/use-gio-tiem'
import { PHIEU_CUA_TOI_KEYS } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import datLichService from '@/features/dat-lich/api/dat-lich-service'
import type { CoSoDatLich, DatLichRequest, DatLichResponse, KhungGioTrong } from '@/features/dat-lich/types/dat-lich'
import { toDateOnly } from '@/utils/format'

/** Cơ sở + khung giờ người dân đã chọn ở bước 2. */
export interface LichDaChon {
  coSo: CoSoDatLich
  khungGio: KhungGioTrong
}

export const DAT_LICH_KEYS = {
  all: ['dat-lich'] as const,
  coSo: ['dat-lich', 'co-so'] as const,
  khungGio: (maCoSo: string, tuNgay: string) => ['dat-lich', 'khung-gio', maCoSo, tuNgay] as const,
}

/** Cơ sở còn khung giờ trống. */
export function useCoSoDatLich() {
  return useQuery({ queryKey: DAT_LICH_KEYS.coSo, queryFn: async () => (await datLichService.coSo()).data })
}

/** Khung giờ của cơ sở từ ngày tuNgay (YYYY-MM-DD) trong SO_NGAY_XEM_KHUNG_GIO ngày. */
export function useKhungGio(maCoSo: string | undefined, tuNgay: string) {
  return useQuery({
    queryKey: DAT_LICH_KEYS.khungGio(maCoSo ?? '', tuNgay),
    queryFn: async () => {
      const denNgay = toDateOnly(dayjs(tuNgay).add(SO_NGAY_XEM_KHUNG_GIO - 1, 'day'))
      return (await datLichService.khungGio(maCoSo!, { tuNgay, denNgay })).data
    },
    enabled: !!maCoSo,
  })
}

export function useDatLichMutation(onSuccess: (kq: DatLichResponse) => void) {
  return useBaseMutation({
    mutationFn: (data: DatLichRequest) => datLichService.datLich(data),
    // Làm mới cả khung giờ: nếu vừa hết chỗ, người dân thấy ngay số chỗ mới khi quay lại bước chọn lịch
    invalidateQueries: [GIO_TIEM_KEYS.all, PHIEU_CUA_TOI_KEYS.all, DAT_LICH_KEYS.all],
    onSuccess,
  })
}
