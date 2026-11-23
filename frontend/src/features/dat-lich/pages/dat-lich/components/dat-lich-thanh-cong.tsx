import { CreditCardOutlined, ShopOutlined } from '@ant-design/icons'
import { Button, Result } from 'antd'
import { useNavigate } from 'react-router'
import { useThanhToanOnline } from '@/features/dat-lich/hooks/use-thanh-toan-online'
import { PATHS, toPath } from '@/app/routes/paths'
import type { DatLichResponse } from '@/features/dat-lich/types/dat-lich'
import { formatTien } from '@/utils/format'

/** Kết quả sau khi tạo phiếu: chọn thanh toán online ngay hoặc thanh toán tại quầy. */
export function DatLichThanhCong({ ketQua }: { ketQua: DatLichResponse }) {
  const navigate = useNavigate()
  const thanhToan = useThanhToanOnline()

  return (
    <Result
      status="success"
      title="Đặt lịch thành công"
      subTitle={`Số phiếu ${ketQua.soDon} · Tổng tiền ${formatTien(ketQua.tongTien)}. Vui lòng đến cơ sở đúng ngày hẹn và check-in tại quầy tiếp nhận.`}
      extra={[
        <Button
          key="online"
          type="primary"
          icon={<CreditCardOutlined />}
          loading={thanhToan.isPending}
          onClick={() => thanhToan.mutate(ketQua.maPhieu)}
        >
          Thanh toán online ngay
        </Button>,
        <Button
          key="tai-quay"
          icon={<ShopOutlined />}
          onClick={() => navigate(toPath(PATHS.PHIEU_CHI_TIET, { id: ketQua.maPhieu }))}
        >
          Thanh toán tại quầy
        </Button>,
      ]}
    />
  )
}
