import { Modal } from 'antd'
import { MoiTiemPanel } from '@/components/tcmr/moi-tiem-panel'
import type { DotTiem } from '@/types/tcmr'

/** Mời tiêm theo địa bàn cho một đợt: xem đối tượng, gửi lời mời, danh sách cần liên hệ. */
export function MoiTiemModal({ dot, onClose }: { dot: DotTiem | null; onClose: () => void }) {
  return (
    <Modal
      open={!!dot}
      title={dot ? `Mời tiêm: ${dot.tenDot}` : ''}
      width={1040}
      onCancel={onClose}
      footer={null}
      destroyOnHidden
    >
      {dot && <MoiTiemPanel dot={dot} />}
    </Modal>
  )
}
