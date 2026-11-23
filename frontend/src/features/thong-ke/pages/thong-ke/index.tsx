import {
  AlertOutlined,
  DollarOutlined,
  FileTextOutlined,
  MedicineBoxOutlined,
  TeamOutlined,
  WarningOutlined,
} from '@ant-design/icons'
import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { Card, Col, DatePicker, Flex, Row, Select, Spin, Statistic, Typography } from 'antd'
import dayjs, { type Dayjs } from 'dayjs'
import { useState, type ReactNode } from 'react'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { MUC_DO_PHAN_UNG } from '@/constants/status'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import {
  ChuongTrinhChart,
  MuiTheoNgayChart,
  PhieuTheoTrangThaiChart,
  TopVaccineChart,
} from '@/features/thong-ke/pages/thong-ke/components/thong-ke-charts'
import { PATHS } from '@/app/routes/paths'
import thongKeService from '@/features/thong-ke/api/thong-ke-service'
import type { ThongKeQuery } from '@/features/thong-ke/types/thong-ke'
import { toDateOnly } from '@/utils/format'

/** formatTien hiển thị 0 là "Miễn phí" – doanh thu cần hiện 0 đ. */
const tien = (v: number) => `${v.toLocaleString('vi-VN')} đ`

function StatCard({
  title,
  value,
  icon,
  extra,
}: {
  title: string
  value: string | number
  icon: ReactNode
  extra?: ReactNode
}) {
  return (
    <Card size="small" style={{ height: '100%' }}>
      <Statistic title={title} value={value} prefix={icon} />
      {extra && <Typography.Text type="secondary">{extra}</Typography.Text>}
    </Card>
  )
}

export default function AdminDashboardPage() {
  const navigate = useNavigate()
  const coSo = useCoSoQuanTri()
  const [khoang, setKhoang] = useState<[Dayjs, Dayjs]>(() => [dayjs().subtract(29, 'day'), dayjs()])
  const [maCoSo, setMaCoSo] = useState<string>()
  const query: ThongKeQuery = { tuNgay: toDateOnly(khoang[0]), denNgay: toDateOnly(khoang[1]), maCoSo }

  const { data: tk, isFetching } = useQuery({
    queryKey: ['thong-ke', query],
    queryFn: async () => (await thongKeService.get(query)).data,
    placeholderData: keepPreviousData,
  })

  return (
    <>
      <PageHeader
        title="Thống kê tiêm chủng"
        description="Số mũi tiêm, phiếu đăng ký, doanh thu và phản ứng sau tiêm theo khoảng thời gian."
        extra={
          <>
            <Select
              allowClear
              placeholder="Toàn thành phố"
              value={maCoSo}
              onChange={setMaCoSo}
              options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
              style={{ width: 260 }}
            />
            <DatePicker.RangePicker
              format="DD/MM/YYYY"
              allowClear={false}
              value={khoang}
              onChange={(v) => v?.[0] && v[1] && setKhoang([v[0], v[1]])}
              disabledDate={(d) => d.isAfter(dayjs(), 'day')}
              presets={[
                { label: '7 ngày qua', value: [dayjs().subtract(6, 'day'), dayjs()] },
                { label: '30 ngày qua', value: [dayjs().subtract(29, 'day'), dayjs()] },
                { label: 'Tháng này', value: [dayjs().startOf('month'), dayjs()] },
                { label: 'Năm nay', value: [dayjs().startOf('year'), dayjs()] },
              ]}
            />
          </>
        }
      />
      <Spin spinning={isFetching}>
        {tk && (
          <Flex vertical gap={16}>
            <Row gutter={[16, 16]}>
              <Col xs={12} lg={8} xxl={4}>
                <StatCard title="Mũi đã tiêm" value={tk.tongMuiDaTiem} icon={<MedicineBoxOutlined />} />
              </Col>
              <Col xs={12} lg={8} xxl={4}>
                <StatCard title="Người được tiêm" value={tk.soNguoiDuocTiem} icon={<TeamOutlined />} />
              </Col>
              <Col xs={12} lg={8} xxl={4}>
                <StatCard title="Phiếu đăng ký" value={tk.tongPhieu} icon={<FileTextOutlined />} />
              </Col>
              <Col xs={12} lg={8} xxl={4}>
                <StatCard
                  title="Doanh thu"
                  value={tien(tk.doanhThu.doanhThu)}
                  icon={<DollarOutlined />}
                  extra={`Thu ${tien(tk.doanhThu.tongThu)} · hoàn ${tien(tk.doanhThu.tongHoan)}`}
                />
              </Col>
              <Col xs={12} lg={8} xxl={4}>
                <StatCard
                  title="Phản ứng sau tiêm"
                  value={tk.phanUng.soCaPhanUng}
                  icon={<AlertOutlined />}
                  extra={`trên ${tk.phanUng.soCaTheoDoi} ca theo dõi`}
                />
              </Col>
              <Col xs={12} lg={8} xxl={4}>
                <Card size="small" hoverable style={{ height: '100%' }} onClick={() => navigate(PATHS.QT_KHO)}>
                  <Statistic
                    title="Cảnh báo kho"
                    value={tk.kho.soTonThap + tk.kho.soLoSapHetHan + tk.kho.soLoDaHetHan}
                    prefix={<WarningOutlined />}
                  />
                  <Typography.Text type="secondary">
                    {tk.kho.soTonThap} tồn thấp · {tk.kho.soLoSapHetHan} sắp hết hạn · {tk.kho.soLoDaHetHan} hết hạn
                  </Typography.Text>
                </Card>
              </Col>
            </Row>
            <Card title="Số mũi tiêm theo ngày">
              <MuiTheoNgayChart data={tk.muiTiemTheoNgay} />
            </Card>
            <Row gutter={[16, 16]}>
              <Col xs={24} xl={14}>
                <Card title="Vaccine được tiêm nhiều nhất" style={{ height: '100%' }}>
                  <TopVaccineChart data={tk.topVaccine} />
                </Card>
              </Col>
              <Col xs={24} xl={10}>
                <Card title="Tiêm chủng mở rộng và dịch vụ" style={{ height: '100%' }}>
                  <ChuongTrinhChart data={tk.muiTheoChuongTrinh} />
                </Card>
              </Col>
              <Col xs={24} xl={14}>
                <Card title="Phiếu đăng ký theo trạng thái" style={{ height: '100%' }}>
                  <PhieuTheoTrangThaiChart data={tk.phieuTheoTrangThai} />
                </Card>
              </Col>
              <Col xs={24} xl={10}>
                <Card title="Phản ứng sau tiêm theo mức độ" style={{ height: '100%' }}>
                  {tk.phanUng.theoMucDo.length === 0 ? (
                    <Typography.Text type="secondary">
                      Không ghi nhận phản ứng sau tiêm trong khoảng này.
                    </Typography.Text>
                  ) : (
                    <Flex vertical gap={12}>
                      {tk.phanUng.theoMucDo.map((x) => (
                        <Flex key={x.nhom} justify="space-between" align="center">
                          <StatusTag map={MUC_DO_PHAN_UNG} value={x.nhom} />
                          <Typography.Text strong>{x.soLuong} ca</Typography.Text>
                        </Flex>
                      ))}
                    </Flex>
                  )}
                </Card>
              </Col>
            </Row>
          </Flex>
        )}
      </Spin>
    </>
  )
}
