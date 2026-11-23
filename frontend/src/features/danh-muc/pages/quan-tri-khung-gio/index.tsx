import { LeftOutlined, PlusOutlined, RightOutlined, ThunderboltOutlined } from '@ant-design/icons'
import { Button, Card, Empty, Flex, Progress, Select, Spin, Typography } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useMemo, useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import { SinhKhungGioModal } from '@/features/danh-muc/pages/quan-tri-khung-gio/components/sinh-khung-gio-modal'
import { SuaKhungGioModal } from '@/features/danh-muc/pages/quan-tri-khung-gio/components/sua-khung-gio-modal'
import { TaoKhungGioModal } from '@/features/danh-muc/pages/quan-tri-khung-gio/components/tao-khung-gio-modal'
import { useKhungGioList } from '@/features/danh-muc/pages/quan-tri-khung-gio/hooks/use-khung-gio'
import type { KhungGio } from '@/features/danh-muc/types/danh-muc'
import { formatGio, toDateOnly } from '@/utils/format'

const TEN_THU = ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7']

/** Thứ 2 của tuần chứa ngày d. */
const dauTuan = (d: Dayjs) => d.subtract((d.day() + 6) % 7, 'day').startOf('day')

function KhungGioItem({ k, onClick }: { k: KhungGio; onClick: () => void }) {
  const phanTram = Math.round((k.soLuongDaDat / k.soLuongToiDa) * 100)
  return (
    <Card size="small" hoverable onClick={onClick}>
      <Typography.Text strong>
        {formatGio(k.gioBatDau)} – {formatGio(k.gioKetThuc)}
      </Typography.Text>
      <Progress
        percent={phanTram}
        size="small"
        status={phanTram >= 100 ? 'exception' : 'normal'}
        format={() => `${k.soLuongDaDat}/${k.soLuongToiDa}`}
      />
    </Card>
  )
}

export default function AdminKhungGioPage() {
  const coSo = useCoSoQuanTri()
  const [chonCoSo, setChonCoSo] = useState<string>()
  const [tuan, setTuan] = useState(() => dauTuan(dayjs()))
  const [modal, setModal] = useState<'tao' | 'sinh' | null>(null)
  const [dangSua, setDangSua] = useState<KhungGio | null>(null)

  const coSoHoatDong = coSo.data?.filter((c) => c.trangThai)
  const maCoSo = chonCoSo ?? coSoHoatDong?.[0]?.maCoSo
  const ngayTrongTuan = useMemo(() => Array.from({ length: 7 }, (_, i) => tuan.add(i, 'day')), [tuan])
  const { data, isFetching } = useKhungGioList(
    maCoSo ? { maCoSo, tuNgay: toDateOnly(tuan), denNgay: toDateOnly(tuan.add(6, 'day')) } : null,
  )

  return (
    <>
      <PageHeader
        title="Khung giờ tiêm"
        description="Mở khung giờ tiêm dịch vụ cho từng cơ sở; người dân chọn khung giờ khi đặt lịch."
        extra={
          <>
            <Button icon={<PlusOutlined />} disabled={!maCoSo} onClick={() => setModal('tao')}>
              Thêm khung giờ
            </Button>
            <Button type="primary" icon={<ThunderboltOutlined />} disabled={!maCoSo} onClick={() => setModal('sinh')}>
              Sinh hàng loạt
            </Button>
          </>
        }
      />
      <Flex wrap gap={12} align="center" style={{ marginBottom: 16 }}>
        <Select
          placeholder="Chọn cơ sở"
          value={maCoSo}
          onChange={setChonCoSo}
          loading={coSo.isLoading}
          options={coSoHoatDong?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
          style={{ width: 320 }}
        />
        <Button icon={<LeftOutlined />} onClick={() => setTuan((t) => t.subtract(7, 'day'))} />
        <Button onClick={() => setTuan(dauTuan(dayjs()))}>Tuần này</Button>
        <Button icon={<RightOutlined />} onClick={() => setTuan((t) => t.add(7, 'day'))} />
        <Typography.Text strong>
          {tuan.format('DD/MM')} – {tuan.add(6, 'day').format('DD/MM/YYYY')}
        </Typography.Text>
      </Flex>
      <Spin spinning={isFetching}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(160px, 1fr))', gap: 12 }}>
          {ngayTrongTuan.map((ngay) => {
            const dsKhung = data?.filter((k) => k.ngay === toDateOnly(ngay)) ?? []
            const homNay = ngay.isSame(dayjs(), 'day')
            return (
              <Card
                key={ngay.valueOf()}
                size="small"
                title={`${TEN_THU[ngay.day()]} ${ngay.format('DD/MM')}`}
                styles={{ header: homNay ? { background: '#e6f4ff' } : undefined }}
              >
                <Flex vertical gap={8}>
                  {dsKhung.length === 0 && (
                    <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="Chưa có khung giờ" />
                  )}
                  {dsKhung.map((k) => (
                    <KhungGioItem key={k.maKhungGio} k={k} onClick={() => setDangSua(k)} />
                  ))}
                </Flex>
              </Card>
            )
          })}
        </div>
      </Spin>
      {maCoSo && (
        <>
          <TaoKhungGioModal open={modal === 'tao'} maCoSo={maCoSo} onClose={() => setModal(null)} />
          <SinhKhungGioModal open={modal === 'sinh'} maCoSo={maCoSo} onClose={() => setModal(null)} />
        </>
      )}
      <SuaKhungGioModal khungGio={dangSua} onClose={() => setDangSua(null)} />
    </>
  )
}
