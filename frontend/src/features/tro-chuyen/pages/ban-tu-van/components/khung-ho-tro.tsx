import { CheckOutlined, CloseCircleOutlined, SendOutlined } from '@ant-design/icons'
import { App, Button, Empty, Flex, Input, Spin, Typography } from 'antd'
import { useEffect, useState } from 'react'
import { DanhSachTinNhan } from '@/features/tro-chuyen/components/danh-sach-tin-nhan'
import { StatusTag } from '@/components/ui/status-tag'
import { DO_DAI_TIN_NHAN_TOI_DA, LOAI_NGUOI_GUI, TRANG_THAI_CUOC } from '@/features/tro-chuyen/constants'
import { VAI_TRO } from '@/constants/roles'
import { TRANG_THAI_CHAT } from '@/constants/status'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useCuocTuVan } from '@/features/tro-chuyen/pages/ban-tu-van/hooks/use-tu-van'
import { formatNgayGio } from '@/utils/format'

/** Cột phải của bàn tư vấn: toàn bộ lịch sử (cả phần chat với AI) + tiếp nhận, trả lời, đóng. */
export function KhungHoTro({ id }: { id: string | null }) {
  const { user } = useAuth()
  const { modal } = App.useApp()
  const { chiTiet, tiepNhan, dong, gui, daDoc } = useCuocTuVan(id)
  const { mutate: danhDauDaDoc } = daDoc
  const [noiDung, setNoiDung] = useState('')
  const c = chiTiet.data?.thongTin
  const laCuaToi = c?.maNhanVien === user?.maTaiKhoan
  const soChuaDoc = c?.soTinChuaDoc ?? 0

  // Mở cuộc trò chuyện mình phụ trách thì coi như đã đọc tin của người dân (chạy lại khi số chưa đọc đổi)
  useEffect(() => {
    if (id && laCuaToi && soChuaDoc > 0) danhDauDaDoc(id)
  }, [id, laCuaToi, soChuaDoc, danhDauDaDoc])

  if (!id) return <Empty description="Chọn một yêu cầu ở danh sách bên trái" style={{ marginTop: 80 }} />
  if (!c) return <Spin style={{ display: 'block', margin: '80px auto' }} />

  const guiTin = () => {
    const text = noiDung.trim()
    if (!text) return
    gui.mutate({ ma: id, noiDung: text }, { onSuccess: () => setNoiDung('') })
  }

  const xacNhanDong = () =>
    modal.confirm({
      title: 'Đóng cuộc trò chuyện?',
      content: 'Người dân sẽ không gửi thêm tin trong cuộc trò chuyện này được nữa.',
      okText: 'Đóng',
      onOk: () => dong.mutateAsync(id),
    })

  return (
    <Flex vertical style={{ height: '100%' }}>
      <Flex
        justify="space-between"
        align="center"
        gap={8}
        wrap
        style={{ padding: '8px 12px', borderBottom: '1px solid #f0f0f0' }}
      >
        <div>
          <Typography.Text strong>{c.tenNguoiDung ?? 'Người dân'}</Typography.Text>{' '}
          <StatusTag map={TRANG_THAI_CHAT} value={c.trangThai} />
          <Typography.Text type="secondary" style={{ display: 'block', fontSize: 12 }}>
            {c.tenHoSo ? `Hồ sơ đang tư vấn: ${c.tenHoSo} · ` : ''}
            Yêu cầu lúc {formatNgayGio(c.thoiGianChuyenNhanVien)}
            {c.tenNhanVien ? ` · phụ trách: ${c.tenNhanVien}` : ''}
          </Typography.Text>
        </div>
        <Flex gap={8}>
          {c.trangThai === TRANG_THAI_CUOC.CHO_NHAN_VIEN && (
            <Button
              type="primary"
              icon={<CheckOutlined />}
              loading={tiepNhan.isPending}
              onClick={() => tiepNhan.mutate(id)}
            >
              Tiếp nhận
            </Button>
          )}
          {c.trangThai !== TRANG_THAI_CUOC.DA_DONG && (
            <Button
              danger
              icon={<CloseCircleOutlined />}
              onClick={xacNhanDong}
              disabled={
                c.trangThai === TRANG_THAI_CUOC.DANG_HO_TRO && !laCuaToi && user?.vaiTro !== VAI_TRO.QUAN_TRI_VIEN
              }
            >
              Đóng
            </Button>
          )}
        </Flex>
      </Flex>

      <DanhSachTinNhan
        tinNhan={chiTiet.data?.tinNhan ?? []}
        benPhai={LOAI_NGUOI_GUI.NHAN_VIEN}
        style={{ flex: 1, minHeight: 0 }}
      />

      <div style={{ padding: 12, borderTop: '1px solid #f0f0f0' }}>
        {c.trangThai === TRANG_THAI_CUOC.DANG_HO_TRO && laCuaToi ? (
          <Flex gap={8} align="flex-end">
            <Input.TextArea
              value={noiDung}
              onChange={(e) => setNoiDung(e.target.value)}
              onPressEnter={(e) => {
                if (e.shiftKey) return
                e.preventDefault()
                guiTin()
              }}
              placeholder="Nhập tin trả lời (Enter để gửi, Shift+Enter xuống dòng)"
              autoSize={{ minRows: 1, maxRows: 5 }}
              maxLength={DO_DAI_TIN_NHAN_TOI_DA}
            />
            <Button
              type="primary"
              icon={<SendOutlined />}
              loading={gui.isPending}
              onClick={guiTin}
              disabled={!noiDung.trim()}
            >
              Gửi
            </Button>
          </Flex>
        ) : (
          <Typography.Text type="secondary">
            {c.trangThai === TRANG_THAI_CUOC.CHO_NHAN_VIEN
              ? 'Bấm "Tiếp nhận" để trả lời người dân.'
              : c.trangThai === TRANG_THAI_CUOC.DA_DONG
                ? 'Cuộc trò chuyện đã đóng.'
                : 'Cuộc trò chuyện do nhân viên khác phụ trách.'}
          </Typography.Text>
        )}
      </div>
    </Flex>
  )
}
