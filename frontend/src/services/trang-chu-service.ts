import { http } from '@/lib/http'
import type { TrangChuTongQuan } from '@/types/trang-chu'

/** Số liệu công khai cho trang chủ. */
const trangChuService = {
  tongQuan: () => http.get<TrangChuTongQuan>('/api/trang-chu'),
}

export default trangChuService
