import { SendOutlined } from '@ant-design/icons'
import { Alert, Badge, Button, Flex, Table, Tabs, Tag, Typography, type TableColumnsType } from 'antd'
import { StatusTag } from '@/components/ui/status-tag'
import { CanLienHeTable } from './can-lien-he-table'
import { KENH_MOI_TIEM, TRANG_THAI_MUI_DE_XUAT } from '@/constants/status'
import { useMoiTiemMutations, useXemTruocMoiTiem } from '@/features/tcmr/hooks/use-moi-tiem'
import type { UngVienMoiTiem } from '@/features/tcmr/types/tcmr'
import { formatTuoi } from '@/utils/format'

const columns: TableColumnsType<UngVienMoiTiem> = [
  {
    title: 'Người tiêm',
    dataIndex: 'hoTen',
    render: (ten: string, r) => (
      <>
        <div>{ten}</div>
        <small style={{ color: '#8c8c8c' }}>
          {formatTuoi(r.tuoiThang)} (tại ngày tiêm){r.tenPhuongXa ? ` · ${r.tenPhuongXa}` : ''}
        </small>
      </>
    ),
  },
  {
    title: 'Mời qua',
    dataIndex: 'chuTaiKhoan',
    responsive: ['md'],
    render: (ten: string, r) => (
      <>
        <div>
          {ten} <StatusTag map={KENH_MOI_TIEM} value={r.kenh} />
        </div>
        <small style={{ color: '#8c8c8c' }}>{r.soDienThoai}</small>
      </>
    ),
  },
  {
    title: 'Mũi cần tiêm',
    dataIndex: 'mui',
    render: (mui: UngVienMoiTiem['mui']) => (
      <Flex vertical gap={4}>
        {mui.map((m) => (
          <span key={m.maVaccine}>
            {m.tenVaccine} – mũi {m.muiThu} <StatusTag map={TRANG_THAI_MUI_DE_XUAT} value={m.trangThai} />
          </span>
        ))}
      </Flex>
    ),
  },
  {
    title: 'Tình trạng',
    width: 120,
    render: (_, r) =>
      r.daDangKy ? (
        <Tag color="green">Đã đăng ký</Tag>
      ) : r.daMoi ? (
        <Tag color="blue">Đã mời</Tag>
      ) : (
        <Tag color="gold">Sẽ mời</Tag>
      ),
  },
]

interface Props {
  dot: { maDot: string; tenDot: string; tenCoSo: string; ngayBatDau: string; ngayKetThuc: string }
  /** Số hồ sơ đang chờ liên hệ (hiện trên tab) */
  soChoLienHe?: number
}

/**
 * Mời tiêm một đợt TCMR theo địa bàn: tab đối tượng mời (Rule Engine tính) + nút gửi ngay,
 * tab hồ sơ chưa có tài khoản cần gọi điện. Hệ thống cũng tự mời khi đợt sắp diễn ra.
 */
export function MoiTiemPanel({ dot, soChoLienHe }: Props) {
  const { data, isFetching } = useXemTruocMoiTiem(dot.maDot)
  const { gui } = useMoiTiemMutations()
  const seGui = (data?.soTaiKhoanSeMoi ?? 0) + (data?.soHoSoSeLienHe ?? 0)
  const phamVi = data?.phamVi.length ? data.phamVi.map((p) => p.tenPhuongXa).join(', ') : 'Toàn thành phố'

  return (
    <Tabs
      items={[
        {
          key: 'doi-tuong',
          label: 'Đối tượng mời',
          children: (
            <>
              <Flex justify="space-between" align="flex-start" gap={12} wrap style={{ marginBottom: 12 }}>
                <div style={{ flex: 1, minWidth: 260 }}>
                  <Typography.Text>
                    Phạm vi địa bàn: <strong>{phamVi}</strong>
                  </Typography.Text>
                  <div>
                    <Typography.Text type="secondary">
                      Hồ sơ thuộc địa bàn, trong độ tuổi, có mũi TCMR đến hạn/quá hạn với vắc xin của đợt. Hệ thống tự
                      gửi lời mời khi đợt sắp diễn ra; mỗi hồ sơ chỉ được mời một lần.
                    </Typography.Text>
                  </div>
                </div>
                <Button
                  type="primary"
                  icon={<SendOutlined />}
                  disabled={!seGui}
                  loading={gui.isPending}
                  onClick={() => gui.mutate(dot.maDot)}
                >
                  Gửi lời mời ngay ({data?.soTaiKhoanSeMoi ?? 0} tài khoản, {data?.soHoSoSeLienHe ?? 0} cần liên hệ)
                </Button>
              </Flex>
              {!!data?.soHoSoChuaKhaiPhuongXa && (
                <Alert
                  type="warning"
                  showIcon
                  style={{ marginBottom: 12 }}
                  title={`${data.soHoSoChuaKhaiPhuongXa} hồ sơ trong độ tuổi chưa khai phường/xã thường trú nên chưa được xét mời.`}
                  description="Người dân bổ sung trong mục Hồ sơ; lễ tân bổ sung khi người dân đến quầy."
                />
              )}
              <Table
                rowKey="maHoSo"
                columns={columns}
                dataSource={data?.danhSach}
                loading={isFetching}
                size="middle"
                scroll={{ x: 'max-content' }}
                pagination={{ pageSize: 10, showTotal: (t) => `${t} hồ sơ` }}
              />
            </>
          ),
        },
        {
          key: 'lien-he',
          label: (
            <Badge count={soChoLienHe} size="small" offset={[8, -2]}>
              Cần liên hệ
            </Badge>
          ),
          children: <CanLienHeTable dot={dot} />,
        },
      ]}
    />
  )
}
