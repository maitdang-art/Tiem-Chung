export interface HoSo {
  maHoSo: string
  hoTen: string
  /** YYYY-MM-DD */
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  quanHe: string
  /** Số định danh cá nhân / CCCD (12 số) */
  soDinhDanh: string | null
  /** Phường/xã thường trú – căn cứ mời tiêm chủng mở rộng theo địa bàn */
  maPhuongXa: string | null
  diaChi: string | null
  tienSuBenh: string | null
  diUng: string | null
  ngayTao: string
  /** Người liên hệ ghi tại quầy (hồ sơ đăng ký tại cơ sở) */
  hoTenNguoiLienHe?: string | null
  sdtNguoiLienHe?: string | null
}

export interface LuuHoSoRequest {
  hoTen: string
  ngaySinh: string
  gioiTinh: string
  quanHe: string
  soDinhDanh?: string | null
  maPhuongXa?: string | null
  diaChi?: string | null
  tienSuBenh?: string | null
  diUng?: string | null
}

/** Liên kết hồ sơ đã đăng ký tại quầy vào tài khoản: cần số định danh hoặc mã liên kết; ngày sinh phải khớp. */
export interface LienKetHoSoRequest {
  soDinhDanh?: string | null
  maLienKet?: string | null
  /** YYYY-MM-DD */
  ngaySinh: string
  quanHe: string
}

/** Một dòng trong sổ tiêm chủng điện tử. */
export interface MuiDaTiem {
  maLichSu: string
  maVaccine: string
  tenVaccine: string
  muiThu: number
  ngayTiem: string
  soLo: string | null
  tenCoSo: string | null
  viTriTiem: string | null
  ngayHenMuiTiep: string | null
  trangThai: string
}

export interface HoSoTraCuu {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  quanHe: string
  soDinhDanh: string | null
  /** Chủ tài khoản, hoặc người liên hệ ghi tại quầy khi hồ sơ chưa có tài khoản. */
  tenLienHe: string | null
  sdtLienHe: string | null
  coTaiKhoan: boolean
}
