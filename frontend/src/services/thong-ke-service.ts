import { http } from '@/lib/http'
import type { ThongKe, ThongKeQuery } from '@/types/thong-ke'

const thongKeService = {
  get: (params: ThongKeQuery) => http.get<ThongKe>('/api/quan-tri/thong-ke', { params: { ...params } }),
}

export default thongKeService
