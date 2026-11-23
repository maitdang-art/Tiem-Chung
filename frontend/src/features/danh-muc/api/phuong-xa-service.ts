import { http } from '@/lib/http'
import type { PhuongXa } from '@/features/danh-muc/types/phuong-xa'

const phuongXaService = {
  getAll: () => http.get<PhuongXa[]>('/api/phuong-xa'),
}

export default phuongXaService
