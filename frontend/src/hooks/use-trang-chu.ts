import { useQuery } from '@tanstack/react-query'
import trangChuService from '@/services/trang-chu-service'

export function useTrangChu() {
  return useQuery({
    queryKey: ['trang-chu'],
    queryFn: async () => (await trangChuService.tongQuan()).data,
    staleTime: 5 * 60 * 1000,
  })
}
