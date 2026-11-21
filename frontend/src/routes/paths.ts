/** Toàn bộ đường dẫn của ứng dụng – dùng hằng này thay vì gõ chuỗi. */
export const PATHS = {
  // Công khai / người dân
  HOME: '/',
  VACCINE: '/vaccine',
  VACCINE_CHI_TIET: '/vaccine/:id',
  DOT_TIEM: '/dot-tiem',
  TU_VAN: '/tu-van',
  DANG_NHAP: '/dang-nhap',
  DANG_KY: '/dang-ky',
  XAC_THUC_OTP: '/xac-thuc-otp',
  QUEN_MAT_KHAU: '/quen-mat-khau',
  TAI_KHOAN: '/tai-khoan',
  HO_SO: '/ho-so',
  HO_SO_CHI_TIET: '/ho-so/:id',
  GIO_TIEM: '/gio-tiem',
  DAT_LICH: '/dat-lich',
  PHIEU_CUA_TOI: '/phieu-cua-toi',
  PHIEU_CHI_TIET: '/phieu-cua-toi/:id',
  KET_QUA_THANH_TOAN: '/thanh-toan/ket-qua',
  THONG_BAO: '/thong-bao',

  // Nhân viên
  NHAN_VIEN: '/nhan-vien',
  NV_TIEP_NHAN: '/nhan-vien/tiep-nhan',
  NV_KHAM_SANG_LOC: '/nhan-vien/kham-sang-loc',
  NV_TIEM_CHUNG: '/nhan-vien/tiem-chung',
  NV_TRA_CUU: '/nhan-vien/tra-cuu-ho-so',
  NV_TU_VAN: '/nhan-vien/tu-van',
  NV_MOI_TIEM: '/nhan-vien/moi-tiem',

  // Quản trị
  QUAN_TRI: '/quan-tri',
  QT_PHIEU: '/quan-tri/phieu-dang-ky',
  QT_VACCINE: '/quan-tri/vaccine',
  QT_DANH_MUC: '/quan-tri/danh-muc',
  QT_CO_SO: '/quan-tri/co-so',
  QT_KHUNG_GIO: '/quan-tri/khung-gio',
  QT_KHO: '/quan-tri/kho-vaccine',
  QT_TAI_KHOAN: '/quan-tri/tai-khoan',
  QT_CHUONG_TRINH: '/quan-tri/chuong-trinh-tcmr',
  QT_DOT_TIEM: '/quan-tri/dot-tiem',
  QT_TAI_LIEU_AI: '/quan-tri/tai-lieu-ai',
  QT_CAU_HINH_AI: '/quan-tri/cau-hinh-ai',
} as const

/** Thay :id trong đường dẫn: toPath(PATHS.HO_SO_CHI_TIET, { id }) */
export const toPath = (path: string, params: Record<string, string>) =>
  Object.entries(params).reduce((p, [k, v]) => p.replace(`:${k}`, encodeURIComponent(v)), path)
