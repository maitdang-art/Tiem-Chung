import { Modal } from 'antd'
import dayjs from 'dayjs'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { PHIEU_CUA_TOI_KEYS } from '@/features/dat-lich/hooks/use-phieu-cua-toi'
import { ChonLichStep } from '@/features/dat-lich/pages/dat-lich/components/chon-lich-step'
import phieuCuaToiService from '@/features/dat-lich/api/phieu-cua-toi-service'
import { toDateOnly } from '@/utils/format'

interface Props {
  open: boolean
  maPhieu: string
  onClose: () => void
}

/** Người dân chọn cơ sở + khung giờ mới cho phiếu dịch vụ đã đặt lịch, trước khi đến cơ sở (dùng lại bước chọn lịch của trang đặt lịch). */
export function DoiLichModal({ open, maPhieu, onClose }: Props) {
  const doiLich = useBaseMutation({
    mutationFn: (maKhungGio: string) => phieuCuaToiService.doiLich(maPhieu, maKhungGio),
    invalidateQueries: [PHIEU_CUA_TOI_KEYS.all],
    onSuccess: onClose,
  })

  return (
    <Modal open={open} title="Đổi lịch hẹn" footer={null} onCancel={onClose} width={720} destroyOnHidden>
      <ChonLichStep
        ngayToiThieu={toDateOnly(dayjs().add(1, 'day'))}
        onChon={(lich) => doiLich.mutate(lich.khungGio.maKhungGio)}
        onQuayLai={onClose}
      />
    </Modal>
  )
}
