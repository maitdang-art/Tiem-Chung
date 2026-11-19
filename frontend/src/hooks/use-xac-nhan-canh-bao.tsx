import { App } from 'antd'
import { layCanhBao } from '@/utils/error'

/**
 * Backend trả cảnh báo cần xác nhận (ví dụ lệch độ tuổi) → hiện hộp thoại liệt kê cảnh báo;
 * người dùng bấm "Vẫn lưu" thì gọi lại kèm cờ bỏ qua cảnh báo.
 * Trả về true nếu lỗi là cảnh báo (đã xử lý), false nếu là lỗi thường.
 */
export function useXacNhanCanhBao() {
  const { modal } = App.useApp()

  return (error: unknown, vanLuu: () => void): boolean => {
    const dsCanhBao = layCanhBao(error)
    if (!dsCanhBao) return false
    modal.confirm({
      title: 'Kiểm tra lại độ tuổi',
      width: 520,
      content: (
        <>
          <ul style={{ paddingLeft: 18, margin: '8px 0' }}>
            {dsCanhBao.map((c) => (
              <li key={c} style={{ marginBottom: 6 }}>
                {c}
              </li>
            ))}
          </ul>
          Thường là nhập nhầm. Chỉ lưu khi có chỉ đạo tiêm ngoài khoảng tuổi thông thường (ví dụ chống dịch).
        </>
      ),
      okText: 'Vẫn lưu',
      cancelText: 'Xem lại',
      onOk: vanLuu,
    })
    return true
  }
}
