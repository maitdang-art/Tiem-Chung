import { createBrowserRouter, Navigate } from 'react-router'
import { NHAN_VIEN, VAI_TRO } from '@/constants/roles'
import { DashboardLayout } from '@/layouts/dashboard-layout'
import { PublicLayout } from '@/layouts/public-layout'
import { PATHS } from '@/routes/paths'
import { guard, page } from '@/routes/lazy-page'

const { NGUOI_DAN, LE_TAN_THU_NGAN, BAC_SI, DIEU_DUONG, QUAN_TRI_VIEN } = VAI_TRO

export const router = createBrowserRouter([
  {
    element: <PublicLayout />,
    children: [
      { path: PATHS.HOME, element: page(() => import('@/pages/home')) },
      { path: PATHS.VACCINE, element: page(() => import('@/pages/vaccine')) },
      { path: PATHS.VACCINE_CHI_TIET, element: page(() => import('@/pages/vaccine-detail')) },
      { path: PATHS.DOT_TIEM, element: page(() => import('@/pages/dot-tiem')) },
      { path: PATHS.TU_VAN, element: page(() => import('@/pages/tu-van')) },
      { path: PATHS.DANG_NHAP, element: page(() => import('@/pages/auth/login')) },
      { path: PATHS.DANG_KY, element: page(() => import('@/pages/auth/register')) },
      { path: PATHS.XAC_THUC_OTP, element: page(() => import('@/pages/auth/verify-otp')) },
      { path: PATHS.QUEN_MAT_KHAU, element: page(() => import('@/pages/auth/forgot-password')) },
      { path: PATHS.TAI_KHOAN, element: guard(page(() => import('@/pages/tai-khoan'))) },
      { path: PATHS.THONG_BAO, element: guard(page(() => import('@/pages/thong-bao'))) },
      {
        path: PATHS.HO_SO,
        element: guard(
          page(() => import('@/pages/ho-so')),
          [NGUOI_DAN],
        ),
      },
      {
        path: PATHS.HO_SO_CHI_TIET,
        element: guard(
          page(() => import('@/pages/ho-so-detail')),
          [NGUOI_DAN],
        ),
      },
      {
        path: PATHS.GIO_TIEM,
        element: guard(
          page(() => import('@/pages/gio-tiem')),
          [NGUOI_DAN],
        ),
      },
      {
        path: PATHS.DAT_LICH,
        element: guard(
          page(() => import('@/pages/dat-lich')),
          [NGUOI_DAN],
        ),
      },
      {
        path: PATHS.PHIEU_CUA_TOI,
        element: guard(
          page(() => import('@/pages/phieu-cua-toi')),
          [NGUOI_DAN],
        ),
      },
      {
        path: PATHS.PHIEU_CHI_TIET,
        element: guard(
          page(() => import('@/pages/phieu-chi-tiet')),
          [NGUOI_DAN],
        ),
      },
      { path: PATHS.KET_QUA_THANH_TOAN, element: page(() => import('@/pages/ket-qua-thanh-toan')) },
      { path: '*', element: page(() => import('@/pages/not-found')) },
    ],
  },
  {
    element: guard(<DashboardLayout />, [...NHAN_VIEN, QUAN_TRI_VIEN]),
    children: [
      { path: PATHS.NHAN_VIEN, element: <Navigate to={PATHS.NV_TRA_CUU} replace /> },
      {
        path: PATHS.NV_TIEP_NHAN,
        element: guard(
          page(() => import('@/pages/staff/tiep-nhan')),
          [LE_TAN_THU_NGAN],
        ),
      },
      {
        path: PATHS.NV_KHAM_SANG_LOC,
        element: guard(
          page(() => import('@/pages/staff/kham-sang-loc')),
          [BAC_SI],
        ),
      },
      {
        path: PATHS.NV_TIEM_CHUNG,
        element: guard(
          page(() => import('@/pages/staff/tiem-chung')),
          [DIEU_DUONG],
        ),
      },
      {
        path: PATHS.NV_TRA_CUU,
        element: guard(
          page(() => import('@/pages/staff/tra-cuu-ho-so')),
          NHAN_VIEN,
        ),
      },
      {
        path: PATHS.NV_MOI_TIEM,
        element: guard(
          page(() => import('@/pages/staff/moi-tiem')),
          [LE_TAN_THU_NGAN, QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.NV_TU_VAN,
        element: guard(
          page(() => import('@/pages/staff/tu-van')),
          [LE_TAN_THU_NGAN, QUAN_TRI_VIEN],
        ),
      },

      {
        path: PATHS.QUAN_TRI,
        element: guard(
          page(() => import('@/pages/admin/dashboard')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_PHIEU,
        element: guard(
          page(() => import('@/pages/admin/phieu')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_VACCINE,
        element: guard(
          page(() => import('@/pages/admin/vaccine')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_DANH_MUC,
        element: guard(
          page(() => import('@/pages/admin/danh-muc')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_CO_SO,
        element: guard(
          page(() => import('@/pages/admin/co-so')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_KHUNG_GIO,
        element: guard(
          page(() => import('@/pages/admin/khung-gio')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_KHO,
        element: guard(
          page(() => import('@/pages/admin/kho-vaccine')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_TAI_KHOAN,
        element: guard(
          page(() => import('@/pages/admin/tai-khoan')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_CHUONG_TRINH,
        element: guard(
          page(() => import('@/pages/admin/chuong-trinh-tcmr')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_DOT_TIEM,
        element: guard(
          page(() => import('@/pages/admin/dot-tiem')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_TAI_LIEU_AI,
        element: guard(
          page(() => import('@/pages/admin/tai-lieu-ai')),
          [QUAN_TRI_VIEN],
        ),
      },
      {
        path: PATHS.QT_CAU_HINH_AI,
        element: guard(
          page(() => import('@/pages/admin/cau-hinh-ai')),
          [QUAN_TRI_VIEN],
        ),
      },
    ],
  },
])
