import { http } from '@/lib/http'
import type { BaseQuery, PaginationResponse } from '@/types/common'
import type { HoSoTraCuu } from '@/features/tai-co-so/types/tai-co-so'

const traCuuHoSoService = {
  timKiem: (params: BaseQuery) =>
    http.get<PaginationResponse<HoSoTraCuu>>('/api/tra-cuu-ho-so', { params: { ...params } }),
}

export default traCuuHoSoService
