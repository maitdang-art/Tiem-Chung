import { Button, Card, Empty, Flex, Progress, Tag, Typography } from 'antd'
import dayjs from 'dayjs'
import { useState } from 'react'
import { ListRow } from '@/components/commons/list-row'
import { StatusTag } from '@/components/commons/status-tag'
import { VI_TRI_TIEM } from '@/constants/status'
import { SO_PHUT_THEO_DOI } from '@/constants/tai-co-so'
import { KetThucTheoDoiModal } from '@/pages/staff/tiem-chung/components/ket-thuc-theo-doi-modal'
import { useDangTheoDoi, useNow } from '@/pages/staff/tiem-chung/hooks/use-tiem-chung'
import type { TheoDoi } from '@/types/tai-co-so'

const TONG_MS = SO_PHUT_THEO_DOI * 60_000

/** "mm:ss" */
const dinhDangConLai = (ms: number) => {
  const giay = Math.ceil(ms / 1000)
  return `${String(Math.floor(giay / 60)).padStart(2, '0')}:${String(giay % 60).padStart(2, '0')}`
}

/** Danh sách người đang theo dõi sau tiêm, đếm ngược đến đủ 30 phút. */
export function TheoDoiPanel() {
  const { data, isLoading } = useDangTheoDoi()
  const now = useNow()
  const [dangChon, setDangChon] = useState<TheoDoi | null>(null)
  const conLai = (t: TheoDoi) => dayjs(t.thoiGianDuKienKetThuc).valueOf() - now

  return (
    <Card title={`Đang theo dõi sau tiêm (${data?.length ?? 0})`} loading={isLoading}>
      {data?.length === 0 ? (
        <Empty description="Không có ai đang theo dõi" />
      ) : (
        data?.map((t) => {
          const ms = conLai(t)
          const du = ms <= 0
          return (
            <ListRow
              key={t.maTheoDoi}
              actions={
                <Button type={du ? 'primary' : 'default'} onClick={() => setDangChon(t)}>
                  Kết thúc
                </Button>
              }
            >
              <Flex vertical gap={4} style={{ width: '100%' }}>
                <Flex gap={8} align="center" wrap>
                  <Typography.Text strong>{t.hoTen}</Typography.Text>
                  {du ? (
                    <Tag color="green">Đủ {SO_PHUT_THEO_DOI} phút</Tag>
                  ) : (
                    <Tag color="blue">Còn {dinhDangConLai(ms)}</Tag>
                  )}
                </Flex>
                <Typography.Text type="secondary">
                  {t.tenVaccine} – mũi {t.muiThu} · lô {t.soLo ?? '—'} ·{' '}
                  <StatusTag map={VI_TRI_TIEM} value={t.viTriTiem} />
                  tiêm lúc {dayjs(t.thoiGianBatDau).format('HH:mm')}
                </Typography.Text>
                <Progress
                  percent={Math.min(100, Math.round(((TONG_MS - Math.max(ms, 0)) / TONG_MS) * 100))}
                  status={du ? 'success' : 'active'}
                  showInfo={false}
                  size="small"
                />
              </Flex>
            </ListRow>
          )
        })
      )}
      <KetThucTheoDoiModal
        theoDoi={dangChon}
        chuaDuThoiGian={!!dangChon && conLai(dangChon) > 0}
        onClose={() => setDangChon(null)}
      />
    </Card>
  )
}
