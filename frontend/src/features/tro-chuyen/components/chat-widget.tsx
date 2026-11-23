import { CloseOutlined, MessageOutlined, RobotOutlined } from '@ant-design/icons'
import { Button, Card, Flex, FloatButton, Typography } from 'antd'
import { useState } from 'react'
import { useLocation } from 'react-router'
import { ChatPanel } from './chat-panel'
import { useTroChuyen } from '@/features/tro-chuyen/hooks/use-tro-chuyen'
import { PATHS } from '@/app/routes/paths'

/**
 * Nút chat nổi góc màn hình (Chatbot AI -> "Gặp nhân viên").
 * Gắn sẵn trong PublicLayout; ẩn ở trang /tu-van vì trang đó đã có khung chat đầy đủ.
 */
export function ChatWidget() {
  const { pathname } = useLocation()
  const [mo, setMo] = useState(false)
  const chat = useTroChuyen()

  if (pathname.startsWith(PATHS.TU_VAN)) return null

  return (
    <>
      {mo && (
        <Card
          size="small"
          style={{
            position: 'fixed',
            right: 24,
            bottom: 92,
            zIndex: 1000,
            width: 'min(400px, calc(100vw - 32px))',
            boxShadow: '0 6px 24px rgba(0,0,0,0.15)',
          }}
          styles={{ body: { padding: 0 } }}
          title={
            <Flex align="center" gap={8}>
              <RobotOutlined style={{ color: '#722ed1' }} />
              <Typography.Text strong>Tư vấn tiêm chủng</Typography.Text>
            </Flex>
          }
          extra={
            <Button type="text" size="small" icon={<CloseOutlined />} onClick={() => setMo(false)} aria-label="Đóng" />
          }
        >
          <ChatPanel chat={chat} chieuCaoTinNhan="min(380px, calc(100vh - 380px))" dangHienThi={mo} />
        </Card>
      )}
      <FloatButton
        type="primary"
        icon={mo ? <CloseOutlined /> : <MessageOutlined />}
        tooltip={mo ? 'Đóng khung chat' : 'Hỏi trợ lý tiêm chủng'}
        badge={{ count: mo ? 0 : (chat.thongTin?.soTinChuaDoc ?? 0) }}
        onClick={() => setMo((v) => !v)}
        style={{ insetInlineEnd: 24, insetBlockEnd: 24 }}
      />
    </>
  )
}
