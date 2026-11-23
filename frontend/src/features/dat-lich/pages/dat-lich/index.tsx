import { useQueryClient } from '@tanstack/react-query'
import { Button, Card, Empty, Spin, Steps } from 'antd'
import dayjs from 'dayjs'
import { useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { useGioTiem } from '@/features/dat-lich/hooks/use-gio-tiem'
import { ChonLichStep } from '@/features/dat-lich/pages/dat-lich/components/chon-lich-step'
import { ChonVaccineStep } from '@/features/dat-lich/pages/dat-lich/components/chon-vaccine-step'
import { DatLichThanhCong } from '@/features/dat-lich/pages/dat-lich/components/dat-lich-thanh-cong'
import { XacNhanStep } from '@/features/dat-lich/pages/dat-lich/components/xac-nhan-step'
import {
  DAT_LICH_KEYS,
  useDatLichMutation,
  type LichDaChon,
} from '@/features/dat-lich/pages/dat-lich/hooks/use-dat-lich'
import { PATHS } from '@/app/routes/paths'
import type { DatLichResponse, GioTiemVaccine } from '@/features/dat-lich/types/dat-lich'
import { toDateOnly } from '@/utils/format'

/** Vaccine Rule Engine từ chối hẳn (không có ngày sớm nhất) thì không đặt được. */
const datDuoc = (v: GioTiemVaccine) => v.dieuKien.duocTiem || !!v.dieuKien.ngaySomNhat

export default function DatLichPage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [searchParams, setSearchParams] = useSearchParams()
  const gio = useGioTiem()
  const [buoc, setBuoc] = useState(0)
  /** undefined = mặc định chọn mọi vaccine đặt được của hồ sơ */
  const [dsMaVaccine, setDsMaVaccine] = useState<string[]>()
  const [lich, setLich] = useState<LichDaChon>()
  const [ketQua, setKetQua] = useState<DatLichResponse>()
  const datLich = useDatLichMutation(setKetQua)

  if (ketQua)
    return (
      <Card>
        <DatLichThanhCong ketQua={ketQua} />
      </Card>
    )
  if (gio.isLoading) return <Spin style={{ display: 'block', margin: '80px auto' }} />

  const dsHoSo = gio.data?.filter((h) => h.dsVaccine.length > 0) ?? []
  const hoSo = dsHoSo.find((h) => h.maHoSo === searchParams.get('maHoSo')) ?? dsHoSo[0]
  if (!hoSo)
    return (
      <>
        <PageHeader title="Đặt lịch tiêm" />
        <Empty description="Danh sách đăng ký tiêm đang trống. Hãy thêm vaccine trước khi đặt lịch.">
          <Button type="primary" onClick={() => navigate(PATHS.VACCINE)}>
            Xem danh mục vaccine
          </Button>
        </Empty>
      </>
    )

  const daChon = dsMaVaccine ?? hoSo.dsVaccine.filter(datDuoc).map((v) => v.maVaccine)
  const vaccineDaChon = hoSo.dsVaccine.filter((v) => daChon.includes(v.maVaccine))
  // Ngày hẹn sớm nhất: hôm nay, hoặc ngày muộn nhất mà Rule Engine cho phép trong các vaccine đã chọn
  const ngayToiThieu = vaccineDaChon.reduce(
    (max, v) => (v.dieuKien.ngaySomNhat && v.dieuKien.ngaySomNhat > max ? v.dieuKien.ngaySomNhat : max),
    toDateOnly(dayjs()),
  )

  const doiHoSo = (maHoSo: string) => {
    setSearchParams({ maHoSo }, { replace: true })
    setDsMaVaccine(undefined)
    setLich(undefined)
  }

  return (
    <>
      <PageHeader
        title="Đặt lịch tiêm"
        description="Chọn vaccine, cơ sở và khung giờ còn chỗ, sau đó xác nhận để tạo phiếu đăng ký."
      />
      <Card>
        <Steps
          current={buoc}
          style={{ marginBottom: 24 }}
          items={[
            { title: 'Chọn vaccine', content: hoSo.hoTen },
            { title: 'Chọn lịch hẹn', content: lich?.coSo.tenCoSo },
            { title: 'Xác nhận' },
          ]}
        />
        {buoc === 0 && (
          <ChonVaccineStep
            dsHoSo={dsHoSo}
            hoSo={hoSo}
            daChon={daChon}
            onDoiHoSo={doiHoSo}
            onChon={setDsMaVaccine}
            onTiep={() => setBuoc(1)}
          />
        )}
        {buoc === 1 && (
          <ChonLichStep
            // Đổi vaccine làm đổi ngày sớm nhất -> chọn lại lịch từ đầu
            key={ngayToiThieu}
            ngayToiThieu={ngayToiThieu}
            lich={lich}
            onQuayLai={() => setBuoc(0)}
            onChon={(l) => {
              setLich(l)
              setBuoc(2)
            }}
          />
        )}
        {buoc === 2 && lich && (
          <XacNhanStep
            hoSo={hoSo}
            dsVaccine={vaccineDaChon}
            lich={lich}
            loading={datLich.isPending}
            error={datLich.error}
            onQuayLai={() => {
              datLich.reset()
              void queryClient.invalidateQueries({ queryKey: DAT_LICH_KEYS.all })
              setBuoc(1)
            }}
            onXacNhan={() =>
              datLich.mutate({ maHoSo: hoSo.maHoSo, dsMaVaccine: daChon, maKhungGio: lich.khungGio.maKhungGio })
            }
          />
        )}
      </Card>
    </>
  )
}
