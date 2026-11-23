import { PrinterOutlined } from '@ant-design/icons'
import { Button, Empty, Flex, Form, InputNumber, Modal, Spin } from 'antd'
import { useRef, useState } from 'react'
import { PHUONG_THUC_THANH_TOAN } from '@/constants/status'
import { THUE_SUAT_MAC_DINH } from '@/features/tai-co-so/constants'
import { useHoaDon, useTiepNhanMutations } from '@/features/tai-co-so/pages/tiep-nhan/hooks/use-tiep-nhan'
import type { HoaDon, PhieuTaiCoSo } from '@/features/tai-co-so/types/tai-co-so'
import { formatNgayGio, formatTien } from '@/utils/format'
import { inNoiDung } from '@/utils/print'

function HoaDonIn({ hoaDon }: { hoaDon: HoaDon }) {
  const tien = (v: number) => `${v.toLocaleString('vi-VN')} đ`
  return (
    <div>
      <h2>HÓA ĐƠN DỊCH VỤ TIÊM CHỦNG</h2>
      <div className="giua">
        <div>
          <strong>{hoaDon.tenCoSo}</strong>
        </div>
        <div>
          {hoaDon.diaChiCoSo}
          {hoaDon.sdtCoSo ? ` · ĐT: ${hoaDon.sdtCoSo}` : ''}
        </div>
        <div>
          Số: <strong>{hoaDon.soHoaDon}</strong> · Ngày lập: {formatNgayGio(hoaDon.ngayLap)}
        </div>
      </div>
      <p>
        Khách hàng: {hoaDon.tenKhachHang} · SĐT: {hoaDon.sdtKhachHang}
        <br />
        Người được tiêm: {hoaDon.tenNguoiTiem} · Phiếu: {hoaDon.soDon}
      </p>
      <table>
        <thead>
          <tr>
            <th>STT</th>
            <th>Vaccine</th>
            <th>Mũi</th>
            <th className="so">Thành tiền (gồm thuế)</th>
          </tr>
        </thead>
        <tbody>
          {hoaDon.chiTiet.map((c, i) => (
            <tr key={c.maChiTiet}>
              <td className="giua">{i + 1}</td>
              <td>{c.tenVaccine}</td>
              <td className="giua">{c.muiThu}</td>
              <td className="so">{tien(c.donGia)}</td>
            </tr>
          ))}
          <tr>
            <td colSpan={3}>Tiền trước thuế</td>
            <td className="so">{tien(hoaDon.tongTienTruocThue)}</td>
          </tr>
          <tr>
            <td colSpan={3}>Thuế GTGT ({hoaDon.thueSuat}%)</td>
            <td className="so">{tien(hoaDon.tienThue)}</td>
          </tr>
          <tr>
            <td colSpan={3}>
              <strong>Tổng thanh toán</strong>
            </td>
            <td className="so">
              <strong>{tien(hoaDon.tongThanhToan)}</strong>
            </td>
          </tr>
        </tbody>
      </table>
      <p>
        Hình thức thanh toán:{' '}
        {hoaDon.phuongThucThanhToan
          ? (PHUONG_THUC_THANH_TOAN[hoaDon.phuongThucThanhToan]?.label ?? hoaDon.phuongThucThanhToan)
          : '—'}
      </p>
      <div className="ky">
        <div>
          Khách hàng
          <br />
          <em>(ký, ghi rõ họ tên)</em>
        </div>
        <div>
          Người lập hóa đơn
          <br />
          <strong>{hoaDon.tenNguoiLap}</strong>
        </div>
      </div>
    </div>
  )
}

interface Props {
  phieu: PhieuTaiCoSo | null
  onClose: () => void
}

/** Lập hóa đơn (nếu chưa có) và xem/in hóa đơn của phiếu dịch vụ đã hoàn thành. */
export function HoaDonModal({ phieu, onClose }: Props) {
  const noiDungRef = useRef<HTMLDivElement>(null)
  const [vuaLap, setVuaLap] = useState<HoaDon | null>(null)
  const daCo = useHoaDon(phieu?.coHoaDon ? phieu.maPhieu : null)
  const { lapHoaDon } = useTiepNhanMutations()
  const hoaDon = vuaLap ?? daCo.data

  const dong = () => {
    setVuaLap(null)
    onClose()
  }

  const lap = ({ thueSuat }: { thueSuat: number }) =>
    lapHoaDon.mutate({ id: phieu!.maPhieu, thueSuat }, { onSuccess: (res) => setVuaLap(res.data) })

  return (
    <Modal
      open={!!phieu}
      title={`Hóa đơn phiếu ${phieu?.soDon ?? ''}`}
      width={760}
      onCancel={dong}
      destroyOnHidden
      footer={
        hoaDon ? (
          <Button
            type="primary"
            icon={<PrinterOutlined />}
            onClick={() => inNoiDung(noiDungRef.current, `Hóa đơn ${hoaDon.soHoaDon}`)}
          >
            In hóa đơn
          </Button>
        ) : null
      }
    >
      <Spin spinning={daCo.isLoading}>
        {hoaDon ? (
          <div ref={noiDungRef}>
            <HoaDonIn hoaDon={hoaDon} />
          </div>
        ) : phieu?.coHoaDon ? (
          <Empty description="Không tải được hóa đơn" />
        ) : (
          <Form layout="inline" onFinish={lap} initialValues={{ thueSuat: THUE_SUAT_MAC_DINH }}>
            <Flex gap={8} align="center" wrap>
              <span>Tổng tiền các mũi đã tiêm: {formatTien(phieu?.soTienPhaiTra)} (đã gồm thuế).</span>
              <Form.Item
                name="thueSuat"
                label="Thuế suất GTGT (%)"
                rules={[{ required: true, message: 'Nhập thuế suất' }]}
              >
                <InputNumber min={0} max={99} />
              </Form.Item>
              <Button type="primary" htmlType="submit" loading={lapHoaDon.isPending}>
                Lập hóa đơn
              </Button>
            </Flex>
          </Form>
        )}
      </Spin>
    </Modal>
  )
}
