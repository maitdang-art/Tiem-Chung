export interface TaoThanhToanResponse {
  maThanhToan: string
  /** URL chuyển người dùng sang cổng thanh toán. */
  urlThanhToan: string
  tenCong: string
}

export interface KetQuaThanhToan {
  maThanhToan: string
  maPhieu: string
  soDon: string
  trangThai: string
  soTien: number
  maGiaoDich: string | null
  ngayThanhToan: string
}
