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
  soLuongNhap: number
  soLuongTon: number
  quyCachDongGoi: string | null
  soLieuMoiLo: number
  daHetHan: boolean
  sapHetHan: boolean
  /** Đã có mũi tiêm dùng lô này */
  daDung: boolean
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
  nguonCap: string
  soLuongNhap: number
  quyCachDongGoi?: string | null
  soLieuMoiLo: number
}

export interface CapNhatLoRequest {
  soLo: string
  ngaySanXuat?: string | null
  hanSuDung: string
  nguonCap: string
  soLuongNhap: number
  soLuongTon: number
  quyCachDongGoi?: string | null
  soLieuMoiLo: number
}
