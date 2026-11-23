import type { BaseQuery } from '@/types/common'

export interface NhomBenhTomTat {
  maNhomBenh: string
  tenNhomBenh: string
}

/** Một thẻ vaccine trong danh sách tìm kiếm. */
export interface VaccineTomTat {
  maVaccine: string
  tenVaccine: string
  maHang: string
  tenHang: string
  maChuongTrinh: string
  tenChuongTrinh: string
  loaiChuongTrinh: string
  dsNhomBenh: NhomBenhTomTat[]
  /** Tháng tuổi */
  doTuoiTu: number | null
  doTuoiDen: number | null
  soMui: number
  gia: number
  /** Đường dẫn tương đối "uploads/vaccine/…" */
  hinhAnh: string | null
  trangThai: boolean
}

export interface PhacDo {
  maPhacDo: string
  muiThu: number
  /** Số ngày tối thiểu sau mũi trước */
  khoangCachNgay: number
  doTuoiToiThieu: number | null
  ghiChu: string | null
}

export interface VaccineChiTiet extends VaccineTomTat {
  quocGiaHang: string | null
  nguonGoc: string | null
  chongChiDinh: string | null
  moTa: string | null
  dsPhacDo: PhacDo[]
  /** DON_VI_TINH – đơn vị đóng gói mặc định khi nhập lô */
  donViTinh: string
  soLieuMoiDonVi: number
  /** Thể tích một liều (ml) */
  lieuLuong: number
  /** DUONG_DUNG */
  duongDung: string
}

export interface VaccineQuery extends BaseQuery {
  maNhomBenh?: string
  loaiChuongTrinh?: string
  tuoiThang?: number
}

export interface QuanTriVaccineQuery extends VaccineQuery {
  maHang?: string
  trangThai?: boolean
}

export interface PhacDoRequest {
  khoangCachNgay: number
  doTuoiToiThieu?: number | null
  ghiChu?: string | null
}

export interface LuuVaccineRequest {
  tenVaccine: string
  maHang: string
  maChuongTrinh: string
  nguonGoc?: string | null
  doTuoiTu?: number | null
  doTuoiDen?: number | null
  gia: number
  chongChiDinh?: string | null
  moTa?: string | null
  trangThai: boolean
  dsMaNhomBenh: string[]
  dsPhacDo: PhacDoRequest[]
  /** LO | BOM_TIEM | ONG | TUYP (mặc định BOM_TIEM) */
  donViTinh: string
  /** 1..100 (mặc định 1) */
  soLieuMoiDonVi: number
  /** ml, 0.01..10 (mặc định 0.5) */
  lieuLuong: number
  /** TIEM_BAP | TIEM_DUOI_DA | TIEM_TRONG_DA | UONG (mặc định TIEM_BAP) */
  duongDung: string
}
