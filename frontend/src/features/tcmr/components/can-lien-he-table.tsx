import { CheckOutlined, CloseOutlined, PhoneOutlined, PrinterOutlined } from '@ant-design/icons'
import {
  Alert,
  Button,
  Flex,
  Form,
  Input,
  Modal,
  Space,
  Table,
  Tag,
  Tooltip,
  Typography,
  type TableColumnsType,
} from 'antd'
import { useRef, useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { GIOI_TINH, TRANG_THAI_LIEN_HE, TRANG_THAI_MUI_DE_XUAT } from '@/constants/status'
import { useCanLienHe, useMoiTiemMutations } from '@/features/tcmr/hooks/use-moi-tiem'
import type { LienHeMoiTiem, TrangThaiLienHe } from '@/features/tcmr/types/tcmr'
import { formatNgay, formatNgayGio, formatTuoi } from '@/utils/format'
import { inNoiDung } from '@/utils/print'

interface DotIn {
  maDot: string
  tenDot: string
  tenCoSo: string
  ngayBatDau: string
  ngayKetThuc: string
}

type GhiKetQua = { moi: LienHeMoiTiem; trangThai: TrangThaiLienHe } | null

const diaChi = (r: LienHeMoiTiem) => [r.diaChi, r.tenPhuongXa].filter(Boolean).join(', ')
const muiCanTiem = (r: LienHeMoiTiem) => r.mui.map((m) => `${m.tenVaccine} mũi ${m.muiThu}`).join('; ')

/**
 * Hồ sơ chưa có tài khoản (tạo tại quầy) thuộc đối tượng mời của đợt: cán bộ trạm gọi điện / in giấy mời
 * rồi ghi kết quả liên hệ. Dùng ở màn quản trị đợt và màn mời tiêm của lễ tân.
 */
export function CanLienHeTable({ dot }: { dot: DotIn }) {
  const { data, isFetching } = useCanLienHe(dot.maDot)
  const { capNhatLienHe } = useMoiTiemMutations()
  const [ghi, setGhi] = useState<GhiKetQua>(null)
  const [form] = Form.useForm<{ ghiChu?: string }>()
  const banInRef = useRef<HTMLDivElement>(null)

  const moGhi = (moi: LienHeMoiTiem, trangThai: TrangThaiLienHe) => {
    form.setFieldsValue({ ghiChu: moi.ghiChu ?? '' })
    setGhi({ moi, trangThai })
  }

  const luu = ({ ghiChu }: { ghiChu?: string }) =>
    ghi &&
    capNhatLienHe.mutate(
      { maMoiTiem: ghi.moi.maMoiTiem, data: { trangThai: ghi.trangThai, ghiChu } },
      { onSuccess: () => setGhi(null) },
    )

  const columns: TableColumnsType<LienHeMoiTiem> = [
    {
      title: 'Trẻ / người tiêm',
      dataIndex: 'hoTen',
      render: (ten: string, r) => (
        <>
          <div>
            {ten} <StatusTag map={GIOI_TINH} value={r.gioiTinh} />
          </div>
          <small style={{ color: '#8c8c8c' }}>
            {formatNgay(r.ngaySinh)} · {formatTuoi(r.tuoiThang)}
          </small>
        </>
      ),
    },
    {
      title: 'Người liên hệ',
      dataIndex: 'hoTenNguoiLienHe',
      render: (ten: string | null, r) => (
        <>
          <div>{ten ?? '—'}</div>
          {r.sdtNguoiLienHe && (
            <a href={`tel:${r.sdtNguoiLienHe}`}>
              <PhoneOutlined /> {r.sdtNguoiLienHe}
            </a>
          )}
          <div>
            <small style={{ color: '#8c8c8c' }}>{diaChi(r)}</small>
          </div>
        </>
      ),
    },
    {
      title: 'Mũi cần tiêm',
      dataIndex: 'mui',
      responsive: ['lg'],
      render: (mui: LienHeMoiTiem['mui']) =>
        mui.length === 0 ? (
          <Typography.Text type="secondary">Không còn mũi đến hạn</Typography.Text>
        ) : (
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
      title: 'Kết quả liên hệ',
      dataIndex: 'trangThai',
      width: 220,
      render: (tt: string, r) => (
        <>
          <Space size={4} wrap>
            <StatusTag map={TRANG_THAI_LIEN_HE} value={tt} />
            {r.daDangKy && <Tag color="green">Đã đăng ký</Tag>}
          </Space>
          {r.ghiChu && <div style={{ marginTop: 4 }}>{r.ghiChu}</div>}
          {r.nguoiCapNhat && (
            <small style={{ color: '#8c8c8c' }}>
              {r.nguoiCapNhat} · {formatNgayGio(r.thoiGian)}
            </small>
          )}
        </>
      ),
    },
    {
      title: '',
      width: 96,
      render: (_, r) => (
        <Space>
          <Tooltip title="Đã liên hệ được">
            <Button size="small" icon={<CheckOutlined />} onClick={() => moGhi(r, 'DA_LIEN_HE')} />
          </Tooltip>
          <Tooltip title="Không liên lạc được">
            <Button size="small" danger icon={<CloseOutlined />} onClick={() => moGhi(r, 'KHONG_LIEN_LAC_DUOC')} />
          </Tooltip>
        </Space>
      ),
    },
  ]

  const choLienHe = data?.filter((r) => r.trangThai === 'CHO_LIEN_HE').length ?? 0

  return (
    <>
      <Flex justify="space-between" align="center" gap={12} wrap style={{ marginBottom: 12 }}>
        <Alert
          type="info"
          showIcon
          style={{ flex: 1, minWidth: 260 }}
          title="Hồ sơ đăng ký tại quầy, chưa có tài khoản: không nhận được thông báo trên web."
          description={`Gọi điện hoặc gửi giấy mời cho người liên hệ, rồi ghi lại kết quả. Còn ${choLienHe} hồ sơ chờ liên hệ.`}
        />
        <Button
          icon={<PrinterOutlined />}
          disabled={!data?.length}
          onClick={() => inNoiDung(banInRef.current, `Danh sách mời tiêm – ${dot.tenDot}`)}
        >
          In danh sách
        </Button>
      </Flex>
      <Table
        rowKey="maMoiTiem"
        columns={columns}
        dataSource={data}
        loading={isFetching}
        size="middle"
        scroll={{ x: 'max-content' }}
        locale={{ emptyText: 'Chưa có hồ sơ nào cần liên hệ (gửi lời mời để hệ thống lập danh sách).' }}
        pagination={{ pageSize: 10, showTotal: (t) => `${t} hồ sơ` }}
      />

      <Modal
        open={!!ghi}
        title={ghi ? `${TRANG_THAI_LIEN_HE[ghi.trangThai].label} – ${ghi.moi.hoTen}` : ''}
        okText="Lưu"
        onOk={() => form.submit()}
        onCancel={() => setGhi(null)}
        confirmLoading={capNhatLienHe.isPending}
        destroyOnHidden
      >
        <Form form={form} layout="vertical" onFinish={luu}>
          <Form.Item name="ghiChu" label="Ghi chú" rules={[{ max: 255, message: 'Tối đa 255 ký tự' }]}>
            <Input.TextArea rows={3} placeholder="VD: Mẹ hẹn sáng thứ 7 đưa bé đến; sai số điện thoại…" />
          </Form.Item>
        </Form>
      </Modal>

      {/* Bản in: danh sách giấy mời kiểu văn bản hành chính */}
      <div ref={banInRef} style={{ display: 'none' }}>
        <p className="giua">
          <strong>{dot.tenCoSo.toUpperCase()}</strong>
        </p>
        <h2>DANH SÁCH MỜI TIÊM CHỦNG MỞ RỘNG</h2>
        <p className="giua">
          {dot.tenDot} – ngày {formatNgay(dot.ngayBatDau)}
          {dot.ngayKetThuc !== dot.ngayBatDau ? ` đến ${formatNgay(dot.ngayKetThuc)}` : ''}
        </p>
        <table>
          <thead>
            <tr>
              <th>STT</th>
              <th>Họ tên trẻ</th>
              <th>Ngày sinh</th>
              <th>Người liên hệ – SĐT</th>
              <th>Địa chỉ</th>
              <th>Mũi cần tiêm</th>
              <th>Kết quả</th>
            </tr>
          </thead>
          <tbody>
            {data?.map((r, i) => (
              <tr key={r.maMoiTiem}>
                <td className="giua">{i + 1}</td>
                <td>{r.hoTen}</td>
                <td>{formatNgay(r.ngaySinh)}</td>
                <td>
                  {r.hoTenNguoiLienHe} – {r.sdtNguoiLienHe}
                </td>
                <td>{diaChi(r)}</td>
                <td>{muiCanTiem(r)}</td>
                <td>{r.trangThai === 'CHO_LIEN_HE' ? '' : TRANG_THAI_LIEN_HE[r.trangThai].label}</td>
              </tr>
            ))}
          </tbody>
        </table>
        <p>Đề nghị gia đình đưa trẻ đến tiêm đúng ngày, mang theo sổ tiêm chủng.</p>
        <div className="ky">
          <div>
            <strong>Người lập danh sách</strong>
            <br />
            <i>(Ký, ghi rõ họ tên)</i>
          </div>
          <div>
            <strong>Trưởng trạm</strong>
            <br />
            <i>(Ký, ghi rõ họ tên)</i>
          </div>
        </div>
      </div>
    </>
  )
}
