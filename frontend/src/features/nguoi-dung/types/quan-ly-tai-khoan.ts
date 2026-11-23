import type { BaseQuery } from '@/types/common'

export interface TaiKhoan {
  maTaiKhoan: string
  hoTen: string
  soDienThoai: string
  email: string | null
  cccd: string | null
  vaiTro: string
  maCoSo: string | null
  tenCoSo: string | null
  trangThai: string
  ngayTao: string
}

export interface TaiKhoanQuery extends BaseQuery {
  vaiTro?: string
  trangThai?: string
  maCoSo?: string
}

export interface CapNhatTaiKhoanRequest {
  hoTen: string
  soDienThoai: string
  email?: string | null
  cccd?: string | null
  vaiTro: string
  maCoSo?: string | null
}

export interface TaoTaiKhoanRequest extends CapNhatTaiKhoanRequest {
  matKhau: string
}
