import { ExperimentOutlined } from '@ant-design/icons'
import { Button, Card, Col, Input, Row, Table, Typography, type TableColumnsType } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_THANH_TOAN_PHIEU } from '@/constants/status'
import { LOAI_PHIEU } from '@/features/tai-co-so/constants'
import { TheoDoiPanel } from '@/features/tai-co-so/pages/tiem-chung/components/theo-doi-panel'
import { TiemDrawer } from '@/features/tai-co-so/pages/tiem-chung/components/tiem-drawer'
import { useHangChoTiem } from '@/features/tai-co-so/pages/tiem-chung/hooks/use-tiem-chung'
import type { PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'
import { formatTuoi } from '@/utils/format'

export default function TiemChungPage() {
  const [tuKhoa, setTuKhoa] = useState('')
  const [maPhieu, setMaPhieu] = useState<string | null>(null)
  const { data, isLoading } = useHangChoTiem(tuKhoa)

  const columns: TableColumnsType<PhieuTaiCoSo> = [
    {
      title: 'Người tiêm',
      key: 'nguoiTiem',
      render: (_, p) => (
        <>
          <Typography.Text strong>{p.hoTen}</Typography.Text> <StatusTag map={LOAI_PHIEU} value={p.loaiPhieu} />
          <br />
          <Typography.Text type="secondary">
            {formatTuoi(p.tuoiThang)} · {p.soDon}
          </Typography.Text>
        </>
      ),
    },
    {
      title: 'Mũi được chỉ định',
      key: 'mui',
      render: (_, p) =>
        p.chiTiet
          .filter((c) => c.trangThai === 'DUOC_CHI_DINH')
          .map((c) => `${c.tenVaccine} (mũi ${c.muiThu})`)
          .join(', '),
    },
    {
      title: 'Thanh toán',
      dataIndex: 'trangThaiThanhToan',
      width: 140,
      render: (v: string) => <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={v} />,
    },
    {
      title: '',
      key: 'thaoTac',
      width: 100,
      render: (_, p) => (
        <Button type="primary" icon={<ExperimentOutlined />} onClick={() => setMaPhieu(p.maPhieu)}>
          Tiêm
        </Button>
      ),
    },
  ]

  return (
    <>
      <PageHeader
        title="Tiêm & theo dõi sau tiêm"
        description="Tiêm các mũi bác sĩ đã chỉ định và theo dõi tại chỗ ít nhất 30 phút (Nghị định 104/2016/NĐ-CP)."
        extra={
          <Input.Search
            allowClear
            placeholder="Số đơn, SĐT, họ tên"
            style={{ width: 240 }}
            onSearch={(v) => setTuKhoa(v.trim())}
          />
        }
      />
      <Row gutter={[16, 16]}>
        <Col xs={24} xl={14}>
          <Card title={`Chờ tiêm (${data?.length ?? 0})`}>
            <Table
              rowKey="maPhieu"
              columns={columns}
              dataSource={data}
              loading={isLoading}
              pagination={false}
              locale={{ emptyText: 'Chưa có người chờ tiêm' }}
              scroll={{ x: 600 }}
            />
          </Card>
        </Col>
        <Col xs={24} xl={10}>
          <TheoDoiPanel />
        </Col>
      </Row>
      <TiemDrawer maPhieu={maPhieu} onClose={() => setMaPhieu(null)} />
    </>
  )
}
