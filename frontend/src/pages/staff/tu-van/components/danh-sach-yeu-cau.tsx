import { Badge, Empty, Flex, List, Typography } from 'antd'
import { StatusTag } from '@/components/commons/status-tag'
import { TRANG_THAI_CHAT } from '@/constants/status'
import type { CuocTroChuyen } from '@/types/chat-ai'
import { formatNgayGio } from '@/utils/format'

interface Props {
  data: CuocTroChuyen[]
  loading: boolean
  dangChon: string | null
  onChon: (id: string) => void
}

/** Cột trái của bàn tư vấn: các yêu cầu đang chờ / đang hỗ trợ. */
export function DanhSachYeuCau({ data, loading, dangChon, onChon }: Props) {
  if (!loading && data.length === 0) return <Empty description="Không có yêu cầu tư vấn" style={{ padding: 24 }} />

  return (
    <List
      loading={loading}
      dataSource={data}
      renderItem={(c) => (
        <List.Item
          onClick={() => onChon(c.maCuocTroChuyen)}
          style={{
            cursor: 'pointer',
            paddingInline: 12,
            background: c.maCuocTroChuyen === dangChon ? '#e6f4ff' : undefined,
          }}
        >
          <Flex vertical gap={2} style={{ width: '100%', minWidth: 0 }}>
            <Flex justify="space-between" align="center" gap={8}>
              <Typography.Text strong ellipsis>
                {c.tenNguoiDung ?? 'Người dân'}
                {c.tenHoSo && <Typography.Text type="secondary"> · hồ sơ {c.tenHoSo}</Typography.Text>}
              </Typography.Text>
              <Badge count={c.soTinChuaDoc} size="small" />
            </Flex>
            <Typography.Text type="secondary" ellipsis style={{ fontSize: 13 }}>
              {c.tinNhanCuoi ?? '—'}
            </Typography.Text>
            <Flex justify="space-between" align="center">
              <StatusTag map={TRANG_THAI_CHAT} value={c.trangThai} />
              <Typography.Text type="secondary" style={{ fontSize: 12 }}>
                {c.tenNhanVien ? `${c.tenNhanVien} · ` : ''}
                {formatNgayGio(c.ngayCapNhat)}
              </Typography.Text>
            </Flex>
          </Flex>
        </List.Item>
      )}
    />
  )
}
