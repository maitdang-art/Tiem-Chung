import { useQuery } from '@tanstack/react-query'
import { Card, Empty, Flex, Input, Tag, Typography } from 'antd'
import { useState } from 'react'
import taiLieuAiService from '@/features/tro-chuyen/api/tai-lieu-ai-service'

/** Thử truy vấn kho tri thức: xem những đoạn tài liệu AI sẽ nhận được cho một câu hỏi (RAG). */
export function TimThuCard() {
  const [cauHoi, setCauHoi] = useState('')
  const { data, isFetching } = useQuery({
    queryKey: ['tai-lieu-ai', 'tim-thu', cauHoi],
    queryFn: async () => (await taiLieuAiService.timThu(cauHoi)).data,
    enabled: cauHoi.length > 0,
  })

  return (
    <Card title="Thử tìm trong kho tri thức" size="small">
      <Input.Search
        placeholder="Ví dụ: sau tiêm bị sốt bao nhiêu độ thì đi viện?"
        enterButton="Tìm"
        loading={isFetching}
        onSearch={(v) => setCauHoi(v.trim())}
        allowClear
      />
      <Flex vertical gap={8} style={{ marginTop: 12 }}>
        {cauHoi && data?.length === 0 && <Empty description="Không có đoạn tài liệu nào liên quan" />}
        {data?.map((d, i) => (
          <Card
            key={i}
            size="small"
            type="inner"
            title={<Typography.Text strong>{d.nguon}</Typography.Text>}
            extra={<Tag>Điểm {d.diem}</Tag>}
          >
            <Typography.Paragraph
              style={{ whiteSpace: 'pre-line', margin: 0 }}
              ellipsis={{ rows: 4, expandable: true }}
            >
              {d.noiDung}
            </Typography.Paragraph>
          </Card>
        ))}
      </Flex>
    </Card>
  )
}
