// Kết quả AI tra cứu & giải thích lịch tiêm của một hồ sơ

/** Một mũi gợi ý (ngày lấy từ Rule Engine). */
export interface MuiGoiY {
  maVaccine: string
  tenVaccine: string
  thuocTcmr: boolean
  muiThu: number
  /** YYYY-MM-DD */
  ngayGoiY: string
  /** Trạng thái lúc tạo; null với kết quả cũ */
  trangThai: string | null
  ghiChu: string | null
}

export interface GiaiThichLich {
  ngayTao: string
  maHoSo: string
  maCuocTroChuyen: string | null
  giaiThich: string
  danhSach: MuiGoiY[]
}
