import type { BaseQuery } from '@/types/common'

/** Lịch hẹn: phiếu dịch vụ theo khung giờ (tuNgay = denNgay), phiếu TCMR theo đợt tiêm. */
export interface LichHen {
  tuNgay: string
  denNgay: string
  gioBatDau: string
  gioKetThuc: string
  maKhungGio: string | null
  maDot: string | null
  tenDot: string | null
}

export interface PhieuTomTat {
  maPhieu: string
  soDon: string
  maHoSo: string
  hoTenNguoiTiem: string
  tenCoSo: string
  lichHen: LichHen
  dsTenVaccine: string[]
  tongTien: number
  trangThai: string
  trangThaiThanhToan: string
  ngayTao: string
}

export interface ChiTietPhieu {
  maChiTiet: string
  maVaccine: string
  tenVaccine: string
  muiThu: number
  donGia: number
  trangThai: string
}

export interface ThanhToanPhieu {
  maThanhToan: string
  phuongThuc: string
  soTien: number
  maGiaoDich: string | null
  trangThai: string
  soTienHoan: number | null
  ngayThanhToan: string
}

export interface KhamSangLocTomTat {
  thoiGianKham: string
  tenBacSi: string
  nhietDo: number
  canNang: number | null
  huyetAp: string | null
  nhipTim: number | null
  ketQuaKham: string | null
  ketLuan: string
}

export interface PhieuChiTiet {
  maPhieu: string
  soDon: string
  nguoiTiem: { maHoSo: string; hoTen: string; ngaySinh: string; gioiTinh: string }
  coSo: { maCoSo: string; tenCoSo: string; diaChi: string; soDienThoai: string | null }
  lichHen: LichHen
  tongTien: number
  trangThai: string
  trangThaiThanhToan: string
  lyDo: string | null
  ngayTao: string
  ngayCapNhat: string
  dsChiTiet: ChiTietPhieu[]
  dsThanhToan: ThanhToanPhieu[]
  khamSangLoc: KhamSangLocTomTat | null
  /** Người dân còn tự hủy được (đã đặt lịch, chưa đến cơ sở, chưa qua ngày hẹn). */
  duocHuy: boolean
  /** Còn tự đổi khung giờ hẹn được (phiếu dịch vụ đã đặt lịch, chưa đến cơ sở, chưa qua ngày hẹn). */
  duocDoiLich: boolean
  /** Còn thanh toán trực tuyến được. */
  duocThanhToan: boolean
}

export interface PhieuCuaToiQuery extends BaseQuery {
  trangThai?: string
  maHoSo?: string
}

export interface HuyPhieuRequest {
  lyDo: string
}
