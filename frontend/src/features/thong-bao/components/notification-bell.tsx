import { BellOutlined } from '@ant-design/icons'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { App, Badge, Button } from 'antd'
import { useNavigate } from 'react-router'
import { useRealtimeEvent } from '@/hooks/use-realtime-event'
import { THONG_BAO_KEYS } from '@/features/thong-bao/hooks/use-thong-bao'
import { PATHS } from '@/app/routes/paths'
import thongBaoService from '@/features/thong-bao/api/thong-bao-service'
import type { ThongBao } from '@/features/thong-bao/types/thong-bao'

/** Chuông thông báo trên header: số chưa đọc + hiện popup khi có thông báo mới (SignalR). */
export function NotificationBell() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const { notification } = App.useApp()

  const { data: soChuaDoc = 0 } = useQuery({
    queryKey: THONG_BAO_KEYS.chuaDoc,
    queryFn: async () => (await thongBaoService.demChuaDoc()).data,
    refetchInterval: 60_000,
  })

  useRealtimeEvent<ThongBao>('thongBaoMoi', (tb) => {
    notification.info({ title: tb.tieuDe, description: tb.noiDung, placement: 'bottomRight' })
    void queryClient.invalidateQueries({ queryKey: THONG_BAO_KEYS.all })
  })

  return (
    <Badge count={soChuaDoc} size="small" offset={[-4, 4]}>
      <Button
        type="text"
        shape="circle"
        icon={<BellOutlined />}
        onClick={() => navigate(PATHS.THONG_BAO)}
        aria-label="Thông báo"
      />
    </Badge>
  )
}
