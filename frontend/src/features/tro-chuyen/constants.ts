import type { StatusMap } from '@/constants/status'

/** Tên sự kiện SignalR của chat (khớp Domain/Constants/ChatAiConstants.cs – SuKienChat). */
export const SU_KIEN_CHAT = {
  YEU_CAU_HO_TRO: 'yeuCauHoTro',
  TIN_NHAN_MOI: 'tinNhanMoi',
  CAP_NHAT_CUOC_TRO_CHUYEN: 'cuocTroChuyenCapNhat',
} as const

/** Method của AppHub để nhận tin nhắn của một cuộc trò chuyện. */
export const HUB_METHOD = {
  THAM_GIA: 'ThamGiaCuocTroChuyen',
  ROI: 'RoiCuocTroChuyen',
} as const

/** Giá trị CuocTroChuyen.cheDo / trangThai (nhãn + màu ở CHE_DO_CHAT, TRANG_THAI_CHAT trong status.ts). */
export const CHE_DO = { AI: 'AI', NHAN_VIEN: 'NHAN_VIEN' } as const

export const TRANG_THAI_CUOC = {
  DANG_CHAT_AI: 'DANG_CHAT_AI',
  CHO_NHAN_VIEN: 'CHO_NHAN_VIEN',
  DANG_HO_TRO: 'DANG_HO_TRO',
  DA_DONG: 'DA_DONG',
} as const

export const LOAI_NGUOI_GUI = {
  NGUOI_DUNG: 'NGUOI_DUNG',
  AI: 'AI',
  NHAN_VIEN: 'NHAN_VIEN',
} as const

export const TEN_LOAI_NGUOI_GUI: StatusMap = {
  NGUOI_DUNG: { label: 'Người dân', color: 'default' },
  AI: { label: 'Trợ lý AI', color: 'purple' },
  NHAN_VIEN: { label: 'Nhân viên', color: 'blue' },
}

/** Khớp GioiHanChat.DoDaiTinNhan ở backend. */
export const DO_DAI_TIN_NHAN_TOI_DA = 1000

export const LOI_NHAC_THAM_KHAO =
  'Thông tin AI chỉ mang tính tham khảo, không thay thế khám sàng lọc và tư vấn của cán bộ y tế.'

export const LOI_CHAO =
  'Xin chào! Tôi là trợ lý tư vấn tiêm chủng của thành phố Đà Nẵng. Bạn có thể hỏi về vaccine, lịch tiêm, ' +
  'phản ứng sau tiêm… Khi cần, bấm **Gặp nhân viên** để được tư vấn trực tiếp.'

export const GOI_Y_CAU_HOI = [
  'Lịch tiêm chủng mở rộng cho trẻ gồm những mũi nào?',
  'Sau tiêm cần theo dõi những gì?',
  'Vắc xin 6 trong 1 giá bao nhiêu?',
  'Bé bị sốt nhẹ sau tiêm có sao không?',
]

export const GOI_Y_CO_HO_SO = 'Theo lịch, người này sắp tới cần tiêm mũi nào?'

/** Gợi ý mã mô hình khi tạo cấu hình AI (vẫn nhập tay được). */
export const MO_HINH_AI_GOI_Y = [
  { value: 'claude-opus-5-5', label: 'claude-opus-5-5 – Claude Opus 5.5 (mạnh nhất, mặc định)' },
  { value: 'claude-sonnet-5-5', label: 'claude-sonnet-5-5 – Claude Sonnet 5.5 (nhanh, cân bằng)' },
  { value: 'claude-haiku-5-5', label: 'claude-haiku-5-5 – Claude Haiku 5.5 (rẻ, nhanh nhất)' },
]
