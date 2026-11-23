import { useQuery, useQueryClient } from '@tanstack/react-query'
import { useCallback, useState } from 'react'
import { CHE_DO, SU_KIEN_CHAT, TRANG_THAI_CUOC } from '@/features/tro-chuyen/constants'
import { VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { useHoSoList } from '@/features/ho-so/hooks/use-ho-so'
import { useRealtimeEvent } from '@/hooks/use-realtime-event'
import troChuyenService from '@/features/tro-chuyen/api/tro-chuyen-service'
import type { ChiTietCuocTroChuyen, CuocTroChuyen, TinNhan } from '@/features/tro-chuyen/types/chat-ai'
import { ApiError } from '@/types/common'

export const TRO_CHUYEN_KEYS = {
  all: ['tro-chuyen'] as const,
  /** Mã cuộc trò chuyện đang mở – để mọi khung chat (nút nổi, trang /tu-van) dùng chung. */
  dangMo: ['tro-chuyen', 'dang-mo'] as const,
  detail: (id: string) => ['tro-chuyen', id] as const,
}

const KHOA_CUOC_TRO_CHUYEN = 'tc.cuocTroChuyen'

function docCuocDangMo(): string | null {
  try {
    return localStorage.getItem(KHOA_CUOC_TRO_CHUYEN)
  } catch {
    return null
  }
}

function luuCuocDangMo(id: string | null) {
  try {
    if (id) localStorage.setItem(KHOA_CUOC_TRO_CHUYEN, id)
    else localStorage.removeItem(KHOA_CUOC_TRO_CHUYEN)
  } catch {
    // Không lưu được thì chỉ mất khả năng mở lại cuộc trò chuyện sau khi tải lại trang
  }
}

/**
 * Trạng thái chat tư vấn phía người dân/khách – dùng chung cho nút chat nổi và trang /tu-van.
 * Cuộc trò chuyện đang mở được nhớ trong localStorage; khách đăng nhập sau vẫn tiếp tục được cuộc trò chuyện cũ.
 */
export function useTroChuyen() {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const laNguoiDan = user?.vaiTro === VAI_TRO.NGUOI_DAN
  const { data: maCuoc = null } = useQuery({
    queryKey: TRO_CHUYEN_KEYS.dangMo,
    queryFn: docCuocDangMo,
    staleTime: Infinity,
    initialData: docCuocDangMo,
  })
  const [hoSoChon, setHoSoChon] = useState<string | null>(null)
  const [dangGui, setDangGui] = useState<string | null>(null)

  const setMaCuoc = useCallback(
    (id: string | null) => {
      luuCuocDangMo(id)
      queryClient.setQueryData(TRO_CHUYEN_KEYS.dangMo, id)
    },
    [queryClient],
  )

  const hoSo = useHoSoList(laNguoiDan)

  const chiTiet = useQuery({
    queryKey: TRO_CHUYEN_KEYS.detail(maCuoc ?? ''),
    queryFn: async () => {
      try {
        return (await troChuyenService.getById(maCuoc!)).data
      } catch (e) {
        // Cuộc trò chuyện của phiên/tài khoản khác (đăng xuất, đổi tài khoản) -> bắt đầu lại
        if (e instanceof ApiError && e.statusCode === 404) setMaCuoc(null)
        throw e
      }
    },
    enabled: !!maCuoc,
    retry: false,
  })

  const capNhat = (id: string, thayDoi: (cu: ChiTietCuocTroChuyen | undefined) => ChiTietCuocTroChuyen | undefined) =>
    queryClient.setQueryData<ChiTietCuocTroChuyen>(TRO_CHUYEN_KEYS.detail(id), thayDoi)

  const themTin = (id: string, moi: TinNhan[]) =>
    capNhat(id, (cu) =>
      cu
        ? {
            ...cu,
            tinNhan: [...cu.tinNhan, ...moi.filter((t) => !cu.tinNhan.some((x) => x.maTinNhan === t.maTinNhan))],
          }
        : cu,
    )

  const datThongTin = (thongTin: CuocTroChuyen) =>
    capNhat(thongTin.maCuocTroChuyen, (cu) => (cu ? { ...cu, thongTin } : { thongTin, tinNhan: [] }))

  /** Tạo cuộc trò chuyện nếu chưa có (hoặc cuộc cũ đã đóng). */
  const damBaoCuocTroChuyen = async (): Promise<string> => {
    const hienTai = chiTiet.data?.thongTin
    if (maCuoc && hienTai && hienTai.trangThai !== TRANG_THAI_CUOC.DA_DONG) return maCuoc
    const moi = (await troChuyenService.tao(laNguoiDan ? hoSoChon : null)).data
    datThongTin(moi)
    setMaCuoc(moi.maCuocTroChuyen)
    return moi.maCuocTroChuyen
  }

  const gui = useBaseMutation({
    mutationFn: async (noiDung: string) => troChuyenService.guiTinNhan(await damBaoCuocTroChuyen(), noiDung),
    successMessage: false,
    onSuccess: (kq) => {
      themTin(kq.cuocTroChuyen.maCuocTroChuyen, kq.traLoi ? [kq.tinNhan, kq.traLoi] : [kq.tinNhan])
      datThongTin(kq.cuocTroChuyen)
    },
  })

  const gapNhanVien = useBaseMutation({
    mutationFn: async () => troChuyenService.gapNhanVien(await damBaoCuocTroChuyen()),
    onSuccess: datThongTin,
  })

  const doiHoSo = useBaseMutation({
    mutationFn: (maHoSo: string | null) => troChuyenService.doiHoSo(maCuoc!, maHoSo),
    successMessage: false,
    onSuccess: datThongTin,
  })

  const daDoc = useBaseMutation({
    mutationFn: (id: string) => troChuyenService.danhDauDaDoc(id),
    successMessage: false,
    onSuccess: (_, id) =>
      capNhat(
        id,
        (cu) =>
          cu && {
            thongTin: { ...cu.thongTin, soTinChuaDoc: 0 },
            tinNhan: cu.tinNhan.map((t) => ({ ...t, daDoc: true })),
          },
      ),
  })

  // Tin của nhân viên và thay đổi trạng thái được đẩy qua SignalR (chỉ khi đã đăng nhập)
  useRealtimeEvent<TinNhan>(SU_KIEN_CHAT.TIN_NHAN_MOI, (t) => {
    if (t.maCuocTroChuyen === maCuoc) themTin(t.maCuocTroChuyen, [t])
  })
  useRealtimeEvent<CuocTroChuyen>(SU_KIEN_CHAT.CAP_NHAT_CUOC_TRO_CHUYEN, (c) => {
    if (c.maCuocTroChuyen === maCuoc) {
      // Sự kiện gửi cho người dân có số chưa đọc tính theo tin của nhân viên
      capNhat(c.maCuocTroChuyen, (cu) => (cu ? { ...cu, thongTin: c } : cu))
    }
  })

  const guiTin = (noiDung: string) => {
    const text = noiDung.trim()
    if (!text || gui.isPending) return
    setDangGui(text)
    gui.mutate(text, { onSettled: () => setDangGui(null) })
  }

  const chonHoSo = (maHoSo: string | null) => {
    setHoSoChon(maHoSo)
    const hienTai = chiTiet.data?.thongTin
    if (maCuoc && hienTai && hienTai.trangThai !== TRANG_THAI_CUOC.DA_DONG) doiHoSo.mutate(maHoSo)
  }

  const thongTin = chiTiet.data?.thongTin ?? null
  const dangMo = thongTin && thongTin.trangThai !== TRANG_THAI_CUOC.DA_DONG

  return {
    user,
    laNguoiDan,
    thongTin,
    tinNhan: chiTiet.data?.tinNhan ?? [],
    dangTai: chiTiet.isLoading,
    dangGui,
    dangChoAi: gui.isPending && (!thongTin || thongTin.cheDo === CHE_DO.AI),
    guiTin,
    gapNhanVien: () => gapNhanVien.mutate(),
    dangGapNhanVien: gapNhanVien.isPending,
    cuocMoi: () => {
      setMaCuoc(null)
      setHoSoChon(null)
    },
    dsHoSo: hoSo.data ?? [],
    maHoSo: dangMo ? thongTin.maHoSo : hoSoChon,
    chonHoSo,
    danhDauDaDoc: () => {
      if (maCuoc && (thongTin?.soTinChuaDoc ?? 0) > 0 && !daDoc.isPending) daDoc.mutate(maCuoc)
    },
  }
}

export type TroChuyenState = ReturnType<typeof useTroChuyen>
