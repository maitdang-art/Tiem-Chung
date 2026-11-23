import { Card, Descriptions, Flex, Spin, Tabs } from 'antd'
import { StatusTag } from '@/components/commons/status-tag'
import { GiayXacNhanButton } from '@/components/ho-so/giay-xac-nhan-button'
import { LichDeXuatTable } from '@/components/ho-so/lich-de-xuat-table'
import { SoTiemTable } from '@/components/ho-so/so-tiem-table'
import { GIOI_TINH, QUAN_HE } from '@/constants/status'
import { useHoSo, useLichDeXuat, useSoTiem } from '@/hooks/use-ho-so'
import { usePhuongXa } from '@/hooks/use-phuong-xa'
import { formatNgay, formatTuoi } from '@/utils/format'

/** Hồ sơ + sổ tiêm + lịch đề xuất của một người (dùng lại API /api/ho-so/{id}). */
export function HoSoChiTiet({ maHoSo }: { maHoSo: string }) {
  const hoSo = useHoSo(maHoSo)
  const { diaChiDayDu } = usePhuongXa()
  const soTiem = useSoTiem(maHoSo)
  const lich = useLichDeXuat(maHoSo)
  const h = hoSo.data

  return (
    <Spin spinning={hoSo.isLoading}>
      {h && (
        <Flex vertical gap={16}>
          <Card
            title={`${h.hoTen} · ${formatTuoi(h.tuoiThang)}`}
            extra={<GiayXacNhanButton hoSo={h} soTiem={soTiem.data} />}
          >
            <Descriptions
              column={{ xs: 1, md: 2, xl: 3 }}
              items={[
                { label: 'Ngày sinh', children: formatNgay(h.ngaySinh) },
                { label: 'Giới tính', children: <StatusTag map={GIOI_TINH} value={h.gioiTinh} /> },
                { label: 'Quan hệ', children: <StatusTag map={QUAN_HE} value={h.quanHe} /> },
                { label: 'Số định danh', children: h.soDinhDanh ?? '—' },
                ...(h.hoTenNguoiLienHe
                  ? [
                      {
                        label: 'Người liên hệ',
                        children: `${h.hoTenNguoiLienHe}${h.sdtNguoiLienHe ? ` · ${h.sdtNguoiLienHe}` : ''}`,
                      },
                    ]
                  : []),
                { label: 'Địa chỉ', children: diaChiDayDu(h) || '—' },
                { label: 'Tiền sử bệnh', children: h.tienSuBenh || '—' },
                { label: 'Dị ứng', children: h.diUng || '—' },
              ]}
            />
          </Card>
          <Card>
            <Tabs
              items={[
                {
                  key: 'so-tiem',
                  label: 'Sổ tiêm chủng',
                  children: <SoTiemTable data={soTiem.data} loading={soTiem.isLoading} />,
                },
                {
                  key: 'lich',
                  label: 'Lịch tiêm đề xuất',
                  children: <LichDeXuatTable data={lich.data} loading={lich.isLoading} />,
                },
              ]}
            />
          </Card>
        </Flex>
      )}
    </Spin>
  )
}
