export interface HoSo {
  maHoSo: string
  hoTen: string
  /** YYYY-MM-DD */
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  quanHe: string
  cccd: string | null
  diaChi: string | null
  tienSuBenh: string | null
  diUng: string | null
  ngayTao: string
}

export interface LuuHoSoRequest {
  hoTen: string
  ngaySinh: string
  gioiTinh: string
  quanHe: string
  cccd?: string | null
  diaChi?: string | null
  tienSuBenh?: string | null
  diUng?: string | null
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
