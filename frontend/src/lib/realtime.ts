import { HubConnectionBuilder, HubConnectionState, LogLevel, type HubConnection } from '@microsoft/signalr'
import { getSession } from '@/lib/auth-session'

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

export async function startRealtime() {
  const conn = getConnection()
  if (conn.state === HubConnectionState.Disconnected && getSession()) {
    try {
      await conn.start()
    } catch {
      // Máy chủ chưa sẵn sàng – withAutomaticReconnect chỉ áp dụng sau lần kết nối đầu, thử lại sau 5 giây
      setTimeout(startRealtime, 5000)
    }
  }
}

export async function stopRealtime() {
  if (connection && connection.state !== HubConnectionState.Disconnected) await connection.stop()
  connection = null
}
