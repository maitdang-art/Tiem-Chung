import { Button } from 'antd'

interface Props {
  maVaccine: string
  tenVaccine: string
  block?: boolean
}

/**
 * Nút "Thêm vào danh sách tiêm" – dùng ở trang danh sách / chi tiết vaccine.
 * Module Đặt lịch cài đặt (chọn hồ sơ người tiêm rồi thêm vào giỏ).
 */
export function ThemVaoGioButton({ block }: Props) {
  return (
    <Button type="primary" block={block} disabled>
      Thêm vào danh sách tiêm
    </Button>
  )
}
