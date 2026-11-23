import type { VaiTro } from '@/constants/roles'

export interface NguoiDung {
  maTaiKhoan: string
  hoTen: string
  soDienThoai: string
  email: string | null
  cccd: string | null
  vaiTro: VaiTro
  maCoSo: string | null
  tenCoSo: string | null
}

export interface TokenResponse {
  accessToken: string
  accessTokenHetHan: string
  refreshToken: string
  nguoiDung: NguoiDung
}

export interface DangNhapRequest {
  tenDangNhap: string
  matKhau: string
}

export interface DangKyRequest {
  hoTen: string
  soDienThoai: string
  email: string
  matKhau: string
}

export interface XacThucOtpRequest {
  email: string
  maOtp: string
}

export interface DatLaiMatKhauRequest {
  email: string
  maOtp: string
  matKhauMoi: string
}

export interface DoiMatKhauRequest {
  matKhauCu: string
  matKhauMoi: string
}

export interface CapNhatThongTinRequest {
  hoTen: string
  email?: string | null
  cccd?: string | null
}
