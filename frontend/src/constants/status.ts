/**
 * Nhãn tiếng Việt + màu Tag cho mọi giá trị trạng thái/loại lưu ở backend
 * (khớp Domain/Constants/HangSo.cs và Phần 10 của mo_ta_co_so_du_lieu.md).
 * Hiển thị bằng <StatusTag map={TRANG_THAI_PHIEU} value={...} />.
 */
export interface StatusInfo {
  label: string
  color: string
}

export type StatusMap = Record<string, StatusInfo>

export const TRANG_THAI_TAI_KHOAN: StatusMap = {
  CHUA_KICH_HOAT: { label: 'Chưa kích hoạt', color: 'default' },
  HOAT_DONG: { label: 'Hoạt động', color: 'green' },
  BI_KHOA: { label: 'Bị khóa', color: 'red' },
}

export const QUAN_HE: StatusMap = {
  BAN_THAN: { label: 'Bản thân', color: 'blue' },
  CON: { label: 'Con', color: 'cyan' },
  CHA_ME: { label: 'Cha/Mẹ', color: 'purple' },
  VO_CHONG: { label: 'Vợ/Chồng', color: 'magenta' },
  KHAC: { label: 'Khác', color: 'default' },
}

export const GIOI_TINH: StatusMap = {
  NAM: { label: 'Nam', color: 'blue' },
  NU: { label: 'Nữ', color: 'pink' },
}

export const LOAI_CHUONG_TRINH: StatusMap = {
  TCMR: { label: 'Tiêm chủng mở rộng', color: 'green' },
  DICH_VU: { label: 'Dịch vụ', color: 'blue' },
}

export const TRANG_THAI_DOT: StatusMap = {
  SAP_DIEN_RA: { label: 'Sắp diễn ra', color: 'blue' },
  DANG_DIEN_RA: { label: 'Đang diễn ra', color: 'green' },
  TAM_DUNG: { label: 'Tạm dừng', color: 'orange' },
  DA_KET_THUC: { label: 'Đã kết thúc', color: 'default' },
  DA_HUY: { label: 'Đã hủy', color: 'red' },
}

export const NGUON_CAP: StatusMap = {
  NHA_NUOC_CAP: { label: 'Nhà nước cấp', color: 'green' },
  MUA: { label: 'Mua', color: 'blue' },
}

/** Đơn vị tính của vaccine / lô (lọ, bơm tiêm nạp sẵn…). */
export const DON_VI_TINH: StatusMap = {
  LO: { label: 'Lọ', color: 'default' },
  BOM_TIEM: { label: 'Bơm tiêm nạp sẵn', color: 'default' },
  ONG: { label: 'Ống', color: 'default' },
  TUYP: { label: 'Tuýp', color: 'default' },
}

/** Đường dùng của vaccine – quyết định vị trí tiêm hợp lệ. */
export const DUONG_DUNG: StatusMap = {
  TIEM_BAP: { label: 'Tiêm bắp', color: 'blue' },
  TIEM_DUOI_DA: { label: 'Tiêm dưới da', color: 'cyan' },
  TIEM_TRONG_DA: { label: 'Tiêm trong da', color: 'purple' },
  UONG: { label: 'Uống', color: 'green' },
}

export const TRANG_THAI_PHIEU: StatusMap = {
  DA_DAT_LICH: { label: 'Đã đặt lịch', color: 'blue' },
  CHO_KHAM: { label: 'Chờ khám', color: 'cyan' },
  CHO_TIEM: { label: 'Chờ tiêm', color: 'geekblue' },
  TAM_HOAN: { label: 'Tạm hoãn', color: 'orange' },
  HOAN_THANH: { label: 'Hoàn thành', color: 'green' },
  DA_HUY: { label: 'Đã hủy', color: 'default' },
  QUA_HAN: { label: 'Quá hạn', color: 'red' },
}

export const TRANG_THAI_THANH_TOAN_PHIEU: StatusMap = {
  CHUA_THANH_TOAN: { label: 'Chưa thanh toán', color: 'gold' },
  DA_THANH_TOAN: { label: 'Đã thanh toán', color: 'green' },
  HOAN_TIEN: { label: 'Đã hoàn tiền', color: 'purple' },
  MIEN_PHI: { label: 'Miễn phí', color: 'cyan' },
}

export const TRANG_THAI_CHI_TIET: StatusMap = {
  CHO_TIEM: { label: 'Chờ tiêm', color: 'default' },
  DUOC_CHI_DINH: { label: 'Được chỉ định', color: 'blue' },
  TAM_HOAN: { label: 'Tạm hoãn', color: 'orange' },
  CHONG_CHI_DINH: { label: 'Chống chỉ định', color: 'red' },
  DA_TIEM: { label: 'Đã tiêm', color: 'green' },
  DA_HUY: { label: 'Đã hủy', color: 'default' },
}

export const PHUONG_THUC_THANH_TOAN: StatusMap = {
  VNPAY: { label: 'VNPay', color: 'blue' },
  TIEN_MAT: { label: 'Tiền mặt', color: 'green' },
  CHUYEN_KHOAN: { label: 'Chuyển khoản', color: 'cyan' },
  THE: { label: 'Thẻ', color: 'purple' },
}

