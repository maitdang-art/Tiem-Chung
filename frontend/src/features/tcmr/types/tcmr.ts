import type { BaseQuery } from '@/types/common'
import type { PhuongXa } from '@/features/danh-muc/types/phuong-xa'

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
  maPhuongXa: string
  tenPhuongXa: string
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
  /** Phạm vi địa bàn mời tiêm; rỗng = toàn thành phố */
  phamVi: PhuongXa[]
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
  /** Mã phường/xã – chỉ dùng cho đợt của trung tâm; trống = toàn thành phố. Đợt của trạm tự lấy phường của trạm. */
  phamVi?: string[]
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

export type KenhMoiTiem = 'TAI_KHOAN' | 'LIEN_HE'

export interface UngVienMoiTiem {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  /** TAI_KHOAN: thông báo + email; LIEN_HE: hồ sơ chưa có tài khoản, cán bộ gọi điện */
  kenh: KenhMoiTiem
  maTaiKhoan: string | null
  /** Chủ tài khoản, hoặc người liên hệ nếu hồ sơ chưa có tài khoản */
  chuTaiKhoan: string
  soDienThoai: string
  tenPhuongXa: string | null
  mui: MuiCoTheTiem[]
  daMoi: boolean
  daDangKy: boolean
  seMoi: boolean
}

export interface XemTruocMoiTiem {
  soTaiKhoanSeMoi: number
  soHoSoSeLienHe: number
  /** Hồ sơ trong độ tuổi nhưng chưa khai phường/xã nên không xét mời */
  soHoSoChuaKhaiPhuongXa: number
  phamVi: PhuongXa[]
  danhSach: UngVienMoiTiem[]
}

export interface KetQuaMoiTiem {
  soTaiKhoan: number
  soHoSoCanLienHe: number
  tong: number
}

/** Đợt đang mở kèm tình hình mời (màn mời tiêm của lễ tân trạm). */
export interface DotMoiTiem {
  maDot: string
  tenDot: string
  maCoSo: string
  tenCoSo: string
  ngayBatDau: string
  ngayKetThuc: string
  trangThai: string
  soDaDangKy: number
  soLuongToiDa: number
  soDaMoiTaiKhoan: number
  soCanLienHe: number
  soChoLienHe: number
  phamVi: PhuongXa[]
}

export type TrangThaiLienHe = 'CHO_LIEN_HE' | 'DA_LIEN_HE' | 'KHONG_LIEN_LAC_DUOC'

/** Hồ sơ chưa có tài khoản cần liên hệ mời tiêm. */
export interface LienHeMoiTiem {
  maMoiTiem: string
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  hoTenNguoiLienHe: string | null
  sdtNguoiLienHe: string | null
  diaChi: string | null
  tenPhuongXa: string | null
  mui: MuiCoTheTiem[]
  trangThai: TrangThaiLienHe
  ghiChu: string | null
  thoiGian: string
  nguoiCapNhat: string | null
  tuDong: boolean
  daDangKy: boolean
}

export interface CapNhatLienHeMoiTiemRequest {
  trangThai: TrangThaiLienHe
  ghiChu?: string | null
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
