import { http } from '@/lib/http'
import type {
  CapNhatLienHeMoiTiemRequest,
  DotMoiTiem,
  KetQuaMoiTiem,
  LienHeMoiTiem,
  XemTruocMoiTiem,
} from '@/features/tcmr/types/tcmr'

const resource = '/api/moi-tiem'

/** Mời tiêm chủng mở rộng (lễ tân trạm: đợt của cơ sở mình; quản trị viên: mọi đợt). */
const moiTiemService = {
  dot: () => http.get<DotMoiTiem[]>(`${resource}/dot`),
  xemTruoc: (maDot: string) => http.get<XemTruocMoiTiem>(`${resource}/dot/${maDot}`),
  gui: (maDot: string) => http.post<KetQuaMoiTiem>(`${resource}/dot/${maDot}/gui`),
  canLienHe: (maDot: string) => http.get<LienHeMoiTiem[]>(`${resource}/dot/${maDot}/can-lien-he`),
  capNhatLienHe: (maMoiTiem: string, data: CapNhatLienHeMoiTiemRequest) =>
    http.put<boolean>(`${resource}/${maMoiTiem}`, data),
}

export default moiTiemService
