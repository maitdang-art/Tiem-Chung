import { http } from '@/lib/http'
import type { ChiTietCuocTroChuyen, CuocTroChuyen, GuiTinNhanResponse } from '@/features/tro-chuyen/types/chat-ai'

const resource = '/api/tro-chuyen'
const KHOA_PHIEN_KHACH = 'tc.phienKhach'
/** Dùng khi trình duyệt chặn localStorage. */
let phienTam: string | undefined

/**
 * Mã phiên ngẫu nhiên của trình duyệt – nhận diện khách chưa đăng nhập (gửi trong header X-Phien-Khach).
 * Vẫn gửi khi đã đăng nhập để backend nhận lại cuộc trò chuyện bắt đầu lúc còn là khách.
 */
function phienKhach(): string {
  try {
    const coSan = localStorage.getItem(KHOA_PHIEN_KHACH)
    if (coSan) return coSan
    const moi = crypto.randomUUID().replaceAll('-', '')
    localStorage.setItem(KHOA_PHIEN_KHACH, moi)
    return moi
  } catch {
    phienTam ??= crypto.randomUUID().replaceAll('-', '')
    return phienTam
  }
}

const options = () => ({ headers: { 'X-Phien-Khach': phienKhach() } })

/** Chat tư vấn phía người dân/khách. */
const troChuyenService = {
  tao: (maHoSo: string | null) => http.post<CuocTroChuyen>(resource, { maHoSo }, options()),
  getCuaToi: () => http.get<CuocTroChuyen[]>(resource, options()),
  getById: (id: string) => http.get<ChiTietCuocTroChuyen>(`${resource}/${id}`, options()),
  guiTinNhan: (id: string, noiDung: string) =>
    http.post<GuiTinNhanResponse>(`${resource}/${id}/tin-nhan`, { noiDung }, options()),
  gapNhanVien: (id: string) => http.post<CuocTroChuyen>(`${resource}/${id}/gap-nhan-vien`, {}, options()),
  doiHoSo: (id: string, maHoSo: string | null) =>
    http.put<CuocTroChuyen>(`${resource}/${id}/ho-so`, { maHoSo }, options()),
  danhDauDaDoc: (id: string) => http.put<boolean>(`${resource}/${id}/da-doc`, {}, options()),
}

export default troChuyenService
