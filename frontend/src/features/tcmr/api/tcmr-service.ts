import { http } from '@/lib/http'
import type { DangKyDotRequest, DotTiem, HoSoTrongDot, KetQuaDangKyTcmr, LichTcmr } from '@/features/tcmr/types/tcmr'

const resource = '/api/tcmr'

/** Tiêm chủng mở rộng phía người dân. */
const tcmrService = {
  dotDangMo: () => http.get<DotTiem[]>(`${resource}/dot`),
  lichQuocGia: () => http.get<LichTcmr[]>(`${resource}/lich`),
  hoSoTrongDot: (maDot: string) => http.get<HoSoTrongDot[]>(`${resource}/dot/${maDot}/ho-so`),
  dangKy: (maDot: string, data: DangKyDotRequest) =>
    http.post<KetQuaDangKyTcmr>(`${resource}/dot/${maDot}/dang-ky`, data),
  huy: (maPhieu: string, lyDo?: string) => http.put<boolean>(`${resource}/phieu/${maPhieu}/huy`, { lyDo }),
}

export default tcmrService
