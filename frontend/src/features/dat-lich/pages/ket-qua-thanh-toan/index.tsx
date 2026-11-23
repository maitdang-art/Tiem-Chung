import { useQuery, useQueryClient } from '@tanstack/react-query'
import { Button, Card, Result, Spin } from 'antd'
import { useNavigate, useSearchParams } from 'react-router'
import { TRANG_THAI_GIAO_DICH } from '@/features/dat-lich/constants'
import { PHIEU_CUA_TOI_KEYS } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import { PATHS, toPath } from '@/app/routes/paths'
import thanhToanService from '@/features/dat-lich/api/thanh-toan-service'
import { getApiErrorMessage } from '@/utils/error'
import { formatTien } from '@/utils/format'

/**
 * Trang cổng thanh toán chuyển về (return URL). Gửi nguyên tham số vnp_* cho backend kiểm tra chữ ký và ghi kết quả;
 * backend xử lý idempotent nên tải lại trang không ghi trùng.
 */
export default function KetQuaThanhToanPage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [searchParams] = useSearchParams()
  const thamSo = Object.fromEntries(searchParams.entries())
  const coThamSo = !!thamSo.vnp_TxnRef

  const { data, error, isLoading } = useQuery({
    queryKey: ['thanh-toan', 'ket-qua', searchParams.toString()],
    queryFn: async () => {
      const res = await thanhToanService.xacNhan(thamSo)
      await queryClient.invalidateQueries({ queryKey: PHIEU_CUA_TOI_KEYS.all })
      return res.data
    },
    enabled: coThamSo,
    retry: false,
    staleTime: Infinity,
  })

  const xemPhieu = (maPhieu: string) => (
    <Button type="primary" key="phieu" onClick={() => navigate(toPath(PATHS.PHIEU_CHI_TIET, { id: maPhieu }))}>
      Xem phiếu đăng ký
    </Button>
  )
  const veDanhSach = (
    <Button key="ds" onClick={() => navigate(PATHS.PHIEU_CUA_TOI)}>
      Phiếu của tôi
    </Button>
  )

  const noiDung = () => {
    if (!coThamSo) return <Result status="warning" title="Không có thông tin giao dịch" extra={veDanhSach} />
    if (isLoading) return <Spin size="large" style={{ display: 'block', margin: '48px auto' }} />
    if (error || !data)
      return (
        <Result
          status="error"
          title="Không xác nhận được kết quả thanh toán"
          subTitle={getApiErrorMessage(error)}
          extra={veDanhSach}
        />
      )
    if (data.trangThai === TRANG_THAI_GIAO_DICH.THANH_CONG)
      return (
        <Result
          status="success"
          title="Thanh toán thành công"
          subTitle={`Phiếu ${data.soDon} · ${formatTien(data.soTien)} · Mã giao dịch ${data.maGiaoDich ?? '—'}`}
          extra={[xemPhieu(data.maPhieu), veDanhSach]}
        />
      )
    if (data.trangThai === TRANG_THAI_GIAO_DICH.DA_HOAN_TIEN)
      return (
        <Result
          status="warning"
          title="Phiếu đã hủy hoặc đã được thanh toán trước đó"
          subTitle={`Khoản thanh toán ${formatTien(data.soTien)} của phiếu ${data.soDon} được ghi nhận để hoàn tiền.`}
          extra={[xemPhieu(data.maPhieu), veDanhSach]}
        />
      )
    return (
      <Result
        status="error"
        title="Thanh toán không thành công"
        subTitle={`Phiếu ${data.soDon} vẫn được giữ chỗ. Bạn có thể thanh toán lại hoặc thanh toán tại quầy khi đến tiêm.`}
        extra={[xemPhieu(data.maPhieu), veDanhSach]}
      />
    )
  }

  return <Card>{noiDung()}</Card>
}
