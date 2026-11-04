import { Descriptions } from 'antd'
import { StatusTag } from '@/components/commons/status-tag'
import { formatLichHen } from '@/components/tai-co-so/lich-hen'
import { GIOI_TINH, TRANG_THAI_PHIEU, TRANG_THAI_THANH_TOAN_PHIEU } from '@/constants/status'
import { LOAI_PHIEU } from '@/constants/tai-co-so'
import type { PhieuTaiCoSo } from '@/types/tai-co-so'
import { formatTien, formatTuoi } from '@/utils/format'

/** Thông tin chung của một phiếu (người tiêm, người đặt, lịch hẹn, thanh toán). */
export function PhieuThongTin({ phieu }: { phieu: PhieuTaiCoSo }) {
  return (
    <Descriptions
      size="small"
      column={{ xs: 1, md: 2 }}
      items={[
        { label: 'Số đơn', children: phieu.soDon },
        { label: 'Trạng thái', children: <StatusTag map={TRANG_THAI_PHIEU} value={phieu.trangThai} /> },
        {
          label: 'Người tiêm',
          children: (
            <>
              {phieu.hoTen} · {formatTuoi(phieu.tuoiThang)} <StatusTag map={GIOI_TINH} value={phieu.gioiTinh} />
            </>
          ),
        },
        { label: 'Người đặt', children: `${phieu.tenNguoiDat} · ${phieu.sdtNguoiDat}` },
        {
          label: 'Lịch hẹn',
          children: (
            <>
              <StatusTag map={LOAI_PHIEU} value={phieu.loaiPhieu} />
              {phieu.tenDot ? `${phieu.tenDot} · ` : ''}
              {formatLichHen(phieu)}
            </>
          ),
        },
        {
          label: 'Thanh toán',
          children: (
            <>
              <StatusTag map={TRANG_THAI_THANH_TOAN_PHIEU} value={phieu.trangThaiThanhToan} />
              {phieu.loaiPhieu === 'DICH_VU' && formatTien(phieu.soTienPhaiTra)}
            </>
          ),
        },
      ]}
    />
  )
}
