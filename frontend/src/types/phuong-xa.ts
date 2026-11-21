export type LoaiPhuongXa = 'PHUONG' | 'XA' | 'DAC_KHU'

/** Phường/xã Đà Nẵng (mã đơn vị hành chính 5 số). */
export interface PhuongXa {
  maPhuongXa: string
  tenPhuongXa: string
  loai: LoaiPhuongXa
}
