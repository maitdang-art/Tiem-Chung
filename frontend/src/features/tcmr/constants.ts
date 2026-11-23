/**
 * Quy tắc hiển thị của module tiêm chủng mở rộng (khớp TcmrConstants.cs ở backend).
 * Nhãn/màu trạng thái đợt dùng TRANG_THAI_DOT trong constants/status.ts.
 */

/** Trạng thái đợt được phép chuyển tới từ mỗi trạng thái. */
export const CHUYEN_TRANG_THAI_DOT: Record<string, string[]> = {
  SAP_DIEN_RA: ['DANG_DIEN_RA', 'TAM_DUNG', 'DA_HUY'],
  DANG_DIEN_RA: ['TAM_DUNG', 'DA_KET_THUC', 'DA_HUY'],
  TAM_DUNG: ['SAP_DIEN_RA', 'DANG_DIEN_RA', 'DA_KET_THUC', 'DA_HUY'],
  DA_KET_THUC: [],
  DA_HUY: [],
}

/** Tên thao tác chuyển sang trạng thái tương ứng. */
export const THAO_TAC_TRANG_THAI_DOT: Record<string, string> = {
  SAP_DIEN_RA: 'Mở lại (sắp diễn ra)',
  DANG_DIEN_RA: 'Bắt đầu tiêm',
  TAM_DUNG: 'Tạm dừng',
  DA_KET_THUC: 'Kết thúc đợt',
  DA_HUY: 'Hủy đợt',
}

/** Trạng thái đợt bắt buộc nhập lý do. */
export const TRANG_THAI_DOT_CAN_LY_DO = ['TAM_DUNG', 'DA_HUY']

/** Đợt còn sửa được. */
export const TRANG_THAI_DOT_SUA_DUOC = ['SAP_DIEN_RA', 'DANG_DIEN_RA', 'TAM_DUNG']
