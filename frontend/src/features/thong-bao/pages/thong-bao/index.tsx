import { useQuery } from '@tanstack/react-query'
import { Badge, Button, Card, Empty, Flex, Pagination, Segmented, Spin, Typography } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { LOAI_THONG_BAO } from '@/constants/status'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { THONG_BAO_KEYS } from '@/features/thong-bao/hooks/use-thong-bao'
import thongBaoService from '@/features/thong-bao/api/thong-bao-service'
import { formatNgayGio } from '@/utils/format'

const PER_PAGE = 10

export default function ThongBaoPage() {
  const [page, setPage] = useState(1)
  const [chiChuaDoc, setChiChuaDoc] = useState(false)

  const { data, isLoading } = useQuery({
    queryKey: [...THONG_BAO_KEYS.all, page, chiChuaDoc],
    queryFn: async () => (await thongBaoService.getAll({ currentPage: page, perPage: PER_PAGE, chiChuaDoc })).data,
  })
  const daDoc = useBaseMutation({
    mutationFn: (id: string) => thongBaoService.danhDauDaDoc(id),
    invalidateQueries: [THONG_BAO_KEYS.all],
    successMessage: false,
  })
  const tatCa = useBaseMutation({
    mutationFn: () => thongBaoService.danhDauTatCa(),
    invalidateQueries: [THONG_BAO_KEYS.all],
    successMessage: 'Đã đánh dấu tất cả là đã đọc',
  })

  return (
    <>
      <PageHeader
        title="Thông báo"
        extra={
          <>
            <Segmented
              value={chiChuaDoc ? 'chua-doc' : 'tat-ca'}
              onChange={(v) => {
                setChiChuaDoc(v === 'chua-doc')
                setPage(1)
              }}
              options={[
                { label: 'Tất cả', value: 'tat-ca' },
                { label: 'Chưa đọc', value: 'chua-doc' },
              ]}
            />
            <Button onClick={() => tatCa.mutate()} loading={tatCa.isPending}>
              Đánh dấu đã đọc tất cả
            </Button>
          </>
        }
      />
      <Spin spinning={isLoading}>
        {data && data.data.length === 0 && <Empty description="Không có thông báo" />}
        <Flex vertical gap={12}>
          {data?.data.map((tb) => (
            <Card
              key={tb.maThongBao}
              size="small"
              hoverable={!tb.daDoc}
              onClick={() => !tb.daDoc && daDoc.mutate(tb.maThongBao)}
              style={{ background: tb.daDoc ? undefined : '#f0f7ff' }}
            >
              <Flex justify="space-between" gap={12} align="flex-start">
                <div>
                  <Flex gap={8} align="center">
                    {!tb.daDoc && <Badge status="processing" />}
                    <Typography.Text strong>{tb.tieuDe}</Typography.Text>
                    <StatusTag map={LOAI_THONG_BAO} value={tb.loaiThongBao} />
                  </Flex>
                  <Typography.Paragraph style={{ margin: '4px 0 0', whiteSpace: 'pre-line' }}>
                    {tb.noiDung}
                  </Typography.Paragraph>
                </div>
                <Typography.Text type="secondary" style={{ whiteSpace: 'nowrap' }}>
                  {formatNgayGio(tb.ngayTao)}
                </Typography.Text>
              </Flex>
            </Card>
          ))}
        </Flex>
        {data && data.totalCount > PER_PAGE && (
          <Flex justify="center" style={{ marginTop: 16 }}>
            <Pagination current={page} pageSize={PER_PAGE} total={data.totalCount} onChange={setPage} />
          </Flex>
        )}
      </Spin>
    </>
  )
}
