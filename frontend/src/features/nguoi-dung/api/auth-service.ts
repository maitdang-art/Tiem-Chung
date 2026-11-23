import { http } from '@/lib/http'
import type {
  CapNhatThongTinRequest,
  DangKyRequest,
  DangNhapRequest,
  DatLaiMatKhauRequest,
  DoiMatKhauRequest,
  XacThucOtpRequest,
} from '@/features/nguoi-dung/types/auth'
import type { NguoiDung, TokenResponse } from '@/types/phien'

const resource = '/api/auth'

const authService = {
  dangNhap: (data: DangNhapRequest) => http.post<TokenResponse>(`${resource}/dang-nhap`, data),
  dangXuat: (refreshToken: string) => http.post<boolean>(`${resource}/dang-xuat`, { refreshToken }),
  dangKy: (data: DangKyRequest) => http.post<boolean>(`${resource}/dang-ky`, data),
  guiLaiOtp: (email: string) => http.post<boolean>(`${resource}/gui-lai-otp`, { email }),
  xacThucOtp: (data: XacThucOtpRequest) => http.post<TokenResponse>(`${resource}/xac-thuc-otp`, data),
  quenMatKhau: (email: string) => http.post<boolean>(`${resource}/quen-mat-khau`, { email }),
  datLaiMatKhau: (data: DatLaiMatKhauRequest) => http.post<boolean>(`${resource}/dat-lai-mat-khau`, data),
  toi: () => http.get<NguoiDung>(`${resource}/toi`),
  capNhatThongTin: (data: CapNhatThongTinRequest) => http.put<NguoiDung>(`${resource}/toi`, data),
  doiMatKhau: (data: DoiMatKhauRequest) => http.put<boolean>(`${resource}/doi-mat-khau`, data),
}

export default authService
