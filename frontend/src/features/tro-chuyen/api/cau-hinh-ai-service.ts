import { http } from '@/lib/http'
import type { CauHinhAi, LuuCauHinhAiRequest } from '@/features/tro-chuyen/types/chat-ai'

const resource = '/api/quan-tri/cau-hinh-ai'

const cauHinhAiService = {
  getAll: () => http.get<CauHinhAi[]>(resource),
  create: (data: LuuCauHinhAiRequest) => http.post<string>(resource, data),
  update: (id: string, data: LuuCauHinhAiRequest) => http.put<boolean>(`${resource}/${id}`, data),
  kichHoat: (id: string) => http.put<boolean>(`${resource}/${id}/kich-hoat`),
  delete: (id: string) => http.del<boolean>(`${resource}/${id}`),
}

export default cauHinhAiService