export const TRANG_THAI_THANH_TOAN: StatusMap = {
  DANG_XU_LY: { label: 'Đang xử lý', color: 'gold' },
  THANH_CONG: { label: 'Thành công', color: 'green' },
  THAT_BAI: { label: 'Thất bại', color: 'red' },
  DA_HOAN_TIEN: { label: 'Đã hoàn tiền', color: 'purple' },
}

export const KET_LUAN_KHAM: StatusMap = {
  DU_DIEU_KIEN: { label: 'Đủ điều kiện tiêm', color: 'green' },
  TAM_HOAN: { label: 'Tạm hoãn', color: 'orange' },
  CHONG_CHI_DINH: { label: 'Chống chỉ định', color: 'red' },
  CHUYEN_BENH_VIEN: { label: 'Chuyển bệnh viện', color: 'volcano' },
}

export const VI_TRI_TIEM: StatusMap = {
  BAP_TAY_TRAI: { label: 'Bắp tay trái', color: 'default' },
  BAP_TAY_PHAI: { label: 'Bắp tay phải', color: 'default' },
  DUI_TRAI: { label: 'Đùi trái', color: 'default' },
  DUI_PHAI: { label: 'Đùi phải', color: 'default' },
  UONG: { label: 'Uống', color: 'default' },
}

export const TRANG_THAI_LICH_SU: StatusMap = {
  DA_TIEM: { label: 'Đang theo dõi', color: 'blue' },
  HOAN_TAT: { label: 'Hoàn tất', color: 'green' },
  NHAP_TU_SO_CU: { label: 'Nhập từ sổ cũ', color: 'default' },
}

export const MUC_DO_PHAN_UNG: StatusMap = {
  THONG_THUONG: { label: 'Thông thường', color: 'gold' },
  NANG: { label: 'Nặng', color: 'red' },
}

/** Trạng thái mũi trong lịch tiêm đề xuất (Rule Engine). */
export const TRANG_THAI_MUI_DE_XUAT: StatusMap = {
  DA_TIEM: { label: 'Đã tiêm', color: 'green' },
  DEN_HAN: { label: 'Đến hạn', color: 'blue' },
  QUA_HAN: { label: 'Quá hạn', color: 'red' },
  CHUA_DEN_HAN: { label: 'Chưa đến hạn', color: 'default' },
}

export const LOAI_THONG_BAO: StatusMap = {
  KET_QUA_DUYET_DON: { label: 'Lịch hẹn', color: 'blue' },
  NHAC_LICH_TIEM: { label: 'Nhắc lịch tiêm', color: 'gold' },
  MOI_TIEM_TCMR: { label: 'Mời tiêm TCMR', color: 'green' },
  DAN_DO_SAU_TIEM: { label: 'Dặn dò sau tiêm', color: 'cyan' },
  DON_MOI: { label: 'Phiếu mới', color: 'geekblue' },
  YEU_CAU_HO_TRO_CHAT: { label: 'Yêu cầu hỗ trợ', color: 'purple' },
  HE_THONG: { label: 'Hệ thống', color: 'default' },
}

export const CHE_DO_CHAT: StatusMap = {
  AI: { label: 'Trợ lý AI', color: 'purple' },
  NHAN_VIEN: { label: 'Nhân viên', color: 'blue' },
}

export const TRANG_THAI_CHAT: StatusMap = {
  DANG_CHAT_AI: { label: 'Đang chat với AI', color: 'purple' },
  CHO_NHAN_VIEN: { label: 'Chờ nhân viên', color: 'gold' },
  DANG_HO_TRO: { label: 'Đang hỗ trợ', color: 'blue' },
  DA_DONG: { label: 'Đã đóng', color: 'default' },
}

export const LOAI_TAI_LIEU: StatusMap = {
  VAN_BAN_PHAP_LUAT: { label: 'Văn bản pháp luật', color: 'red' },
  HUONG_DAN_Y_KHOA: { label: 'Hướng dẫn y khoa', color: 'blue' },
  THONG_TIN_VACCINE: { label: 'Thông tin vaccine', color: 'green' },
  CAU_HOI_THUONG_GAP: { label: 'Câu hỏi thường gặp', color: 'gold' },
}

/** Dùng cho <Select options={toOptions(QUAN_HE)} /> */
export const toOptions = (map: StatusMap) => Object.entries(map).map(([value, s]) => ({ value, label: s.label }))

/** Kết quả liên hệ mời tiêm (hồ sơ chưa có tài khoản). */
export const TRANG_THAI_LIEN_HE: StatusMap = {
  CHO_LIEN_HE: { label: 'Chờ liên hệ', color: 'gold' },
  DA_LIEN_HE: { label: 'Đã liên hệ', color: 'green' },
  KHONG_LIEN_LAC_DUOC: { label: 'Không liên lạc được', color: 'red' },
}

export const KENH_MOI_TIEM: StatusMap = {
  TAI_KHOAN: { label: 'Thông báo + email', color: 'blue' },
  LIEN_HE: { label: 'Gọi điện / giấy mời', color: 'purple' },
}
