import { CustomerServiceOutlined, PlusOutlined, SendOutlined } from '@ant-design/icons'
import { Alert, Button, Flex, Input, Select, Tag, Tooltip, Typography } from 'antd'
import { useEffect, useState, type CSSProperties } from 'react'
import { Link } from 'react-router'
import { DanhSachTinNhan } from './danh-sach-tin-nhan'
import {
  CHE_DO,
  DO_DAI_TIN_NHAN_TOI_DA,
  GOI_Y_CAU_HOI,
  GOI_Y_CO_HO_SO,
  LOAI_NGUOI_GUI,
  LOI_CHAO,
  TRANG_THAI_CUOC,
} from '@/features/tro-chuyen/constants'
import type { TroChuyenState } from '@/features/tro-chuyen/hooks/use-tro-chuyen'
import { PATHS } from '@/app/routes/paths'
import { LOI_NHAC_THAM_KHAO } from '@/constants/ai'

interface Props {
  /** Trạng thái từ useTroChuyen() của component cha (để cha đọc được số tin chưa đọc…). */
  chat: TroChuyenState
  /** Chiều cao vùng tin nhắn. */
  chieuCaoTinNhan?: CSSProperties['height']
  /** Panel đang hiển thị (để đánh dấu đã đọc). */
  dangHienThi?: boolean
}

/** Khung chat tư vấn đầy đủ (chọn hồ sơ, gợi ý, gặp nhân viên, lời nhắc) – dùng trong nút chat nổi và trang /tu-van. */
export function ChatPanel({ chat, chieuCaoTinNhan = 380, dangHienThi = true }: Props) {
  const [noiDung, setNoiDung] = useState('')
  const { thongTin, danhDauDaDoc } = chat
  const daDong = thongTin?.trangThai === TRANG_THAI_CUOC.DA_DONG
  const cheDoNhanVien = thongTin?.cheDo === CHE_DO.NHAN_VIEN && !daDong

  useEffect(() => {
    if (dangHienThi) danhDauDaDoc()
  }, [dangHienThi, thongTin?.soTinChuaDoc, danhDauDaDoc])

  const gui = (text: string) => {
    chat.guiTin(text)
    setNoiDung('')
  }

  const goiY = chat.maHoSo ? [GOI_Y_CO_HO_SO, ...GOI_Y_CAU_HOI] : GOI_Y_CAU_HOI

  return (
    <Flex vertical style={{ height: '100%' }}>
      <Flex gap={8} align="center" wrap style={{ padding: '8px 12px', borderBottom: '1px solid #f0f0f0' }}>
        {chat.laNguoiDan ? (
          <Tooltip title="Chọn hồ sơ để trợ lý tra lịch tiêm do hệ thống (Rule Engine) tính cho người này">
            <Select
              size="small"
              allowClear
              placeholder="Tư vấn cho hồ sơ…"
              style={{ minWidth: 180, flex: 1 }}
              value={chat.maHoSo ?? undefined}
              onChange={(v) => chat.chonHoSo(v ?? null)}
              disabled={daDong}
              options={chat.dsHoSo.map((h) => ({ value: h.maHoSo, label: h.hoTen }))}
            />
          </Tooltip>
        ) : (
          <Typography.Text type="secondary" style={{ flex: 1, fontSize: 12 }}>
            {chat.user ? 'Trợ lý tư vấn tiêm chủng' : 'Bạn đang chat với tư cách khách'}
          </Typography.Text>
        )}
        {!cheDoNhanVien && !daDong && (
          <Button
            size="small"
            icon={<CustomerServiceOutlined />}
            onClick={chat.gapNhanVien}
            loading={chat.dangGapNhanVien}
            disabled={!chat.user}
          >
            Gặp nhân viên
          </Button>
        )}
        <Tooltip title="Cuộc trò chuyện mới">
          <Button size="small" icon={<PlusOutlined />} onClick={chat.cuocMoi} aria-label="Cuộc trò chuyện mới" />
        </Tooltip>
      </Flex>

      {!chat.user && (
        <Alert
          type="info"
          banner
          showIcon={false}
          title={
            <span style={{ fontSize: 12 }}>
              <Link to={PATHS.DANG_NHAP}>Đăng nhập</Link> để chọn hồ sơ người tiêm và gặp nhân viên tư vấn.
            </span>
          }
        />
      )}
      {thongTin?.trangThai === TRANG_THAI_CUOC.CHO_NHAN_VIEN && (
        <Alert type="warning" banner title="Đã chuyển yêu cầu, đang chờ nhân viên tư vấn tiếp nhận…" />
      )}
      {thongTin?.trangThai === TRANG_THAI_CUOC.DANG_HO_TRO && (
        <Alert type="success" banner title={`${thongTin.tenNhanVien ?? 'Nhân viên tư vấn'} đang hỗ trợ bạn.`} />
      )}

      <DanhSachTinNhan
        tinNhan={chat.tinNhan}
        benPhai={LOAI_NGUOI_GUI.NGUOI_DUNG}
        loiChao={LOI_CHAO}
        dangGui={chat.dangGui}
        dangTraLoi={chat.dangChoAi}
        style={{ height: chieuCaoTinNhan, flex: chieuCaoTinNhan === '100%' ? 1 : undefined }}
      />

      {chat.tinNhan.length === 0 && !chat.dangGui && (
        <Flex gap={6} wrap style={{ padding: '0 12px 8px' }}>
          {goiY.map((g) => (
            <Tag key={g} color="blue" style={{ cursor: 'pointer', whiteSpace: 'normal' }} onClick={() => gui(g)}>
              {g}
            </Tag>
          ))}
        </Flex>
      )}

      <div style={{ padding: 12, borderTop: '1px solid #f0f0f0' }}>
        {daDong ? (
          <Flex vertical align="center" gap={8}>
            <Typography.Text type="secondary">Cuộc trò chuyện đã kết thúc.</Typography.Text>
            <Button type="primary" icon={<PlusOutlined />} onClick={chat.cuocMoi}>
              Bắt đầu cuộc trò chuyện mới
            </Button>
          </Flex>
        ) : (
          <Flex gap={8} align="flex-end">
            <Input.TextArea
              value={noiDung}
              onChange={(e) => setNoiDung(e.target.value)}
              onPressEnter={(e) => {
                if (e.shiftKey) return
                e.preventDefault()
                gui(noiDung)
              }}
              placeholder={
                cheDoNhanVien ? 'Nhắn cho nhân viên tư vấn…' : 'Nhập câu hỏi (Enter để gửi, Shift+Enter xuống dòng)'
              }
              autoSize={{ minRows: 1, maxRows: 4 }}
              maxLength={DO_DAI_TIN_NHAN_TOI_DA}
            />
            <Button
              type="primary"
              icon={<SendOutlined />}
              onClick={() => gui(noiDung)}
              loading={!!chat.dangGui}
              disabled={!noiDung.trim()}
              aria-label="Gửi"
            />
          </Flex>
        )}
        <Typography.Text type="secondary" style={{ fontSize: 11, display: 'block', marginTop: 6 }}>
          {LOI_NHAC_THAM_KHAO}
        </Typography.Text>
      </div>
    </Flex>
  )
}
