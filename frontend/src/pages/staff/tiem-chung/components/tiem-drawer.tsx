import { Alert, Descriptions, Drawer, Flex, Spin, Typography } from 'antd'
import { StatusTag } from '@/components/commons/status-tag'
import { PhieuThongTin } from '@/components/tai-co-so/phieu-thong-tin'
import { KET_LUAN_KHAM } from '@/constants/status'
import { MuiTiemCard } from '@/pages/staff/tiem-chung/components/mui-tiem-card'
import { usePhieuTiem } from '@/pages/staff/tiem-chung/hooks/use-tiem-chung'
import { formatNgayGio } from '@/utils/format'

interface Props {
  maPhieu: string | null
  onClose: () => void
}

export function TiemDrawer({ maPhieu, onClose }: Props) {
  const { data, isLoading } = usePhieuTiem(maPhieu)
  const loTheoMui = Object.fromEntries((data?.lo ?? []).map((l) => [l.maChiTiet, l.loKhaDung]))

  return (
    <Drawer open={!!maPhieu} onClose={onClose} size={820} title="Thực hiện tiêm" destroyOnHidden>
      <Spin spinning={isLoading}>
        {data && (
          <Flex vertical gap={12}>
            <PhieuThongTin phieu={data.phieu} />
            {!data.duocTiem && <Alert type="error" showIcon title="Phiếu dịch vụ chưa thanh toán – chưa được tiêm." />}
            {data.tienSuBenh && <Alert type="warning" showIcon title="Tiền sử bệnh" description={data.tienSuBenh} />}
            {data.diUng && <Alert type="error" showIcon title="Dị ứng" description={data.diUng} />}
            {data.kham && (
              <Descriptions
                size="small"
                bordered
                title="Kết quả khám sàng lọc"
                column={{ xs: 1, md: 2 }}
                items={[
                  { label: 'Bác sĩ', children: `${data.kham.tenBacSi} · ${formatNgayGio(data.kham.thoiGianKham)}` },
                  { label: 'Kết luận', children: <StatusTag map={KET_LUAN_KHAM} value={data.kham.ketLuan} /> },
                  {
                    label: 'Sinh hiệu',
                    children: [
                      `${data.kham.nhietDo} °C`,
                      data.kham.canNang && `${data.kham.canNang} kg`,
                      data.kham.huyetAp && `HA ${data.kham.huyetAp}`,
                      data.kham.nhipTim && `${data.kham.nhipTim} lần/phút`,
                    ]
                      .filter(Boolean)
                      .join(' · '),
                  },
                  { label: 'Ghi chú', children: data.kham.ketQuaKham || '—' },
                ]}
              />
            )}
            <Typography.Title level={5} style={{ margin: 0 }}>
              Các mũi tiêm
            </Typography.Title>
            {data.phieu.chiTiet.map((c) => (
              <MuiTiemCard
                key={`${c.maChiTiet}-${c.trangThai}`}
                chiTiet={c}
                loKhaDung={loTheoMui[c.maChiTiet] ?? []}
                duocTiem={data.duocTiem}
              />
            ))}
            <Typography.Text type="secondary">
              Sau khi tiêm, người được tiêm chuyển sang mục “Đang theo dõi” và phải ở lại cơ sở ít nhất 30 phút.
            </Typography.Text>
          </Flex>
        )}
      </Spin>
    </Drawer>
  )
}
