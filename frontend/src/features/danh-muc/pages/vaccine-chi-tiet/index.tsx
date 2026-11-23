import { ArrowLeftOutlined } from '@ant-design/icons'
import {
  Alert,
  Button,
  Card,
  Col,
  Descriptions,
  Flex,
  Result,
  Row,
  Spin,
  Table,
  Tag,
  Typography,
  type TableColumnsType,
} from 'antd'
import { useNavigate, useParams } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { ThemVaoGioButton } from '@/features/dat-lich/components/them-vao-gio-button'
import { DON_VI_TINH, DUONG_DUNG, LOAI_CHUONG_TRINH } from '@/constants/status'
import { useVaccine } from '@/features/danh-muc/hooks/use-vaccine'
import { VaccineImage } from '@/features/danh-muc/pages/vaccine/components/vaccine-card'
import { PATHS } from '@/app/routes/paths'
import type { PhacDo } from '@/features/danh-muc/types/vaccine'
import { formatDoTuoi, formatLieuLuong, formatTien, formatTuoi } from '@/utils/format'

const phacDoColumns: TableColumnsType<PhacDo> = [
  { title: 'Mũi', dataIndex: 'muiThu', width: 70, align: 'center' },
  {
    title: 'Khoảng cách tối thiểu',
    dataIndex: 'khoangCachNgay',
    render: (v: number, p) => (p.muiThu === 1 ? 'Mũi đầu tiên' : `${v} ngày sau mũi ${p.muiThu - 1}`),
  },
  {
    title: 'Tuổi tối thiểu',
    dataIndex: 'doTuoiToiThieu',
    render: (v: number | null) => (v == null ? '—' : formatTuoi(v)),
  },
  { title: 'Ghi chú', dataIndex: 'ghiChu' },
]

export default function VaccineDetailPage() {
  const { id = '' } = useParams()
  const navigate = useNavigate()
  const { data: v, isError } = useVaccine(id)

  if (isError) return <Result status="404" title="Không tìm thấy vaccine" />
  if (!v) return <Spin style={{ display: 'block', margin: '80px auto' }} />

  return (
    <>
      <PageHeader
        title={v.tenVaccine}
        description={v.quocGiaHang ? `${v.tenHang} (${v.quocGiaHang})` : v.tenHang}
        extra={
          <Button icon={<ArrowLeftOutlined />} onClick={() => navigate(PATHS.VACCINE)}>
            Danh mục vaccine
          </Button>
        }
      />
      <Row gutter={[16, 16]}>
        <Col xs={24} lg={8}>
          <Card cover={<VaccineImage hinhAnh={v.hinhAnh} height={240} />}>
            <Flex vertical gap={12}>
              <Typography.Title level={3} style={{ margin: 0, color: '#cf1322' }}>
                {formatTien(v.gia)}
              </Typography.Title>
              <ThemVaoGioButton maVaccine={v.maVaccine} tenVaccine={v.tenVaccine} block />
            </Flex>
          </Card>
        </Col>
        <Col xs={24} lg={16}>
          <Flex vertical gap={16}>
            <Card title="Thông tin vaccine">
              <Descriptions
                column={{ xs: 1, md: 2 }}
                items={[
                  { label: 'Chương trình', children: <StatusTag map={LOAI_CHUONG_TRINH} value={v.loaiChuongTrinh} /> },
                  { label: 'Hãng sản xuất', children: v.tenHang },
                  { label: 'Nguồn gốc', children: v.nguonGoc ?? '—' },
                  { label: 'Độ tuổi tiêm', children: formatDoTuoi(v.doTuoiTu, v.doTuoiDen) },
                  { label: 'Số mũi', children: v.soMui },
                  {
                    label: 'Quy cách',
                    children: v.donViTinh
                      ? `${DON_VI_TINH[v.donViTinh]?.label ?? v.donViTinh} ${v.soLieuMoiDonVi} liều`
                      : '—',
                  },
                  { label: 'Liều lượng', children: formatLieuLuong(v.lieuLuong) || '—' },
                  {
                    label: 'Đường dùng',
                    children: v.duongDung ? <StatusTag map={DUONG_DUNG} value={v.duongDung} /> : '—',
                  },
                  {
                    label: 'Phòng bệnh',
                    span: 'filled',
                    children: (
                      <Flex wrap gap={4}>
                        {v.dsNhomBenh.map((n) => (
                          <Tag key={n.maNhomBenh} color="blue">
                            {n.tenNhomBenh}
                          </Tag>
                        ))}
                      </Flex>
                    ),
                  },
                ]}
              />
              {v.moTa && (
                <Typography.Paragraph style={{ marginTop: 16, whiteSpace: 'pre-line' }}>{v.moTa}</Typography.Paragraph>
              )}
              {v.chongChiDinh && <Alert type="warning" showIcon title="Chống chỉ định" description={v.chongChiDinh} />}
            </Card>
            <Card title="Phác đồ tiêm">
              <Table
                rowKey="maPhacDo"
                columns={phacDoColumns}
                dataSource={v.dsPhacDo}
                pagination={false}
                size="middle"
              />
            </Card>
          </Flex>
        </Col>
      </Row>
    </>
  )
}
