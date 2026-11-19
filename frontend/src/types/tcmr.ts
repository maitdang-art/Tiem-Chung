import type { BaseQuery } from '@/types/common'

// ---------------- Chương trình & lịch TCMR quốc gia ----------------

export interface ChuongTrinh {
  maChuongTrinh: string
  tenChuongTrinh: string
  loaiChuongTrinh: string
  mienPhi: boolean
  doTuoiTuThang: number | null
  doTuoiDenThang: number | null
  coQuanBanHanh: string | null
  moTa: string | null
  trangThai: boolean
  soVaccine: number
  soMuiTrongLich: number
}

export interface CapNhatChuongTrinhRequest {
  tenChuongTrinh: string
  mienPhi: boolean
  doTuoiTuThang?: number | null
  doTuoiDenThang?: number | null
  coQuanBanHanh?: string | null
  moTa?: string | null
  trangThai: boolean
}

export interface VaccineTcmr {
  maVaccine: string
  tenVaccine: string
  doTuoiTu: number | null
  doTuoiDen: number | null
  soMui: number
  trangThai: boolean
}

/** Một mũi trong lịch TCMR quốc gia. */
export interface LichTcmr {
  maLichCt: string
  maVaccine: string
  tenVaccine: string
  muiThu: number
  doTuoiThang: number
  batBuoc: boolean
  ghiChu: string | null
}

export interface LuuLichTcmrRequest {
  maVaccine: string
  muiThu: number
  doTuoiThang: number
  batBuoc: boolean
  ghiChu?: string | null
  /** Đã xác nhận cảnh báo lệch độ tuổi. */
  boQuaCanhBao?: boolean
}

// ---------------- Đợt tiêm ----------------

export interface CoSoLuaChon {
  maCoSo: string
  tenCoSo: string
  diaChi: string
  quanHuyen: string
}

export interface DotVaccine {
  maVaccine: string
  tenVaccine: string
  soLuongCap: number
}

export interface DotTiem {
  maDot: string
  tenDot: string
  maCoSo: string
  tenCoSo: string
  diaChiCoSo: string
  /** YYYY-MM-DD */
  ngayBatDau: string
  ngayKetThuc: string
  /** HH:mm:ss */
  gioBatDau: string
  gioKetThuc: string
  doTuoiTuThang: number | null
  doTuoiDenThang: number | null
  soLuongToiDa: number
  soDaDangKy: number
  conLai: number
  trangThai: string
  vaccine: DotVaccine[]
}

export interface DotTiemQuery extends BaseQuery {
  trangThai?: string
  maCoSo?: string
}

export interface LuuDotTiemRequest {
  tenDot: string
  maCoSo: string
  ngayBatDau: string
  ngayKetThuc: string
  gioBatDau: string
  gioKetThuc: string
  doTuoiTuThang?: number | null
  doTuoiDenThang?: number | null
  soLuongToiDa: number
  vaccine: { maVaccine: string; soLuongCap: number }[]
  /** Đã xác nhận cảnh báo lệch độ tuổi giữa đợt và vắc xin. */
  boQuaCanhBao?: boolean
}

export interface DoiTrangThaiDotRequest {
  trangThai: string
  lyDo?: string | null
}

export interface MuiDangKy {
  maVaccine: string
  tenVaccine: string
  muiThu: number
  trangThai: string
}

/** Một phiếu trong danh sách đăng ký của đợt (quản trị). */
export interface DangKyDot {
  maPhieu: string
  soDon: string
  maHoSo: string
  hoTen: string
  ngaySinh: string
  gioiTinh: string
  chuTaiKhoan: string
  soDienThoai: string
  trangThai: string
  lyDo: string | null
  ngayTao: string
  mui: MuiDangKy[]
}

export interface DangKyDotQuery extends BaseQuery {
  trangThai?: string
}

// ---------------- Điều kiện & mời tiêm ----------------

/** Mũi TCMR đến hạn/quá hạn mà hồ sơ tiêm được trong đợt (Rule Engine). */
export interface MuiCoTheTiem {
  maVaccine: string
  tenVaccine: string
  muiThu: number
  ngayDuKien: string
  /** DEN_HAN | QUA_HAN */
  trangThai: string
}

export interface UngVienMoiTiem {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  maTaiKhoan: string
  chuTaiKhoan: string
  soDienThoai: string
  mui: MuiCoTheTiem[]
  daMoi: boolean
  daDangKy: boolean
  seMoi: boolean
}

export interface XemTruocMoiTiem {
  soTaiKhoanSeMoi: number
  danhSach: UngVienMoiTiem[]
}

// ---------------- Người dân ----------------

export interface PhieuTrongDot {
  maPhieu: string
  soDon: string
  trangThai: string
  ngayTao: string
  duocHuy: boolean
  mui: MuiDangKy[]
}

export interface HoSoTrongDot {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  quanHe: string
  muiCoTheTiem: MuiCoTheTiem[]
  phieuDaDangKy: PhieuTrongDot | null
  lyDoKhongDuDieuKien: string | null
}

export interface DangKyDotRequest {
  maHoSo: string
  maVaccine: string[]
}

export interface KetQuaDangKyTcmr {
  maPhieu: string
  soDon: string
}
