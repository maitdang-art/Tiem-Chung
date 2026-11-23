import { QueryClient } from '@tanstack/react-query'
import { ApiError } from '@/types/common'

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      refetchOnWindowFocus: false,
      // Không thử lại với lỗi nghiệp vụ (4xx)
      retry: (count, error) =>
        !(error instanceof ApiError && error.statusCode >= 400 && error.statusCode < 500) && count < 2,
    },
  },
})
