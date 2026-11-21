export interface NhomBenh {
  maNhomBenh: string
  tenNhomBenh: string
  moTa: string | null
  /** Số vaccine đang gắn – khác 0 thì không xóa được */
  soVaccine: number
}

export interface HangSanXuat {
  maHang: string
  tenHang: string
  quocGia: string | null
  soVaccine: number
}

export interface ChuongTrinh {
  maChuongTrinh: string
  tenChuongTrinh: string
  loaiChuongTrinh: string
  mienPhi: boolean
  doTuoiTuThang: number | null
  doTuoiDenThang: number | null
  moTa: string | null
}

export interface CoSo {
  maCoSo: string
  tenCoSo: string
  diaChi: string
  maPhuongXa: string
  tenPhuongXa: string
  soDienThoai: string | null
  gioLamViec: string | null
  trangThai: boolean
}

export interface LuuHangSanXuatRequest {
  tenHang: string
  quocGia?: string | null
}

export interface LuuNhomBenhRequest {
  tenNhomBenh: string
  moTa?: string | null
}

export interface LuuCoSoRequest {
  tenCoSo: string
  diaChi: string
  maPhuongXa: string
  soDienThoai?: string | null
  gioLamViec?: string | null
}

export interface KhungGio {
  maKhungGio: string
  maCoSo: string
  /** YYYY-MM-DD */
  ngay: string
  /** HH:mm:ss */
  gioBatDau: string
  gioKetThuc: string
  soLuongToiDa: number
  soLuongDaDat: number
}

export interface KhungGioQuery {
  maCoSo: string
  tuNgay?: string
  denNgay?: string
}

export interface TaoKhungGioRequest {
  maCoSo: string
  ngay: string
  gioBatDau: string
  gioKetThuc: string
  soLuongToiDa: number
}

export interface SinhKhungGioRequest {
  maCoSo: string
  tuNgay: string
  denNgay: string
  /** "HH:mm" */
  dsGioBatDau: string[]
  thoiLuongPhut: number
  soLuongToiDa: number
  /** 0 = Chủ nhật … 6 = Thứ 7; rỗng = mọi ngày */
  dsThu?: number[]
}

export interface SinhKhungGioResponse {
  soDaTao: number
  soBoQua: number
}
