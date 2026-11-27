import { useQuery, useQueryClient } from '@tanstack/react-query'
import { HubConnectionState } from '@microsoft/signalr'
import { App } from 'antd'
import { useEffect } from 'react'
import { HUB_METHOD, SU_KIEN_CHAT } from '@/features/tro-chuyen/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { useRealtimeEvent } from '@/hooks/use-realtime-event'
import { getConnection, onDaKetNoi } from '@/lib/realtime'
import tuVanService from '@/features/tro-chuyen/api/tu-van-service'
import type { CuocTroChuyen, CuocTroChuyenQuery, TinNhan } from '@/features/tro-chuyen/types/chat-ai'

export const TU_VAN_KEYS = {
  all: ['tu-van'] as const,
  list: (query: CuocTroChuyenQuery) => ['tu-van', 'list', query] as const,
  detail: (id: string) => ['tu-van', 'detail', id] as const,
}

/** Danh sách yêu cầu tư vấn, tự làm mới khi có yêu cầu mới/thay đổi qua SignalR. */
export function useDanhSachTuVan(query: CuocTroChuyenQuery) {
  const queryClient = useQueryClient()
  const { notification } = App.useApp()

  useRealtimeEvent<CuocTroChuyen>(SU_KIEN_CHAT.YEU_CAU_HO_TRO, (c) => {
    notification.info({
      title: 'Yêu cầu tư vấn mới',
      description: `${c.tenNguoiDung ?? 'Người dân'} cần gặp nhân viên tư vấn.`,
      placement: 'bottomRight',
    })
    void queryClient.invalidateQueries({ queryKey: TU_VAN_KEYS.all })
  })
  useRealtimeEvent<CuocTroChuyen>(SU_KIEN_CHAT.CAP_NHAT_CUOC_TRO_CHUYEN, (c) => {
    void queryClient.invalidateQueries({ queryKey: ['tu-van', 'list'] })
    void queryClient.invalidateQueries({ queryKey: TU_VAN_KEYS.detail(c.maCuocTroChuyen) })
  })

  return useQuery({
    queryKey: TU_VAN_KEYS.list(query),
    queryFn: async () => (await tuVanService.getAll(query)).data,
    refetchInterval: 60_000,
  })
}

/** Một cuộc trò chuyện đang mở ở bàn tư vấn: lịch sử + thao tác tiếp nhận/gửi/đóng. */
export function useCuocTuVan(id: string | null) {
  const queryClient = useQueryClient()
  const key = TU_VAN_KEYS.detail(id ?? '')

  const chiTiet = useQuery({
    queryKey: key,
    queryFn: async () => (await tuVanService.getById(id!)).data,
    enabled: !!id,
  })

  // Vào nhóm SignalR của cuộc trò chuyện để nhận tin nhắn ngay khi người dân gửi. Vào lại mỗi khi kết nối sẵn sàng:
  // mở trang lúc kết nối chưa xong, hoặc nối lại sau khi mất mạng (mã kết nối mới, nhóm cũ không còn)
  useEffect(() => {
    if (!id) return
    const thamGia = () => {
      const conn = getConnection()
      if (conn.state === HubConnectionState.Connected) void conn.invoke(HUB_METHOD.THAM_GIA, id).catch(() => undefined)
    }
    thamGia()
    const huyNghe = onDaKetNoi(thamGia)
    return () => {
      huyNghe()
      const conn = getConnection()
      if (conn.state === HubConnectionState.Connected) void conn.invoke(HUB_METHOD.ROI, id).catch(() => undefined)
    }
  }, [id])

  useRealtimeEvent<TinNhan>(SU_KIEN_CHAT.TIN_NHAN_MOI, (t) => {
    if (t.maCuocTroChuyen !== id) return
    queryClient.setQueryData<typeof chiTiet.data>(key, (cu) =>
      cu && !cu.tinNhan.some((x) => x.maTinNhan === t.maTinNhan) ? { ...cu, tinNhan: [...cu.tinNhan, t] } : cu,
    )
  })

  const invalidateQueries = [TU_VAN_KEYS.all]
  const tiepNhan = useBaseMutation({ mutationFn: (ma: string) => tuVanService.tiepNhan(ma), invalidateQueries })
  const dong = useBaseMutation({ mutationFn: (ma: string) => tuVanService.dong(ma), invalidateQueries })
  const gui = useBaseMutation({
    mutationFn: ({ ma, noiDung }: { ma: string; noiDung: string }) => tuVanService.guiTinNhan(ma, noiDung),
    invalidateQueries,
    successMessage: false,
  })
  const daDoc = useBaseMutation({
    mutationFn: (ma: string) => tuVanService.danhDauDaDoc(ma),
    invalidateQueries: [['tu-van', 'list']],
    successMessage: false,
  })

  return { chiTiet, tiepNhan, dong, gui, daDoc }
}
