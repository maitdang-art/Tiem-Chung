import { CustomerServiceOutlined, LoadingOutlined, RobotOutlined, UserOutlined } from '@ant-design/icons'
import { Avatar, Flex, Typography } from 'antd'
import { useEffect, useRef, type CSSProperties, type ReactNode } from 'react'
import { NoiDungTinNhan } from '@/components/ui/noi-dung-tin-nhan'
import { LOAI_NGUOI_GUI } from '@/features/tro-chuyen/constants'
import type { TinNhan } from '@/features/tro-chuyen/types/chat-ai'
import { formatNgayGio } from '@/utils/format'

const AVATAR: Record<string, { icon: ReactNode; color: string; ten: string }> = {
  [LOAI_NGUOI_GUI.NGUOI_DUNG]: { icon: <UserOutlined />, color: '#8c8c8c', ten: 'Người dân' },
  [LOAI_NGUOI_GUI.AI]: { icon: <RobotOutlined />, color: '#722ed1', ten: 'Trợ lý AI' },
  [LOAI_NGUOI_GUI.NHAN_VIEN]: {
    icon: <CustomerServiceOutlined />,
    color: 'var(--tc-color-primary)',
    ten: 'Nhân viên tư vấn',
  },
}

interface Props {
  tinNhan: TinNhan[]
  /** Loại người gửi hiển thị bên phải (tin "của tôi"). */
  benPhai: string
  /** Tin nhắn đầu tiên hiển thị khi chưa có tin nào (không lưu). */
  loiChao?: string
  /** Tin đang gửi (hiển thị mờ trong lúc chờ máy chủ). */
  dangGui?: string | null
  /** Hiện "đang trả lời…" của trợ lý AI. */
  dangTraLoi?: boolean
  style?: CSSProperties
}

function BongTin({
  loai,
  ten,
  noiDung,
  thoiGian,
  phai,
  mo,
}: {
  loai: string
  ten?: string | null
  noiDung: ReactNode
  thoiGian?: string
  phai: boolean
  mo?: boolean
}) {
  const av = AVATAR[loai] ?? AVATAR[LOAI_NGUOI_GUI.NGUOI_DUNG]
  return (
    <Flex gap={8} justify={phai ? 'flex-end' : 'flex-start'} align="flex-end" style={{ opacity: mo ? 0.6 : 1 }}>
      {!phai && <Avatar size="small" icon={av.icon} style={{ background: av.color, flexShrink: 0 }} />}
      <div style={{ maxWidth: '82%' }}>
        {!phai && (
          <Typography.Text type="secondary" style={{ fontSize: 12 }}>
            {ten ?? av.ten}
          </Typography.Text>
        )}
        <div
          style={{
            background: phai ? 'var(--tc-color-primary)' : '#f5f5f5',
            color: phai ? '#fff' : 'rgba(0,0,0,0.88)',
            padding: '8px 12px',
            borderRadius: 12,
            borderBottomRightRadius: phai ? 4 : 12,
            borderBottomLeftRadius: phai ? 12 : 4,
          }}
        >
          {noiDung}
        </div>
        {thoiGian && (
          <Typography.Text
            type="secondary"
            style={{ fontSize: 11, display: 'block', textAlign: phai ? 'right' : 'left' }}
          >
            {formatNgayGio(thoiGian)}
          </Typography.Text>
        )}
      </div>
    </Flex>
  )
}

/** Danh sách tin nhắn dạng bong bóng chat, tự cuộn xuống tin mới nhất – dùng cho người dân và nhân viên. */
export function DanhSachTinNhan({ tinNhan, benPhai, loiChao, dangGui, dangTraLoi, style }: Props) {
  const khungRef = useRef<HTMLDivElement>(null)

  // Chỉ cuộn khung tin nhắn (không cuộn cả trang)
  useEffect(() => {
    const khung = khungRef.current
    if (khung) khung.scrollTop = khung.scrollHeight
  }, [tinNhan.length, dangGui, dangTraLoi])

  return (
    <Flex ref={khungRef} vertical gap={12} style={{ overflowY: 'auto', padding: 12, ...style }}>
      {tinNhan.length === 0 && loiChao && (
        <BongTin loai={LOAI_NGUOI_GUI.AI} noiDung={<NoiDungTinNhan text={loiChao} />} phai={false} />
      )}
      {tinNhan.map((t) => (
        <BongTin
          key={t.maTinNhan}
          loai={t.loaiNguoiGui}
          ten={t.loaiNguoiGui === LOAI_NGUOI_GUI.NHAN_VIEN ? t.tenNguoiGui : undefined}
          noiDung={<NoiDungTinNhan text={t.noiDung} />}
          thoiGian={t.thoiGianGui}
          phai={t.loaiNguoiGui === benPhai}
        />
      ))}
      {dangGui && <BongTin loai={benPhai} noiDung={<NoiDungTinNhan text={dangGui} />} phai mo />}
      {dangTraLoi && (
        <BongTin
          loai={LOAI_NGUOI_GUI.AI}
          noiDung={
            <Typography.Text type="secondary">
              <LoadingOutlined /> Trợ lý đang soạn câu trả lời…
            </Typography.Text>
          }
          phai={false}
        />
      )}
    </Flex>
  )
}
