import type { BaseQuery } from '@/types/common'
import type { HoSo, MuiDaTiem } from '@/features/ho-so/types/ho-so'

/** Một mũi trong phiếu đăng ký. */
export interface ChiTietPhieu {
  maChiTiet: string
  maVaccine: string
  tenVaccine: string
  muiThu: number
  donGia: number
  /** TRANG_THAI_CHI_TIET */
  trangThai: string
}

/** Phiếu trong hàng chờ của nhân viên (tiếp nhận, khám, tiêm). */
export interface PhieuTaiCoSo {
  maPhieu: string
  soDon: string
  /** DICH_VU | TCMR */
  loaiPhieu: string
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  tenNguoiDat: string
  sdtNguoiDat: string
  /** YYYY-MM-DD – ngày hẹn (dịch vụ) hoặc ngày bắt đầu đợt (TCMR) */
  ngayHen: string
  ngayHenDen: string
  /** HH:mm:ss */
  gioBatDau: string
  gioKetThuc: string
  tenDot: string | null
  tongTien: number
  /** Tổng đơn giá các mũi còn tính tiền. */
  soTienPhaiTra: number
  trangThai: string
  trangThaiThanhToan: string
  lyDo: string | null
  coHoaDon: boolean
  ngayCapNhat: string
  chiTiet: ChiTietPhieu[]
}

export interface PhieuTaiCoSoQuery extends BaseQuery {
  ngay?: string
  trangThai?: string
}

export interface ThuTienRequest {
  phuongThuc: string
  maGiaoDich?: string | null
}

export interface HoaDon {
  maHoaDon: string
  soHoaDon: string
  ngayLap: string
  tenNguoiLap: string
  soDon: string
  tenCoSo: string
  diaChiCoSo: string
  sdtCoSo: string | null
  tenKhachHang: string
  sdtKhachHang: string
  tenNguoiTiem: string
  chiTiet: ChiTietPhieu[]
  tongTienTruocThue: number
  thueSuat: number
  tienThue: number
  tongThanhToan: number
  phuongThucThanhToan: string | null
}

/** Kết quả Rule Engine cho một mũi đang chờ chỉ định. */
export interface KiemTraMui {
  maChiTiet: string
  chongChiDinhVaccine: string | null
  ketQua: { duocTiem: boolean; muiThu: number; ngaySomNhat: string | null; lyDo: string[] }
}

export interface PhieuKham {
  phieu: PhieuTaiCoSo
  hoSo: HoSo
  soTiem: MuiDaTiem[]
  kiemTra: KiemTraMui[]
}

export interface ChiDinhMui {
  maChiTiet: string
  trangThai: string
}

export interface KhamSangLocRequest {
  canNang?: number | null
  nhietDo: number
  huyetAp?: string | null
  nhipTim?: number | null
  ketQuaKham?: string | null
  ketLuan: string
  camKetTiem: boolean
  boQuaCanhBaoSot: boolean
  lyDoBoQuaCanhBaoSot?: string | null
  chiDinh: ChiDinhMui[]
}

export interface KhamSangLocTomTat {
  tenBacSi: string
  canNang: number | null
  nhietDo: number
  huyetAp: string | null
  nhipTim: number | null
  ketQuaKham: string | null
  ketLuan: string
  thoiGianKham: string
}

export interface LoVaccine {
  maLo: string
  soLo: string
  hanSuDung: string
  soLuongTon: number
  nguonCap: string
}

export interface LoChoMui {
  maChiTiet: string
  /** Sắp theo hạn dùng – phần tử đầu là lô gợi ý (hết hạn sớm nhất). */
  loKhaDung: LoVaccine[]
  /** DUONG_DUNG – vị trí tiêm phải khớp (UONG chỉ chọn "Uống"). */
  duongDung: string
  /** Thể tích một liều (ml). */
  lieuLuong: number
}

export interface PhieuTiem {
  phieu: PhieuTaiCoSo
  tienSuBenh: string | null
  diUng: string | null
  kham: KhamSangLocTomTat | null
  /** false khi phiếu dịch vụ chưa thanh toán */
  duocTiem: boolean
  lo: LoChoMui[]
}

export interface TiemMuiRequest {
  maLo?: string | null
  viTriTiem: string
}

export interface TheoDoi {
  maTheoDoi: string
  maLichSu: string
  maPhieu: string
  soDon: string
  hoTen: string
  ngaySinh: string
  tenVaccine: string
  muiThu: number
  soLo: string | null
  viTriTiem: string | null
  thoiGianBatDau: string
  thoiGianDuKienKetThuc: string
  tenNguoiTheoDoi: string
}

export interface KetThucTheoDoiRequest {
  coPhanUng: boolean
  mucDo?: string | null
  moTaPhanUng?: string | null
  xuLy?: string | null
  ketLuan: string
}

export interface HoSoTraCuu {
  maHoSo: string
  hoTen: string
  ngaySinh: string
  tuoiThang: number
  gioiTinh: string
  quanHe: string
  soDinhDanh: string | null
  /** Chủ tài khoản, hoặc người liên hệ ghi tại quầy khi hồ sơ chưa có tài khoản. */
  tenLienHe: string | null
  sdtLienHe: string | null
  coTaiKhoan: boolean
}

/** Khung giờ hôm nay của cơ sở – lễ tân chọn khi đăng ký tại quầy. */
export interface KhungGioHomNay {
  maKhungGio: string
  /** HH:mm:ss */
  gioBatDau: string
  gioKetThuc: string
  conLai: number
}

/** Tạo hồ sơ cho khách đến quầy (chưa cần tài khoản). */
export interface TaoHoSoTaiQuayRequest {
  hoTen: string
  /** YYYY-MM-DD */
  ngaySinh: string
  gioiTinh: string
  soDinhDanh?: string | null
  hoTenNguoiLienHe: string
  sdtNguoiLienHe: string
  maPhuongXa?: string | null
  diaChi?: string | null
  tienSuBenh?: string | null
  diUng?: string | null
}

export interface DangKyTaiQuayRequest {
  maHoSo: string
  dsMaVaccine: string[]
  /** Chỉ vaccine dịch vụ; bỏ trống = hệ thống chọn khung giờ hiện tại / gần nhất. */
  maKhungGio?: string | null
}

export interface DangKyTaiQuayResponse {
  maPhieu: string
  soDon: string
  tongTien: number
  /** In cho khách để sau này liên kết hồ sơ vào tài khoản (null nếu hồ sơ đã có tài khoản). */
  maLienKet: string | null
}
