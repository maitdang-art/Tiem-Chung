import { ShoppingCartOutlined } from '@ant-design/icons'
import { Badge, Button, Tooltip } from 'antd'
import { useNavigate } from 'react-router'
import { useSoLuongGioTiem } from '@/features/dat-lich/hooks/use-gio-tiem'
import { PATHS } from '@/app/routes/paths'

/** Biểu tượng giỏ tiêm trên header kèm số vaccine đang chờ đặt lịch (layout chỉ hiện với người dân). */
export function GioTiemBadge() {
  const navigate = useNavigate()
  const { data: soLuong = 0 } = useSoLuongGioTiem()

  return (
    <Tooltip title="Danh sách đăng ký tiêm">
      <Badge count={soLuong} size="small" offset={[-4, 4]}>
        <Button
          type="text"
          shape="circle"
          icon={<ShoppingCartOutlined />}
          onClick={() => navigate(PATHS.GIO_TIEM)}
          aria-label="Danh sách đăng ký tiêm"
        />
      </Badge>
    </Tooltip>
  )
}
