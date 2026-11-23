import { Card, Flex, Typography } from 'antd'
import type { ReactNode } from 'react'

/** Khung chung cho các trang đăng nhập / đăng ký / OTP. */
export function AuthCard({
  title,
  description,
  children,
}: {
  title: string
  description?: ReactNode
  children: ReactNode
}) {
  return (
    <Flex justify="center" style={{ padding: '32px 0' }}>
      <Card style={{ width: '100%', maxWidth: 440 }}>
        <Typography.Title level={3} style={{ marginTop: 0, textAlign: 'center' }}>
          {title}
        </Typography.Title>
        {description && (
          <Typography.Paragraph type="secondary" style={{ textAlign: 'center' }}>
            {description}
          </Typography.Paragraph>
        )}
        {children}
      </Card>
    </Flex>
  )
}
