import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { HANG_CHO_REFETCH_MS } from '@/features/tai-co-so/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import thuNganService from '@/features/tai-co-so/api/thu-ngan-service'
import tiepNhanService from '@/features/tai-co-so/api/tiep-nhan-service'
import type {
  DangKyTaiQuayRequest,
  PhieuTaiCoSoQuery,
  TaoHoSoTaiQuayRequest,
  ThuTienRequest,
} from '@/features/tai-co-so/types/tai-co-so'

export const TIEP_NHAN_KEYS = {
  all: ['tiep-nhan'] as const,
  list: (query: PhieuTaiCoSoQuery) => ['tiep-nhan', 'list', query] as const,
  dem: (ngay?: string, filter?: string) => ['tiep-nhan', 'dem', ngay, filter] as const,
  hoaDon: (maPhieu: string) => ['tiep-nhan', 'hoa-don', maPhieu] as const,
  khungGioHomNay: ['tiep-nhan', 'khung-gio-hom-nay'] as const,
}

export function usePhieuTiepNhan(query: PhieuTaiCoSoQuery) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.list(query),
    queryFn: async () => (await tiepNhanService.getAll(query)).data,
    placeholderData: keepPreviousData,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function useDemTheoTrangThai(ngay?: string, filter?: string) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.dem(ngay, filter),
    queryFn: async () => (await tiepNhanService.demTheoTrangThai({ ngay, filter })).data,
    refetchInterval: HANG_CHO_REFETCH_MS,
  })
}

export function useHoaDon(maPhieu: string | null) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.hoaDon(maPhieu ?? ''),
    queryFn: async () => (await thuNganService.getHoaDon(maPhieu!)).data,
    enabled: !!maPhieu,
    retry: false,
  })
}

/** Khung giờ hôm nay của cơ sở (kèm số chỗ còn lại) – dùng khi đăng ký tại quầy. */
export function useKhungGioHomNay(enabled = true) {
  return useQuery({
    queryKey: TIEP_NHAN_KEYS.khungGioHomNay,
    queryFn: async () => (await tiepNhanService.khungGioHomNay()).data,
    enabled,
  })
}

export function useTiepNhanMutations() {
  const invalidateQueries = [TIEP_NHAN_KEYS.all]

  const huy = useBaseMutation({
    mutationFn: ({ id, lyDo }: { id: string; lyDo: string }) => tiepNhanService.huy(id, lyDo),
    invalidateQueries,
  })
  const taoHoSo = useBaseMutation({ mutationFn: (data: TaoHoSoTaiQuayRequest) => tiepNhanService.taoHoSo(data) })
  const dangKy = useBaseMutation({
    mutationFn: (data: DangKyTaiQuayRequest) => tiepNhanService.dangKy(data),
    invalidateQueries,
  })
  const checkIn = useBaseMutation({ mutationFn: (id: string) => tiepNhanService.checkIn(id), invalidateQueries })
  const thuTien = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: ThuTienRequest }) => thuNganService.thuTien(id, data),
    invalidateQueries,
  })
  const lapHoaDon = useBaseMutation({
    mutationFn: ({ id, thueSuat }: { id: string; thueSuat: number }) => thuNganService.lapHoaDon(id, thueSuat),
    invalidateQueries,
  })

  return { huy, taoHoSo, dangKy, checkIn, thuTien, lapHoaDon }
}
