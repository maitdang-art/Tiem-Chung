import { http } from '@/lib/http'
import type { DoanTriThuc, TaiLieuAi, TaiLieuAiQuery, TaoTaiLieuAiRequest } from '@/features/tro-chuyen/types/chat-ai'
import type { PaginationResponse } from '@/types/common'

const resource = '/api/quan-tri/tai-lieu-ai'

/** Kho tri thức AI (quản trị). */
const taiLieuAiService = {
  getAll: (params: TaiLieuAiQuery) => http.get<PaginationResponse<TaiLieuAi>>(resource, { params: { ...params } }),
  create: ({ tenTaiLieu, loaiTaiLieu, file }: TaoTaiLieuAiRequest) => {
    const form = new FormData()
    form.append('tenTaiLieu', tenTaiLieu)
    form.append('loaiTaiLieu', loaiTaiLieu)
    form.append('file', file)
    return http.post<string>(resource, form)
  },
  doiTrangThai: (id: string, trangThai: boolean) => http.put<boolean>(`${resource}/${id}/trang-thai`, { trangThai }),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
  napMau: () => http.post<number>(`${resource}/nap-mau`),
  timThu: (cauHoi: string) => http.get<DoanTriThuc[]>(`${resource}/tim-thu`, { params: { cauHoi } }),
}

export default taiLieuAiService
