import { HubConnectionBuilder, HubConnectionState, LogLevel, type HubConnection } from '@microsoft/signalr'
import { getSession } from './auth-session'
import { accessTokenConHan } from './http'
import { queryClient } from './query-client'

/**
 * Một kết nối SignalR duy nhất tới /hubs/app cho cả ứng dụng (thông báo, chat).
 * Dùng qua hook useRealtimeEvent thay vì gọi trực tiếp.
 */
let connection: HubConnection | null = null
/** Đăng xuất (stopRealtime) thì không tự kết nối lại. */
let dungChuDong = false
let daTungKetNoi = false
const nguoiNghe = new Set<() => void>()

/**
 * Gọi lại mỗi khi kết nối sẵn sàng: lần đầu và sau mỗi lần nối lại. Nối lại thì máy chủ cấp mã kết nối mới:
 * nhóm tài khoản / nhân viên tư vấn được máy chủ tự thêm lại, còn nhóm cuộc trò chuyện thì client phải vào lại.
 */
export function onDaKetNoi(cb: () => void): () => void {
  nguoiNghe.add(cb)
  return () => nguoiNghe.delete(cb)
}

function baoDaKetNoi() {
  // Lần nối lại: sự kiện trong lúc mất kết nối đã bị lỡ, tải lại dữ liệu đang hiển thị
  if (daTungKetNoi) void queryClient.invalidateQueries()
  daTungKetNoi = true
  nguoiNghe.forEach((cb) => cb())
}

export function getConnection(): HubConnection {
  if (!connection) {
    const conn = new HubConnectionBuilder()
      // Lấy token còn hạn cho mỗi lần kết nối / nối lại (token chỉ sống 15 phút)
      .withUrl('/hubs/app', { accessTokenFactory: accessTokenConHan })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()
    conn.onreconnected(baoDaKetNoi)
    // Tự nối lại hết lượt (máy chủ tắt hoặc mất mạng quá ~40 giây) thì kết nối đóng hẳn: khởi động lại, giãn dần
    conn.onclose(() => {
      if (!dungChuDong) void startRealtime()
    })
    connection = conn
  }
  return connection
}

const THU_LAI_TOI_DA_MS = 60_000

export async function startRealtime(lanThu = 0) {
  dungChuDong = false
  const conn = getConnection()
  if (conn.state !== HubConnectionState.Disconnected || !getSession()) return
  try {
    await conn.start()
    baoDaKetNoi()
  } catch {
    if (!getSession() || dungChuDong) return
    // withAutomaticReconnect chỉ áp dụng sau lần kết nối đầu – tự thử lại, giãn dần 5s, 10s, 20s… tối đa 60s
    setTimeout(() => void startRealtime(lanThu + 1), Math.min(5000 * 2 ** lanThu, THU_LAI_TOI_DA_MS))
  }
}

export async function stopRealtime() {
  dungChuDong = true
  daTungKetNoi = false
  if (connection && connection.state !== HubConnectionState.Disconnected) await connection.stop()
  connection = null
}
