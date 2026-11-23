import { CalendarOutlined } from '@ant-design/icons'
import { Card, Col, Empty, Flex, Row, Spin, Statistic, Typography } from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { MoiTiemPanel } from '@/features/tcmr/components/moi-tiem-panel'
import { TRANG_THAI_DOT } from '@/constants/status'
import { useDotMoiTiem } from '@/features/tcmr/hooks/use-moi-tiem'
import { formatNgay } from '@/utils/format'

/**
 * Lễ tân trạm y tế: mời tiêm chủng mở rộng cho các đợt của trạm – trẻ thuộc địa bàn phường/xã.
 * Hồ sơ có tài khoản nhận thông báo tự động; hồ sơ đăng ký tại quầy (chưa có tài khoản) cần gọi điện / in giấy mời.
 */
export default function MoiTiemPage() {
  const { data, isLoading } = useDotMoiTiem()
  const [chon, setChon] = useState<string | null>(null)
  const dot = data?.find((d) => d.maDot === chon) ?? data?.[0]

  return (
    <>
      <PageHeader
        title="Mời tiêm chủng mở rộng"
        description="Trẻ thuộc địa bàn của cơ sở đến hạn tiêm: hệ thống tự gửi thông báo cho tài khoản; hồ sơ chưa có tài khoản cần gọi điện hoặc gửi giấy mời."
      />
      <Spin spinning={isLoading}>
        {data?.length === 0 && <Empty description="Cơ sở chưa có đợt tiêm chủng mở rộng nào sắp diễn ra." />}
        <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
          {data?.map((d) => (
            <Col key={d.maDot} xs={24} md={12} xl={8}>
              <Card
                hoverable
                size="small"
                onClick={() => setChon(d.maDot)}
                style={
                  d.maDot === dot?.maDot
                    ? { borderColor: 'var(--tc-color-primary)', boxShadow: '0 0 0 1px var(--tc-color-primary)' }
                    : undefined
                }
              >
                <Flex justify="space-between" gap={8} align="flex-start">
                  <Typography.Text strong>{d.tenDot}</Typography.Text>
                  <StatusTag map={TRANG_THAI_DOT} value={d.trangThai} />
                </Flex>
                <Typography.Text type="secondary">
                  <CalendarOutlined /> {formatNgay(d.ngayBatDau)}
                  {d.ngayKetThuc !== d.ngayBatDau ? ` – ${formatNgay(d.ngayKetThuc)}` : ''} ·{' '}
                  {d.phamVi.length ? d.phamVi.map((p) => p.tenPhuongXa).join(', ') : 'Toàn thành phố'}
                </Typography.Text>
                <Row gutter={8} style={{ marginTop: 8 }}>
                  <Col span={8}>
                    <Statistic
                      title="Đã đăng ký"
                      value={d.soDaDangKy}
                      suffix={`/${d.soLuongToiDa}`}
                      styles={{ content: { fontSize: 18 } }}
                    />
                  </Col>
                  <Col span={8}>
                    <Statistic title="Mời qua TK" value={d.soDaMoiTaiKhoan} styles={{ content: { fontSize: 18 } }} />
                  </Col>
                  <Col span={8}>
                    <Statistic
                      title="Chờ liên hệ"
                      value={d.soChoLienHe}
                      suffix={`/${d.soCanLienHe}`}
                      styles={{ content: { fontSize: 18, color: d.soChoLienHe ? '#d48806' : undefined } }}
                    />
                  </Col>
                </Row>
              </Card>
            </Col>
          ))}
        </Row>
        {dot && (
          <Card title={dot.tenDot}>
            <MoiTiemPanel key={dot.maDot} dot={dot} soChoLienHe={dot.soChoLienHe} />
          </Card>
        )}
      </Spin>
    </>
  )
}
