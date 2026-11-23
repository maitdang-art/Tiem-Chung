import type { BaseQuery } from '@/types/common'

export interface ThongBao {
  maThongBao: string
  tieuDe: string
  noiDung: string
  loaiThongBao: string
  daDoc: boolean
  ngayTao: string
  maPhieu: string | null
  maDot: string | null
}

export interface ThongBaoQuery extends BaseQuery {
  chiChuaDoc?: boolean
}
