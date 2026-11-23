import {
  AppstoreOutlined,
  BankOutlined,
  CalendarOutlined,
  CommentOutlined,
  DashboardOutlined,
  ExperimentOutlined,
  FileSearchOutlined,
  FileTextOutlined,
  InboxOutlined,
  MedicineBoxOutlined,
  NotificationOutlined,
  ProfileOutlined,
  RobotOutlined,
  ScheduleOutlined,
  SolutionOutlined,
  TeamOutlined,
} from '@ant-design/icons'
import type { ReactNode } from 'react'
import { VAI_TRO, type VaiTro } from '@/constants/roles'
import { PATHS } from '@/app/routes/paths'

export interface MenuItem {
  path: string
  label: string
  icon: ReactNode
  roles: VaiTro[]
}

const { LE_TAN_THU_NGAN, BAC_SI, DIEU_DUONG, QUAN_TRI_VIEN } = VAI_TRO

/** Menu bên trái của khu vực nhân viên + quản trị, lọc theo vai trò. */
export const DASHBOARD_MENU: MenuItem[] = [
  { path: PATHS.NV_TIEP_NHAN, label: 'Tiếp nhận & thu ngân', icon: <SolutionOutlined />, roles: [LE_TAN_THU_NGAN] },
  { path: PATHS.NV_KHAM_SANG_LOC, label: 'Khám sàng lọc', icon: <MedicineBoxOutlined />, roles: [BAC_SI] },
  { path: PATHS.NV_TIEM_CHUNG, label: 'Tiêm & theo dõi', icon: <ExperimentOutlined />, roles: [DIEU_DUONG] },
  {
    path: PATHS.NV_MOI_TIEM,
    label: 'Mời tiêm TCMR',
    icon: <NotificationOutlined />,
    roles: [LE_TAN_THU_NGAN, QUAN_TRI_VIEN],
  },
  {
    path: PATHS.NV_TRA_CUU,
    label: 'Tra cứu hồ sơ',
    icon: <FileSearchOutlined />,
    roles: [LE_TAN_THU_NGAN, BAC_SI, DIEU_DUONG],
  },
  {
    path: PATHS.NV_TU_VAN,
    label: 'Tư vấn trực tuyến',
    icon: <CommentOutlined />,
    roles: [LE_TAN_THU_NGAN, QUAN_TRI_VIEN],
  },

  { path: PATHS.QUAN_TRI, label: 'Thống kê', icon: <DashboardOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_PHIEU, label: 'Phiếu đăng ký', icon: <ProfileOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_VACCINE, label: 'Vaccine', icon: <MedicineBoxOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_DANH_MUC, label: 'Hãng & nhóm bệnh', icon: <AppstoreOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_KHO, label: 'Kho vaccine', icon: <InboxOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_CO_SO, label: 'Cơ sở y tế', icon: <BankOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_KHUNG_GIO, label: 'Khung giờ tiêm', icon: <ScheduleOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_CHUONG_TRINH, label: 'Lịch TCMR', icon: <FileTextOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_DOT_TIEM, label: 'Đợt tiêm TCMR', icon: <CalendarOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_TAI_KHOAN, label: 'Tài khoản', icon: <TeamOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_TAI_LIEU_AI, label: 'Tài liệu AI', icon: <FileTextOutlined />, roles: [QUAN_TRI_VIEN] },
  { path: PATHS.QT_CAU_HINH_AI, label: 'Cấu hình AI', icon: <RobotOutlined />, roles: [QUAN_TRI_VIEN] },
]

/** Trang đầu tiên của mỗi vai trò sau khi đăng nhập. */
export function trangChuTheoVaiTro(vaiTro: VaiTro): string {
  if (vaiTro === VAI_TRO.NGUOI_DAN) return PATHS.HOME
  if (vaiTro === VAI_TRO.QUAN_TRI_VIEN) return PATHS.QUAN_TRI
  return DASHBOARD_MENU.find((m) => m.roles.includes(vaiTro))?.path ?? PATHS.HOME
}
