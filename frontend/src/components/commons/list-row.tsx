import { Flex } from 'antd'
import type { CSSProperties, ReactNode } from 'react'

interface Props {
  children: ReactNode
  /** Nút thao tác bên phải. */
  actions?: ReactNode
  onClick?: () => void
  /** Đang được chọn – tô nền. */
  active?: boolean
  style?: CSSProperties
}

/** Một dòng trong danh sách đơn giản (thay cho List.Item đã ngừng hỗ trợ ở Ant Design 6). */
export function ListRow({ children, actions, onClick, active, style }: Props) {
  return (
    <Flex
      align="center"
      gap={16}
      onClick={onClick}
      style={{
        padding: '12px 0',
        borderBottom: '1px solid #f0f0f0',
        cursor: onClick ? 'pointer' : undefined,
        background: active ? '#e6f4ff' : undefined,
        ...style,
      }}
    >
      <div style={{ flex: 1, minWidth: 0 }}>{children}</div>
      {actions && <Flex gap={8}>{actions}</Flex>}
    </Flex>
  )
}
