import { http } from '@/lib/http'
import type { VaccineQuanTam } from '@/types/vaccine-quan-tam'

const resource = '/api/vaccine-quan-tam'

const vaccineQuanTamService = {
  getAll: () => http.get<VaccineQuanTam[]>(resource),
  /** Bật/tắt quan tâm; data = true nếu đang quan tâm sau thao tác. */
  doiTrangThai: (maVaccine: string) => http.post<boolean>(`${resource}/${maVaccine}`),
}

export default vaccineQuanTamService
