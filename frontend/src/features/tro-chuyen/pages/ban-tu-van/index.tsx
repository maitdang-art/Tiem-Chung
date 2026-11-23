import { Card, Col, Input, Row, Segmented } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { TRANG_THAI_CUOC } from '@/features/tro-chuyen/constants'
import { DanhSachYeuCau } from '@/features/tro-chuyen/pages/ban-tu-van/components/danh-sach-yeu-cau'
import { KhungHoTro } from '@/features/tro-chuyen/pages/ban-tu-van/components/khung-ho-tro'
import { useDanhSachTuVan } from '@/features/tro-chuyen/pages/ban-tu-van/hooks/use-tu-van'
import type { CuocTroChuyenQuery } from '@/features/tro-chuyen/types/chat-ai'

type Loc = 'dang-xu-ly' | 'cho' | 'cua-toi' | 'da-dong'

const BO_LOC: Record<Loc, CuocTroChuyenQuery> = {
  'dang-xu-ly': {},
  cho: { trangThai: TRANG_THAI_CUOC.CHO_NHAN_VIEN },
  'cua-toi': { trangThai: TRANG_THAI_CUOC.DANG_HO_TRO, cuaToi: true },
  'da-dong': { trangThai: TRANG_THAI_CUOC.DA_DONG },
}

const CHIEU_CAO = 'calc(100vh - 210px)'

export default function StaffTuVanPage() {
  const [loc, setLoc] = useState<Loc>('dang-xu-ly')
  const [tuKhoa, setTuKhoa] = useState('')
  const [dangChon, setDangChon] = useState<string | null>(null)
  const { data, isLoading } = useDanhSachTuVan({ ...BO_LOC[loc], filter: tuKhoa || undefined, perPage: 50 })

  return (
    <>
      <PageHeader
        title="Tư vấn trực tuyến"
        description="Tiếp nhận yêu cầu “Gặp nhân viên” từ khung chat của người dân; xem cả phần đã trao đổi với trợ lý AI."
      />
      <Row gutter={16}>
        <Col xs={24} md={9} xl={7}>
          <Card styles={{ body: { padding: 0, height: CHIEU_CAO, display: 'flex', flexDirection: 'column' } }}>
            <div style={{ padding: 12, borderBottom: '1px solid #f0f0f0' }}>
              <Segmented
                block
                size="small"
                value={loc}
                onChange={(v) => setLoc(v as Loc)}
                options={[
                  { label: 'Đang xử lý', value: 'dang-xu-ly' },
                  { label: 'Đang chờ', value: 'cho' },
                  { label: 'Của tôi', value: 'cua-toi' },
                  { label: 'Đã đóng', value: 'da-dong' },
                ]}
              />
              <Input.Search
                allowClear
                placeholder="Tìm theo tên, số điện thoại"
                onSearch={setTuKhoa}
                style={{ marginTop: 8 }}
              />
            </div>
            <div style={{ overflowY: 'auto', flex: 1 }}>
              <DanhSachYeuCau data={data?.data ?? []} loading={isLoading} dangChon={dangChon} onChon={setDangChon} />
            </div>
          </Card>
        </Col>
        <Col xs={24} md={15} xl={17}>
          <Card styles={{ body: { padding: 0, height: CHIEU_CAO } }}>
            <KhungHoTro id={dangChon} />
          </Card>
        </Col>
      </Row>
    </>
  )
}
