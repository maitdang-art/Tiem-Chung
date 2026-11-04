import { HubConnectionBuilder, HubConnectionState, LogLevel, type HubConnection } from '@microsoft/signalr'
import { getSession } from '@/lib/auth-session'
import { http } from '@/lib/http'

/**
 * Một kết nối SignalR duy nhất tới /hubs/app cho cả ứng dụng (thông báo, chat).
 * Dùng qua hook useRealtimeEvent thay vì gọi trực tiếp.
 */
let connection: HubConnection | null = null

export function getConnection(): HubConnection {
  connection ??= new HubConnectionBuilder()
    .withUrl('/hubs/app', { accessTokenFactory: () => getSession()?.accessToken ?? '' })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()
  return connection
}

const THU_LAI_TOI_DA_MS = 60_000

export async function startRealtime(lanThu = 0) {
  const conn = getConnection()
  if (conn.state !== HubConnectionState.Disconnected || !getSession()) return
  try {
    await conn.start()
  } catch {
    // Token có thể đã hết hạn: gọi một API cần đăng nhập để http client tự làm mới token (hoặc xóa phiên nếu hết hạn hẳn)
    await http.get('/api/auth/toi').catch(() => undefined)
    if (!getSession()) return
    // withAutomaticReconnect chỉ áp dụng sau lần kết nối đầu – tự thử lại, giãn dần 5s, 10s, 20s… tối đa 60s
    setTimeout(() => void startRealtime(lanThu + 1), Math.min(5000 * 2 ** lanThu, THU_LAI_TOI_DA_MS))
  }
}

export async function stopRealtime() {
  if (connection && connection.state !== HubConnectionState.Disconnected) await connection.stop()
  connection = null
}
