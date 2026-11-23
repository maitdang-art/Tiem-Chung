import { http } from '@/lib/http'
import type { KetQuaThanhToan, TaoThanhToanResponse } from '@/features/dat-lich/types/thanh-toan'

const resource = '/api/thanh-toan-online'

const thanhToanService = {
  /** Tạo giao dịch thanh toán trực tuyến cho phiếu, trả URL cổng thanh toán. */
  tao: (maPhieu: string) => http.post<TaoThanhToanResponse>(`${resource}/${maPhieu}`),
  /** Gửi lại tham số cổng thanh toán trả về (vnp_*) để backend kiểm tra chữ ký và ghi kết quả. */
  xacNhan: (thamSo: Record<string, string>) => http.post<KetQuaThanhToan>(`${resource}/xac-nhan`, { thamSo }),
}

export default thanhToanService
