import { useEffect, useLayoutEffect, useRef } from 'react'
import { getConnection } from '@/lib/realtime'

/**
 * Lắng nghe một sự kiện SignalR từ /hubs/app trong vòng đời component.
 * Ví dụ: useRealtimeEvent('thongBaoMoi', (tb) => ...)
 */
export function useRealtimeEvent<T = unknown>(event: string, handler: (data: T) => void) {
  const handlerRef = useRef(handler)
  useLayoutEffect(() => {
    handlerRef.current = handler
  })

  useEffect(() => {
    const conn = getConnection()
    const listener = (data: T) => handlerRef.current(data)
    conn.on(event, listener)
    return () => conn.off(event, listener)
  }, [event])
}
