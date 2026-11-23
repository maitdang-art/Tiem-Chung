import { useBaseMutation } from '@/hooks/use-base-mutation'
import thanhToanService from '@/features/dat-lich/api/thanh-toan-service'

/** Tạo giao dịch thanh toán trực tuyến rồi chuyển trình duyệt sang cổng thanh toán (VNPay hoặc cổng giả lập). */
export function useThanhToanOnline() {
  return useBaseMutation({
    mutationFn: (maPhieu: string) => thanhToanService.tao(maPhieu),
    onSuccess: (res) => window.location.assign(res.urlThanhToan),
  })
}
