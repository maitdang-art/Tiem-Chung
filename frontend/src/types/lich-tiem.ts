/** Một mũi trong lịch tiêm đề xuất do Rule Engine tính. */
export interface MuiTiemDeXuat {
  maVaccine: string
  tenVaccine: string
  thuocTcmr: boolean
  muiThu: number
  doTuoiThang: number | null
  /** YYYY-MM-DD */
  ngayDuKien: string
  /** DA_TIEM | DEN_HAN | QUA_HAN | CHUA_DEN_HAN */
  trangThai: string
  ghiChu: string | null
}
