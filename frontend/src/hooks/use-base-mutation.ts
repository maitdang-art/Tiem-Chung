import { useMutation, useQueryClient, type QueryKey } from '@tanstack/react-query'
import { App } from 'antd'
import type { ApiRes } from '@/types/common'
import { getApiErrorMessage, layCanhBao } from '@/utils/error'

interface Options<TData, TVariables> {
  mutationFn: (variables: TVariables) => Promise<ApiRes<TData>>
  /** Các query cần tải lại sau khi thành công. */
  invalidateQueries?: QueryKey[]
  /** Mặc định hiện message của backend; false để tắt. */
  successMessage?: string | false
  onSuccess?: (data: TData, variables: TVariables) => void
}

/** useMutation + thông báo thành công/thất bại + làm mới dữ liệu – dùng cho mọi thao tác ghi. */
export function useBaseMutation<TData = unknown, TVariables = void>({
  mutationFn,
  invalidateQueries = [],
  successMessage,
  onSuccess,
}: Options<TData, TVariables>) {
  const { message } = App.useApp()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn,
    onSuccess: async (res, variables) => {
      await Promise.all(invalidateQueries.map((queryKey) => queryClient.invalidateQueries({ queryKey })))
      if (successMessage !== false) message.success(successMessage ?? res.message)
      onSuccess?.(res.data, variables)
    },
    onError: (error) => {
      // Cảnh báo cần xác nhận do màn hình gọi tự hiện hộp thoại (useXacNhanCanhBao), không báo lỗi
      if (layCanhBao(error)) return
      message.error(getApiErrorMessage(error))
    },
  })
}
