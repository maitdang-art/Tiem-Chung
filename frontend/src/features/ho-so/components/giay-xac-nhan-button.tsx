import { PrinterOutlined } from '@ant-design/icons'
import { Button } from 'antd'
import dayjs from 'dayjs'
import { useRef } from 'react'
import { GIOI_TINH, VI_TRI_TIEM } from '@/constants/status'
import { usePhuongXa } from '@/features/danh-muc/hooks/use-phuong-xa'
import type { HoSo, MuiDaTiem } from '@/features/ho-so/types/ho-so'
import { formatNgay, formatNgayGio } from '@/utils/format'
import { inNoiDung } from '@/utils/print'

interface Props {
  hoSo: HoSo
  soTiem: MuiDaTiem[] | undefined
}

/** In giấy xác nhận tiêm chủng (chứng nhận các mũi đã tiêm) từ sổ tiêm chủng điện tử. */
export function GiayXacNhanButton({ hoSo, soTiem }: Props) {
  const noiDungRef = useRef<HTMLDivElement>(null)
  const { diaChiDayDu } = usePhuongXa()
  const dsMui = [...(soTiem ?? [])].sort((a, b) => a.ngayTiem.localeCompare(b.ngayTiem))

  return (
    <>
      <Button
        icon={<PrinterOutlined />}
        disabled={dsMui.length === 0}
        onClick={() => inNoiDung(noiDungRef.current, `Giấy xác nhận tiêm chủng – ${hoSo.hoTen}`)}
      >
        In giấy xác nhận tiêm chủng
      </Button>
      <div ref={noiDungRef} style={{ display: 'none' }}>
        <div className="giua">CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM</div>
        <div className="giua">Độc lập – Tự do – Hạnh phúc</div>
        <br />
        <h2>GIẤY XÁC NHẬN TIÊM CHỦNG</h2>
        <p className="giua">Hệ thống tiêm chủng thành phố Đà Nẵng</p>
        <p>
          Họ và tên người được tiêm: <strong>{hoSo.hoTen}</strong>
          <br />
          Ngày sinh: {formatNgay(hoSo.ngaySinh)} &nbsp;·&nbsp; Giới tính:{' '}
          {GIOI_TINH[hoSo.gioiTinh]?.label ?? hoSo.gioiTinh}
          {hoSo.soDinhDanh && (
            <>
              <br />
              Số định danh cá nhân: {hoSo.soDinhDanh}
            </>
          )}
          {diaChiDayDu(hoSo) && (
            <>
              <br />
              Địa chỉ: {diaChiDayDu(hoSo)}
            </>
          )}
        </p>
        <p>Đã được tiêm các mũi vắc xin sau:</p>
        <table>
          <thead>
            <tr>
              <th>STT</th>
              <th>Ngày tiêm</th>
              <th>Vắc xin</th>
              <th>Mũi</th>
              <th>Số lô</th>
              <th>Vị trí</th>
              <th>Cơ sở tiêm</th>
            </tr>
          </thead>
          <tbody>
            {dsMui.map((m, i) => (
              <tr key={m.maLichSu}>
                <td className="giua">{i + 1}</td>
                <td>{formatNgayGio(m.ngayTiem)}</td>
                <td>{m.tenVaccine}</td>
                <td className="giua">{m.muiThu}</td>
                <td>{m.soLo ?? ''}</td>
                <td>{m.viTriTiem ? (VI_TRI_TIEM[m.viTriTiem]?.label ?? m.viTriTiem) : ''}</td>
                <td>{m.tenCoSo ?? ''}</td>
              </tr>
            ))}
          </tbody>
        </table>
        <p>Giấy xác nhận được trích xuất từ sổ tiêm chủng điện tử ngày {dayjs().format('DD/MM/YYYY')}.</p>
        <div className="ky">
          <div />
          <div>
            <strong>Cơ sở tiêm chủng</strong>
            <br />
            (Ký, ghi rõ họ tên, đóng dấu)
          </div>
        </div>
      </div>
    </>
  )
}
