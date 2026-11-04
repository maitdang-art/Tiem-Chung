export interface ThongKeQuery {
  tuNgay?: string
  denNgay?: string
  maCoSo?: string
}

/** Cặp nhãn – số lượng (trạng thái phiếu, loại chương trình, mức độ phản ứng…). */
export interface SoLuongTheoNhom {
  nhom: string
  soLuong: number
}

export interface ThongKe {
  tuNgay: string
  denNgay: string
  tongMuiDaTiem: number
  soNguoiDuocTiem: number
  tongPhieu: number
  phieuTheoTrangThai: SoLuongTheoNhom[]
  doanhThu: { tongThu: number; tongHoan: number; doanhThu: number }
  muiTiemTheoNgay: { ngay: string; soMui: number }[]
  topVaccine: { maVaccine: string; tenVaccine: string; soMui: number }[]
  muiTheoChuongTrinh: SoLuongTheoNhom[]
  phanUng: { soCaTheoDoi: number; soCaPhanUng: number; theoMucDo: SoLuongTheoNhom[] }
  kho: { soTonThap: number; soLoSapHetHan: number; soLoDaHetHan: number }
}
