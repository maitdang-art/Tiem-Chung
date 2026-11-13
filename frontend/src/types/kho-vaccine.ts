import type { BaseQuery } from '@/types/common'

export interface LoVaccine {
  maLo: string
  maVaccine: string
  tenVaccine: string
  maCoSo: string
  tenCoSo: string
  soLo: string
  ngaySanXuat: string | null
  hanSuDung: string
  ngayNhap: string
  nguonCap: string
  /** Số liều đã nhập (cộng dồn các lần) */
  soLuongNhap: number
  /** Số liều còn lại = nhập − đã tiêm − đã hủy */
  soLuongTon: number
  /** DON_VI_TINH */
  donViTinh: string
  soLieuMoiDonVi: number
  /** Tổng số liều đã báo hủy */
  soLieuHuy: number
  /** Các lý do hủy (nhiều dòng) */
  lyDoHuy: string | null
  daHetHan: boolean
  sapHetHan: boolean
  /** Đã có mũi tiêm dùng lô này */
  daDung: boolean
  /** Ví dụ "Lọ 10 liều" */
  quyCach: string
}

export interface KhoVaccineQuery extends BaseQuery {
  maCoSo?: string
  maVaccine?: string
  sapHetHan?: boolean
  hetHang?: boolean
}

export interface TonKhoThap {
  maVaccine: string
  tenVaccine: string
  maCoSo: string
  tenCoSo: string
  soLuongTon: number
}

export interface CanhBaoKho {
  soLoSapHetHan: number
  soLoDaHetHan: number
  soLoHetHang: number
  dsTonThap: TonKhoThap[]
  dsLoCanXuLy: LoVaccine[]
}

export interface NhapLoRequest {
  maVaccine: string
  maCoSo: string
  soLo: string
  ngaySanXuat?: string | null
  hanSuDung: string
  ngayNhap?: string | null
  /** Số đơn vị (lọ / bơm tiêm…) – hệ thống quy ra liều = soDonVi × soLieuMoiDonVi */
  soDonVi: number
  /** Bỏ trống = mặc định của vaccine */
  donViTinh?: string | null
  soLieuMoiDonVi?: number | null
  /** Số lô đã có tại cơ sở: true = cộng thêm vào lô đó */
  congDon: boolean
}

/** Sau khi nhập chỉ sửa được các ngày. */
export interface CapNhatLoRequest {
  ngaySanXuat?: string | null
  hanSuDung: string
  ngayNhap: string
}

export interface BaoHuyLieuRequest {
  soLieu: number
  lyDo: string
}

/** Thông tin một số lô đã có trong hệ thống – để điền sẵn khi nhập lô. */
export interface TraCuuSoLo {
  ngaySanXuat: string | null
  hanSuDung: string
  donViTinh: string
  soLieuMoiDonVi: number
  /** Lô cùng số lô tại cơ sở đang nhập (nhập tiếp sẽ cộng dồn) */
  maLoTaiCoSo: string | null
  soLuongTonTaiCoSo: number | null
}
