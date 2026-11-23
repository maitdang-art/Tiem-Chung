import type { VaiTro } from '@/constants/roles'

// Phiên đăng nhập: dùng chung cho lib/http (làm mới token), lib/auth-session và feature nguoi-dung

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
