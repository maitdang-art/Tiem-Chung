import type { BaseQuery } from '@/types/common'

/** CuocTroChuyenResponse – dùng chung cho người dân và bàn tư vấn của nhân viên. */
export interface CuocTroChuyen {
  maCuocTroChuyen: string
  /** AI | NHAN_VIEN */
  cheDo: string
  /** DANG_CHAT_AI | CHO_NHAN_VIEN | DANG_HO_TRO | DA_DONG */
  trangThai: string
  maHoSo: string | null
  tenHoSo: string | null
  /** null với khách chưa đăng nhập */
  tenNguoiDung: string | null
  maNhanVien: string | null
  tenNhanVien: string | null
  thoiGianChuyenNhanVien: string | null
  ngayTao: string
  ngayCapNhat: string
  tinNhanCuoi: string | null
  /** Người dân: tin của AI/nhân viên chưa đọc. Nhân viên: tin của người dân chưa đọc. */
  soTinChuaDoc: number
}

export interface TinNhan {
  maTinNhan: string
  maCuocTroChuyen: string
  /** NGUOI_DUNG | AI | NHAN_VIEN */
  loaiNguoiGui: string
  tenNguoiGui: string | null
  noiDung: string
  daDoc: boolean
  thoiGianGui: string
}

export interface ChiTietCuocTroChuyen {
  thongTin: CuocTroChuyen
  tinNhan: TinNhan[]
}

export interface GuiTinNhanResponse {
  tinNhan: TinNhan
  /** null khi cuộc trò chuyện đã chuyển cho nhân viên */
  traLoi: TinNhan | null
  cuocTroChuyen: CuocTroChuyen
}

export interface CuocTroChuyenQuery extends BaseQuery {
  trangThai?: string
  cuaToi?: boolean
}

export interface TaiLieuAi {
  maTaiLieu: string
  tenTaiLieu: string
  loaiTaiLieu: string
  /** Đường dẫn tương đối, mở tại "/{duongDanFile}" */
  duongDanFile: string
  trangThai: boolean
  ngayTao: string
  tenNguoiTao: string
}

export interface TaiLieuAiQuery extends BaseQuery {
  loaiTaiLieu?: string
}

export interface TaoTaiLieuAiRequest {
  tenTaiLieu: string
  loaiTaiLieu: string
  file: File
}

/** Một đoạn tài liệu kho tri thức tìm được cho câu hỏi (RAG). */
export interface DoanTriThuc {
  nguon: string
  noiDung: string
  diem: number
}

export interface CauHinhAi {
  maCauHinh: string
  tenCauHinh: string
  moHinhAi: string
  promptHeThong: string
  nhietDo: number
  dangSuDung: boolean
  ngayCapNhat: string
  tenNguoiCapNhat: string
}

export interface LuuCauHinhAiRequest {
  tenCauHinh: string
  moHinhAi: string
  promptHeThong: string
  nhietDo: number
}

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
