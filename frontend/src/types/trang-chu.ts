export interface CoSoCongKhai {
  maCoSo: string
  tenCoSo: string
  diaChi: string
  quanHuyen: string
  soDienThoai: string | null
  gioLamViec: string | null
  laTramYTe: boolean
}

export interface TrangChuTongQuan {
  soCoSo: number
  soVaccine: number
  soNhomBenh: number
  soMuiDaTiem: number
  soNguoiDan: number
  dsCoSo: CoSoCongKhai[]
}
