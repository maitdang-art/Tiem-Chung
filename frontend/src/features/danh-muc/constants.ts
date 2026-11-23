import type { StatusMap } from '@/constants/status'

/** Nhãn + màu vai trò tài khoản (tên lấy từ TEN_VAI_TRO). */
export const VAI_TRO_TAG: StatusMap = {
  NGUOI_DAN: { label: 'Người dân', color: 'default' },
  LE_TAN_THU_NGAN: { label: 'Lễ tân & Thu ngân', color: 'cyan' },
  BAC_SI: { label: 'Bác sĩ sàng lọc', color: 'blue' },
  DIEU_DUONG: { label: 'Điều dưỡng tiêm', color: 'purple' },
  QUAN_TRI_VIEN: { label: 'Quản trị viên', color: 'red' },
}

export const TRANG_THAI_HOAT_DONG: StatusMap = {
  true: { label: 'Đang hoạt động', color: 'green' },
  false: { label: 'Đã ngừng', color: 'default' },
}

/** Mốc tuổi gợi ý cho bộ lọc vaccine (giá trị tính bằng tháng). */
export const MOC_TUOI = [
  { value: 0, label: 'Sơ sinh' },
  { value: 2, label: '2 tháng' },
  { value: 6, label: '6 tháng' },
  { value: 12, label: '12 tháng' },
  { value: 24, label: '2 tuổi' },
  { value: 60, label: '5 tuổi' },
  { value: 108, label: '9 tuổi' },
  { value: 216, label: '18 tuổi' },
  { value: 600, label: 'Người lớn (50 tuổi)' },
]

/** 0 = Chủ nhật … 6 = Thứ 7 (DayOfWeek). */
export const THU_TRONG_TUAN = [
  { value: 1, label: 'Thứ 2' },
  { value: 2, label: 'Thứ 3' },
  { value: 3, label: 'Thứ 4' },
  { value: 4, label: 'Thứ 5' },
  { value: 5, label: 'Thứ 6' },
  { value: 6, label: 'Thứ 7' },
  { value: 0, label: 'Chủ nhật' },
]

/** Khớp Domain/Constants/DanhMucConstants.cs */
export const ANH_VACCINE = {
  accept: '.jpg,.jpeg,.png,.webp',
  types: ['image/jpeg', 'image/png', 'image/webp'],
  dungLuongToiDa: 2 * 1024 * 1024,
}

export const CANH_BAO_KHO = { soNgaySapHetHan: 30, tonThap: 20 }
