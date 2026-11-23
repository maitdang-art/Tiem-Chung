/** Kết quả Rule Engine kiểm tra một người có được tiêm một vaccine vào một ngày hay không. */
export interface KiemTraTiem {
  duocTiem: boolean
  muiThu: number
  /** YYYY-MM-DD – ngày sớm nhất được tiêm khi chỉ vướng độ tuổi / khoảng cách mũi. */
  ngaySomNhat: string | null
  lyDo: string[]
}

/** Một vaccine trong giỏ tiêm (danh sách đăng ký). */
export interface GioTiemVaccine {
  maVaccine: string
  tenVaccine: string
  hinhAnh: string | null
  gia: number
  ngayThem: string
  /** Điều kiện nếu tiêm từ hôm nay. */
  dieuKien: KiemTraTiem
}

/** Giỏ tiêm của một hồ sơ. */
export interface GioTiemHoSo {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  quanHe: string
  tongTien: number
  dsVaccine: GioTiemVaccine[]
}

export interface ThemVaoGioRequest {
  maHoSo: string
  maVaccine: string
}

export interface CoSoDatLich {
  maCoSo: string
  tenCoSo: string
  diaChi: string
  maPhuongXa: string
  tenPhuongXa: string
  soDienThoai: string | null
  gioLamViec: string | null
  ngayTrongGanNhat: string
}

export interface KhungGioTrong {
  maKhungGio: string
  ngay: string
  gioBatDau: string
  gioKetThuc: string
  soLuongToiDa: number
  soLuongDaDat: number
  conLai: number
}

export interface KhungGioQuery {
  tuNgay?: string
  denNgay?: string
}

export interface DatLichRequest {
  maHoSo: string
  dsMaVaccine: string[]
  maKhungGio: string
}

export interface DatLichResponse {
  maPhieu: string
  soDon: string
  tongTien: number
}
