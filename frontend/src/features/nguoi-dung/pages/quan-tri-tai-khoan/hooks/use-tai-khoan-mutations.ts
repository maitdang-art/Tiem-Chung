import { useBaseMutation } from '@/hooks/use-base-mutation'
import quanTriTaiKhoanService from '@/features/nguoi-dung/api/quan-tri-tai-khoan-service'
import type { CapNhatTaiKhoanRequest, TaoTaiKhoanRequest } from '@/features/nguoi-dung/types/quan-ly-tai-khoan'

export const TAI_KHOAN_KEYS = { all: ['tai-khoan', 'quan-tri'] as const }

export function useTaiKhoanMutations() {
  const invalidateQueries = [TAI_KHOAN_KEYS.all]

  const create = useBaseMutation({
    mutationFn: (data: TaoTaiKhoanRequest) => quanTriTaiKhoanService.create(data),
    invalidateQueries,
  })
  const update = useBaseMutation({
    mutationFn: ({ id, data }: { id: string; data: CapNhatTaiKhoanRequest }) => quanTriTaiKhoanService.update(id, data),
    invalidateQueries,
  })
  const khoa = useBaseMutation({ mutationFn: (id: string) => quanTriTaiKhoanService.khoa(id), invalidateQueries })
  const moKhoa = useBaseMutation({ mutationFn: (id: string) => quanTriTaiKhoanService.moKhoa(id), invalidateQueries })
  const datLaiMatKhau = useBaseMutation({
    mutationFn: ({ id, matKhauMoi }: { id: string; matKhauMoi: string }) =>
      quanTriTaiKhoanService.datLaiMatKhau(id, matKhauMoi),
  })

  return { create, update, khoa, moKhoa, datLaiMatKhau }
}
