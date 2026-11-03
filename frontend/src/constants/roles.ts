/** Giá trị VaiTro.tenVaiTro – khớp Domain/Constants/HangSo.cs ở backend. */
export const VAI_TRO = {
  NGUOI_DAN: 'NGUOI_DAN',
  LE_TAN_THU_NGAN: 'LE_TAN_THU_NGAN',
  BAC_SI: 'BAC_SI',
  DIEU_DUONG: 'DIEU_DUONG',
  QUAN_TRI_VIEN: 'QUAN_TRI_VIEN',
} as const

export type VaiTro = (typeof VAI_TRO)[keyof typeof VAI_TRO]

export const TEN_VAI_TRO: Record<VaiTro, string> = {
  NGUOI_DAN: 'Người dân',
  LE_TAN_THU_NGAN: 'Lễ tân & Thu ngân',
  BAC_SI: 'Bác sĩ sàng lọc',
  DIEU_DUONG: 'Điều dưỡng tiêm',
  QUAN_TRI_VIEN: 'Quản trị viên',
}

export const NHAN_VIEN: VaiTro[] = [VAI_TRO.LE_TAN_THU_NGAN, VAI_TRO.BAC_SI, VAI_TRO.DIEU_DUONG]
