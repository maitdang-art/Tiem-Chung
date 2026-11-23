import type { QuanLyPhieuQuery } from '@/features/dat-lich/types/quan-ly-phieu'

export const QUAN_LY_PHIEU_KEYS = {
  all: ['quan-ly-phieu'] as const,
  list: (q: QuanLyPhieuQuery) => ['quan-ly-phieu', 'list', q] as const,
  detail: (id: string) => ['quan-ly-phieu', id] as const,
}
