import { Card, Col, Row, Typography } from 'antd'
import { ChatPanel } from '@/features/tro-chuyen/components/chat-panel'
import { PageHeader } from '@/components/ui/page-header'
import { useTroChuyen } from '@/features/tro-chuyen/hooks/use-tro-chuyen'

const HUONG_DAN = [
  'Hỏi về vaccine, độ tuổi, giá, số mũi, phản ứng sau tiêm, quy trình tiêm chủng an toàn.',
  'Người dân đã đăng nhập có thể chọn hồ sơ để trợ lý tra lịch tiêm do hệ thống (Rule Engine) tính – AI chỉ giải thích, không tự đặt lịch.',
  'Bấm "Gặp nhân viên" để được nhân viên tư vấn trả lời trực tiếp (cần đăng nhập).',
  'Có dấu hiệu nặng sau tiêm (sốt cao, co giật, khó thở…) hãy đến ngay cơ sở y tế gần nhất hoặc gọi 115.',
]

export default function TuVanPage() {
  const chat = useTroChuyen()

  return (
    <>
      <PageHeader
        title="Tư vấn tiêm chủng"
        description="Trợ lý AI trả lời dựa trên tài liệu y khoa và dữ liệu của hệ thống; có thể chuyển sang nhân viên tư vấn."
      />
      <Row gutter={[16, 16]}>
        <Col xs={24} lg={16}>
          <Card styles={{ body: { padding: 0 } }}>
            <ChatPanel chat={chat} chieuCaoTinNhan="calc(100vh - 420px)" />
          </Card>
        </Col>
        <Col xs={24} lg={8}>
          <Card title="Hướng dẫn">
            <ul style={{ paddingInlineStart: 18, margin: 0 }}>
              {HUONG_DAN.map((h) => (
                <li key={h}>
                  <Typography.Paragraph style={{ marginBottom: 8 }}>{h}</Typography.Paragraph>
                </li>
              ))}
            </ul>
          </Card>
        </Col>
      </Row>
    </>
  )
}
