import { useQuery } from '@tanstack/react-query'
import {
  Alert,
  Button,
  Descriptions,
  Drawer,
  Flex,
  Form,
  Input,
  Modal,
  Spin,
  Table,
  Typography,
  type TableColumnsType,
} from 'antd'
import { useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { ChiTietPhieuTable } from '@/features/tai-co-so/components/chi-tiet-phieu-table'
import {
  PHUONG_THUC_THANH_TOAN,
  TRANG_THAI_PHIEU,
  TRANG_THAI_THANH_TOAN,
  TRANG_THAI_THANH_TOAN_PHIEU,
} from '@/constants/status'
import { LOAI_PHIEU } from '@/features/tai-co-so/constants'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { QUAN_LY_PHIEU_KEYS } from '@/features/dat-lich/pages/quan-tri-phieu/keys'
import quanLyPhieuService from '@/features/dat-lich/api/quan-ly-phieu-service'
import type { ThanhToanPhieu } from '@/features/dat-lich/types/phieu-cua-toi'
import { formatGio, formatNgay, formatNgayGio, formatTien } from '@/utils/format'

const PHIEU_DA_KET_THUC = ['HOAN_THANH', 'DA_HUY', 'QUA_HAN']

const thanhToanColumns: TableColumnsType<ThanhToanPhieu> = [
  { title: 'Thời gian', dataIndex: 'ngayThanhToan', render: formatNgayGio },
  {
    title: 'Phương thức',
    dataIndex: 'phuongThuc',
    render: (v: string) => <StatusTag map={PHUONG_THUC_THANH_TOAN} value={v} />,
  },
  { title: 'Số tiền', dataIndex: 'soTien', align: 'right', render: formatTien },
  { title: 'Hoàn', dataIndex: 'soTienHoan', align: 'right', render: (v: number | null) => (v ? formatTien(v) : '—') },
  {
    title: 'Trạng thái',
    dataIndex: 'trangThai',
    render: (v: string) => <StatusTag map={TRANG_THAI_THANH_TOAN} value={v} />,
  },
]

/** Chi tiết một phiếu cho quản trị viên: thông tin, các mũi, toàn bộ giao dịch; cho phép hủy phiếu chưa kết thúc. */
export function PhieuDrawer({ maPhieu, onClose }: { maPhieu: string | null; onClose: () => void }) {
  const [form] = Form.useForm<{ lyDo: string }>()
  const [moHuy, setMoHuy] = useState(false)
  const { data, isLoading } = useQuery({
    queryKey: QUAN_LY_PHIEU_KEYS.detail(maPhieu ?? ''),
    queryFn: async () => (await quanLyPhieuService.getById(maPhieu!)).data,
    enabled: !!maPhieu,
  })
  const huy = useBaseMutation({
    mutationFn: (lyDo: string) => quanLyPhieuService.huy(maPhieu!, lyDo),
    invalidateQueries: [QUAN_LY_PHIEU_KEYS.all],
    onSuccess: () => setMoHuy(false),
  })

  const p = data?.phieu
  return (
    <Drawer
      open={!!maPhieu}
      onClose={onClose}
      size="large"
      title={p ? `Phiếu ${p.soDon}` : 'Chi tiết phiếu'}
      extra={
        p &&
        !PHIEU_DA_KET_THUC.includes(p.trangThai) && (
          <Button danger onClick={() => setMoHuy(true)}>
            Hủy phiếu
          </Button>
        )
      }
    >
      <Spin spinning={isLoading}>
        {p && data && (
          <Flex vertical gap={16}>
            <Flex gap={8} wrap>
              <StatusTag map={LOAI_PHIEU} value={p.loaiPhieu} />
              <StatusTag map={TRANG_THAI_PHIEU} value={p.trangThai} />
              <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={p.trangThaiThanhToan} />
            </Flex>
            {p.lyDo && <Alert type="warning" showIcon title={`Lý do: ${p.lyDo}`} />}
            <Descriptions
              column={1}
              size="small"
              bordered
              items={[
                { label: 'Người tiêm', children: `${p.hoTen} (sinh ${formatNgay(p.ngaySinh)})` },
                { label: 'Người đặt', children: `${p.tenNguoiDat} · ${p.sdtNguoiDat}` },
                { label: 'Cơ sở', children: data.tenCoSo },
                {
                  label: 'Lịch hẹn',
                  children: `${formatGio(p.gioBatDau)}–${formatGio(p.gioKetThuc)} ${formatNgay(p.ngayHen)}${p.tenDot ? ` · ${p.tenDot}` : ''}`,
                },
                { label: 'Tổng tiền', children: formatTien(p.tongTien) },
              ]}
            />
            <div>
              <Typography.Title level={5}>Các mũi tiêm</Typography.Title>
              <ChiTietPhieuTable data={p.chiTiet} />
            </div>
            <div>
              <Typography.Title level={5}>Thanh toán & hoàn tiền</Typography.Title>
              <Table
                rowKey="maThanhToan"
                size="small"
                columns={thanhToanColumns}
                dataSource={data.dsThanhToan}
                pagination={false}
                locale={{ emptyText: 'Chưa có giao dịch' }}
              />
            </div>
          </Flex>
        )}
      </Spin>
      <Modal
        open={moHuy}
        title="Hủy phiếu đăng ký"
        okText="Hủy phiếu"
        okButtonProps={{ danger: true }}
        confirmLoading={huy.isPending}
        onOk={() => form.submit()}
        onCancel={() => setMoHuy(false)}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" onFinish={(v) => huy.mutate(v.lyDo)}>
          <Form.Item
            name="lyDo"
            label="Lý do hủy"
            extra="Người dân nhận thông báo kèm lý do. Khoản đã thu cho mũi chưa tiêm được ghi nhận hoàn tiền."
            rules={[{ required: true, whitespace: true, message: 'Nhập lý do hủy' }]}
          >
            <Input.TextArea rows={3} maxLength={500} showCount />
          </Form.Item>
        </Form>
      </Modal>
    </Drawer>
  )
}
