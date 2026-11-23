import { Alert, Drawer, Flex, Spin, Tabs } from 'antd'
import { SoTiemTable } from '@/features/ho-so/components/so-tiem-table'
import { PhieuThongTin } from '@/features/tai-co-so/components/phieu-thong-tin'
import { KhamForm } from './kham-form'
import { usePhieuKham } from '@/features/tai-co-so/pages/kham-sang-loc/hooks/use-kham-sang-loc'

interface Props {
  maPhieu: string | null
  onClose: () => void
}

export function KhamDrawer({ maPhieu, onClose }: Props) {
  const { data, isLoading } = usePhieuKham(maPhieu)

  return (
    <Drawer open={!!maPhieu} onClose={onClose} size={900} title="Khám sàng lọc trước tiêm" destroyOnHidden>
      <Spin spinning={isLoading}>
        {data && (
          <Flex vertical gap={12}>
            <PhieuThongTin phieu={data.phieu} />
            {data.hoSo.tienSuBenh && (
              <Alert type="warning" showIcon title="Tiền sử bệnh" description={data.hoSo.tienSuBenh} />
            )}
            {data.hoSo.diUng && <Alert type="error" showIcon title="Dị ứng" description={data.hoSo.diUng} />}
            <Tabs
              items={[
                {
                  key: 'kham',
                  label: 'Khám & chỉ định',
                  children: <KhamForm key={data.phieu.maPhieu} data={data} onDone={onClose} />,
                },
                {
                  key: 'so-tiem',
                  label: `Sổ tiêm (${data.soTiem.length})`,
                  children: <SoTiemTable data={data.soTiem} />,
                },
              ]}
            />
          </Flex>
        )}
      </Spin>
    </Drawer>
  )
}
