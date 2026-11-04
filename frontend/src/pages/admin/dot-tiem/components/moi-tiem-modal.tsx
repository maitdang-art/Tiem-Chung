import { SendOutlined } from '@ant-design/icons'
import { Alert, Button, Flex, Modal, Table, Tag, type TableColumnsType } from 'antd'
import { StatusTag } from '@/components/commons/status-tag'
import { TRANG_THAI_MUI_DE_XUAT } from '@/constants/status'
import { useDotTiemMutations, useXemTruocMoiTiem } from '@/pages/admin/dot-tiem/hooks/use-dot-tiem-admin'
import type { DotTiem, UngVienMoiTiem } from '@/types/tcmr'
import { formatTuoi } from '@/utils/format'

const columns: TableColumnsType<UngVienMoiTiem> = [
  {
    title: 'Người tiêm',
    dataIndex: 'hoTen',
    render: (ten: string, r) => (
      <>
        <div>{ten}</div>
        <small style={{ color: '#8c8c8c' }}>{formatTuoi(r.tuoiThang)} (tại ngày tiêm)</small>
      </>
    ),
  },
  {
    title: 'Chủ tài khoản',
    dataIndex: 'chuTaiKhoan',
    responsive: ['md'],
    render: (ten: string, r) => (
      <>
        <div>{ten}</div>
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
    width: 130,
    render: (_, r) =>
      r.daDangKy ? <Tag color="green">Đã đăng ký</Tag> : r.daMoi ? <Tag color="blue">Đã mời</Tag> : <Tag color="gold">Sẽ mời</Tag>,
  },
]

/** Xem trước danh sách mời tiêm (Rule Engine) rồi gửi thông báo cho chủ tài khoản. */
export function MoiTiemModal({ dot, onClose }: { dot: DotTiem | null; onClose: () => void }) {
  const { data, isFetching } = useXemTruocMoiTiem(dot?.maDot ?? null)
  const { guiMoiTiem } = useDotTiemMutations()

  return (
    <Modal
      open={!!dot}
      title={dot ? `Mời tiêm: ${dot.tenDot}` : ''}
      width={960}
      onCancel={onClose}
      destroyOnHidden
      footer={
        <Button
          type="primary"
          icon={<SendOutlined />}
          disabled={!data?.soTaiKhoanSeMoi}
          loading={guiMoiTiem.isPending}
          onClick={() => dot && guiMoiTiem.mutate(dot.maDot, { onSuccess: onClose })}
        >
          Gửi lời mời ({data?.soTaiKhoanSeMoi ?? 0} tài khoản)
        </Button>
      }
    >
      <Alert
        type="info"
        showIcon
        style={{ marginBottom: 16 }}
        title="Danh sách do Rule Engine tính: hồ sơ trong độ tuổi của đợt có mũi TCMR đến hạn hoặc quá hạn với vắc xin của đợt."
        description="Mỗi tài khoản nhận 1 thông báo cho đợt này; tài khoản đã được mời và hồ sơ đã đăng ký sẽ không được mời lại."
      />
      <Table
        rowKey="maHoSo"
        columns={columns}
        dataSource={data?.danhSach}
        loading={isFetching}
        size="middle"
        pagination={{ pageSize: 10, showTotal: (t) => `${t} hồ sơ` }}
      />
    </Modal>
  )
}
