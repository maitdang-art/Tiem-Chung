import { CalendarOutlined, MedicineBoxOutlined, RobotOutlined, SafetyCertificateOutlined } from '@ant-design/icons'
import { Button, Card, Col, Flex, Row, Typography } from 'antd'
import type { ReactNode } from 'react'
import { useNavigate } from 'react-router'
import { PATHS } from '@/routes/paths'

interface Feature {
  icon: ReactNode
  title: string
  description: string
  path: string
  action: string
}

const FEATURES: Feature[] = [
  {
    icon: <MedicineBoxOutlined />,
    title: 'Tra cứu vaccine',
    description: 'Thông tin vaccine, bệnh phòng ngừa, độ tuổi, phác đồ và giá tiêm dịch vụ.',
    path: PATHS.VACCINE,
    action: 'Xem vaccine',
  },
  {
    icon: <CalendarOutlined />,
    title: 'Đặt lịch tiêm dịch vụ',
    description: 'Chọn vaccine, cơ sở y tế và khung giờ phù hợp; thanh toán trực tuyến hoặc tại quầy.',
    path: PATHS.GIO_TIEM,
    action: 'Đặt lịch',
  },
  {
    icon: <SafetyCertificateOutlined />,
    title: 'Tiêm chủng mở rộng',
    description: 'Lịch các đợt tiêm miễn phí của Nhà nước cho trẻ em và phụ nữ có thai tại trạm y tế phường.',
    path: PATHS.DOT_TIEM,
    action: 'Xem đợt tiêm',
  },
  {
    icon: <RobotOutlined />,
    title: 'Trợ lý AI tư vấn',
    description: 'Hỏi đáp về tiêm chủng, giải thích lịch tiêm phù hợp với hồ sơ của bạn – gặp nhân viên khi cần.',
    path: PATHS.TU_VAN,
    action: 'Hỏi trợ lý',
  },
]

export default function HomePage() {
  const navigate = useNavigate()

  return (
    <Flex vertical gap={32}>
      <Card style={{ background: 'linear-gradient(120deg, #1677ff 0%, #36cfc9 100%)', border: 'none' }}>
        <Flex vertical gap={12} style={{ padding: '24px 8px', maxWidth: 720 }}>
          <Typography.Title style={{ color: '#fff', margin: 0 }}>Tiêm chủng an toàn cho cả gia đình</Typography.Title>
          <Typography.Paragraph style={{ color: '#f0f5ff', fontSize: 16, margin: 0 }}>
            Quản lý hồ sơ và sổ tiêm chủng điện tử, đặt lịch tiêm dịch vụ, theo dõi lịch tiêm chủng mở rộng tại thành phố Đà Nẵng.
          </Typography.Paragraph>
          <Flex gap={12} style={{ marginTop: 8 }}>
            <Button size="large" onClick={() => navigate(PATHS.VACCINE)}>
              Tìm vaccine
            </Button>
            <Button size="large" ghost onClick={() => navigate(PATHS.HO_SO)}>
              Xem lịch tiêm của con
            </Button>
          </Flex>
        </Flex>
      </Card>

      <Row gutter={[16, 16]}>
        {FEATURES.map((f) => (
          <Col key={f.path} xs={24} sm={12} lg={6}>
            <Card hoverable style={{ height: '100%' }} onClick={() => navigate(f.path)}>
              <Flex vertical gap={8} style={{ height: '100%' }}>
                <span style={{ fontSize: 32, color: '#1677ff' }}>{f.icon}</span>
                <Typography.Title level={5} style={{ margin: 0 }}>
                  {f.title}
                </Typography.Title>
                <Typography.Text type="secondary" style={{ flex: 1 }}>
                  {f.description}
                </Typography.Text>
                <Button type="link" style={{ padding: 0, alignSelf: 'flex-start' }}>
                  {f.action} →
                </Button>
              </Flex>
            </Card>
          </Col>
        ))}
      </Row>
    </Flex>
  )
}
