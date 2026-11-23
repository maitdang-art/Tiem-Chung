import type { BaseQuery } from '@/types/common'
import type { ThanhToanPhieu } from './phieu-cua-toi'
import type { PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'

export interface QuanLyPhieuQuery extends BaseQuery {
  maCoSo?: string
  trangThai?: string
  trangThaiThanhToan?: string
  /** DICH_VU | TCMR */
  loaiPhieu?: string
  tuNgay?: string
  denNgay?: string
}

export interface PhieuQuanTri {
  maPhieu: string
  soDon: string
  loaiPhieu: string
  hoTenNguoiTiem: string
  tenNguoiDat: string
  sdtNguoiDat: string
  tenCoSo: string
  ngayHen: string
  tongTien: number
  daThu: number
  daHoan: number
  trangThai: string
  trangThaiThanhToan: string
  ngayTao: string
}

export interface PhieuQuanTriChiTiet {
  phieu: PhieuTaiCoSo
  tenCoSo: string
  dsThanhToan: ThanhToanPhieu[]
}
