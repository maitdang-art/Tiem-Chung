import { Alert, Button, Card, Col, Collapse, Empty, Flex, Row, Spin, Typography } from 'antd'
import { useNavigate } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { LichTcmrTable } from '@/features/tcmr/components/lich-tcmr-table'
import { VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { DotCard } from '@/features/tcmr/pages/dot-tiem/components/dot-card'
import { useDotDangMo, useLichQuocGia } from '@/features/tcmr/pages/dot-tiem/hooks/use-dot-tiem'
import { PATHS } from '@/app/routes/paths'

export default function DotTiemPage() {
  const navigate = useNavigate()
  const { user } = useAuth()
  const dot = useDotDangMo()
  const lich = useLichQuocGia()
  const laNguoiDan = user?.vaiTro === VAI_TRO.NGUOI_DAN

  return (
    <>
      <PageHeader
        title="Tiêm chủng mở rộng"
        description="Các đợt tiêm miễn phí của Nhà nước cho trẻ em và phụ nữ có thai tại trạm y tế phường."
      />
      <Flex vertical gap={16}>
        <Card>
          <Typography.Paragraph style={{ margin: 0 }}>
            Theo Nghị định 13/2024/NĐ-CP, tiêm chủng mở rộng (TCMR) là chương trình Nhà nước cấp vắc xin và tổ chức tiêm{' '}
            <strong>miễn phí, bắt buộc</strong> cho trẻ em và phụ nữ có thai. Việc tiêm được tổ chức theo{' '}
            <strong>đợt</strong> với lịch cố định tại trạm y tế phường. Hệ thống dựa vào ngày sinh và sổ tiêm chủng để
            biết mũi nào của từng người đã đến hạn; bạn chỉ cần chọn đợt phù hợp và đăng ký, không cần chờ duyệt.
          </Typography.Paragraph>
        </Card>

        {!user && (
          <Alert
            type="info"
            showIcon
            title="Đăng nhập để xem mũi tiêm đến hạn của gia đình và đăng ký tham gia đợt tiêm."
            action={<Button onClick={() => navigate(PATHS.DANG_NHAP)}>Đăng nhập</Button>}
          />
        )}

        <Typography.Title level={4} style={{ margin: 0 }}>
          Đợt tiêm sắp tới
        </Typography.Title>
        <Spin spinning={dot.isLoading}>
          {dot.data?.length === 0 && <Empty description="Hiện chưa có đợt tiêm chủng mở rộng nào sắp diễn ra." />}
          <Row gutter={[16, 16]}>
            {dot.data?.map((d) => (
              <Col key={d.maDot} xs={24} xl={12}>
                <DotCard dot={d} choPhepDangKy={laNguoiDan} />
              </Col>
            ))}
          </Row>
        </Spin>

        <Collapse
          items={[
            {
              key: 'lich',
              label: 'Lịch tiêm chủng mở rộng quốc gia',
              children: <LichTcmrTable data={lich.data} loading={lich.isLoading} />,
            },
          ]}
        />
      </Flex>
    </>
  )
}
