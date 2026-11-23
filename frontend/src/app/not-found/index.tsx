import { Button, Result } from 'antd'
import { useNavigate } from 'react-router'
import { PATHS } from '@/app/routes/paths'

export default function NotFoundPage() {
  const navigate = useNavigate()
  return (
    <Result
      status="404"
      title="Không tìm thấy trang"
      extra={
        <Button type="primary" onClick={() => navigate(PATHS.HOME)}>
          Về trang chủ
        </Button>
      }
    />
  )
}
