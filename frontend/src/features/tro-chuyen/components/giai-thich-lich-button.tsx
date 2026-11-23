import { RobotOutlined } from '@ant-design/icons'
import { useQuery } from '@tanstack/react-query'
import {
  Alert,
  Button,
  Card,
  Collapse,
  Drawer,
  Empty,
  Flex,
  Spin,
  Table,
  Tag,
  Typography,
  type TableColumnsType,
} from 'antd'
import { useState } from 'react'
import { NoiDungTinNhan } from './noi-dung-tin-nhan'
import { StatusTag } from '@/components/ui/status-tag'
import { LOI_NHAC_THAM_KHAO } from '@/features/tro-chuyen/constants'
import { TRANG_THAI_MUI_DE_XUAT } from '@/constants/status'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import giaiThichLichService from '@/features/tro-chuyen/api/giai-thich-lich-service'
import type { GiaiThichLich, MuiGoiY } from '@/features/tro-chuyen/types/chat-ai'
import { formatNgay, formatNgayGio } from '@/utils/format'

const GIAI_THICH_LICH_KEYS = { lichSu: (maHoSo: string) => ['giai-thich-lich', maHoSo] as const }

const columns: TableColumnsType<MuiGoiY> = [
  {
    title: 'Vaccine',
    dataIndex: 'tenVaccine',
    render: (ten: string, r) => (
      <>
        {ten} {r.thuocTcmr ? <Tag color="green">TCMR</Tag> : <Tag color="blue">Dịch vụ</Tag>}
      </>
    ),
  },
  { title: 'Mũi', dataIndex: 'muiThu', width: 60, align: 'center' },
  { title: 'Tiêm từ ngày', dataIndex: 'ngayGoiY', width: 120, render: formatNgay },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    width: 130,
    render: (v: string | null) => (v ? <StatusTag map={TRANG_THAI_MUI_DE_XUAT} value={v} /> : '—'),
  },
]

function KetQua({ kq }: { kq: GiaiThichLich }) {
  return (
    <Flex vertical gap={12}>
      <Card size="small" title="Giải thích của trợ lý AI" styles={{ body: { background: '#faf5ff' } }}>
        <NoiDungTinNhan text={kq.giaiThich} />
      </Card>
      <Table
        rowKey={(r) => `${r.maVaccine}-${r.muiThu}`}
        columns={columns}
        dataSource={kq.danhSach}
        pagination={false}
        size="small"
        locale={{ emptyText: 'Không còn mũi nào cần tiêm trong lịch hiện có' }}
        title={() => <Typography.Text strong>Các mũi gợi ý (ngày do Rule Engine tính)</Typography.Text>}
      />
    </Flex>
  )
}

/**
 * Nút "AI giải thích lịch tiêm" trên trang chi tiết hồ sơ: Rule Engine tính lịch, AI diễn giải dễ hiểu;
 * kết quả được lưu lại và xem lại được ở mục lịch sử.
 */
export function GiaiThichLichButton({ maHoSo }: { maHoSo: string }) {
  const [mo, setMo] = useState(false)
  const [moiNhat, setMoiNhat] = useState<GiaiThichLich | null>(null)

  const lichSu = useQuery({
    queryKey: GIAI_THICH_LICH_KEYS.lichSu(maHoSo),
    queryFn: async () => (await giaiThichLichService.lichSu(maHoSo)).data,
    enabled: mo,
  })
  const tao = useBaseMutation({
    mutationFn: () => giaiThichLichService.tao(maHoSo),
    invalidateQueries: [GIAI_THICH_LICH_KEYS.lichSu(maHoSo)],
    successMessage: false,
    onSuccess: setMoiNhat,
  })

  // Lần mới nhất hiển thị ở trên (lịch sử sắp mới nhất trước), các lần trước nằm trong mục bên dưới
  const hienThi = moiNhat ?? lichSu.data?.[0] ?? null
  const cacLanTruoc = (lichSu.data ?? []).slice(1)

  return (
    <>
      <Button icon={<RobotOutlined />} onClick={() => setMo(true)}>
        AI giải thích lịch tiêm
      </Button>
      <Drawer
        open={mo}
        onClose={() => setMo(false)}
        title="AI tra cứu & giải thích lịch tiêm"
        size="large"
        destroyOnHidden
        extra={
          <Button type="primary" icon={<RobotOutlined />} loading={tao.isPending} onClick={() => tao.mutate()}>
            {hienThi ? 'Giải thích lại' : 'Giải thích ngay'}
          </Button>
        }
      >
        <Flex vertical gap={16}>
          <Alert
            type="info"
            showIcon
            title={LOI_NHAC_THAM_KHAO}
            description="Lịch tiêm do Rule Engine của hệ thống tính từ ngày sinh và sổ tiêm; AI chỉ giải thích, bác sĩ khám sàng lọc sẽ quyết định."
          />
          <Spin spinning={tao.isPending || lichSu.isLoading} tip="Trợ lý đang phân tích lịch tiêm…">
            {hienThi ? (
              <>
                <Typography.Text type="secondary">Lúc {formatNgayGio(hienThi.ngayTao)}</Typography.Text>
                <KetQua kq={hienThi} />
              </>
            ) : (
              <Empty description='Bấm "Giải thích ngay" để AI diễn giải lịch tiêm của hồ sơ này.' />
            )}
          </Spin>
          {cacLanTruoc.length > 0 && (
            <>
              <Typography.Title level={5} style={{ margin: 0 }}>
                Các lần trước
              </Typography.Title>
              <Collapse
                items={cacLanTruoc.map((l) => ({
                  key: l.ngayTao,
                  label: `${formatNgayGio(l.ngayTao)} · ${l.danhSach.length} mũi gợi ý`,
                  children: <KetQua kq={l} />,
                }))}
              />
            </>
          )}
        </Flex>
      </Drawer>
    </>
  )
}
