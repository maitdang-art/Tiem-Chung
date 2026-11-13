import type { StatusMap } from '@/constants/status'

// Nhãn + màu và hằng riêng của quy trình tại cơ sở (khớp Domain/Constants/TaiCoSoConstants.cs).

export const LOAI_PHIEU: StatusMap = {
  DICH_VU: { label: 'Dịch vụ', color: 'blue' },
  TCMR: { label: 'TCMR', color: 'green' },
}

export const KET_LUAN_THEO_DOI: StatusMap = {
  BINH_THUONG: { label: 'Bình thường', color: 'green' },
  ON_DINH_SAU_XU_LY: { label: 'Ổn định sau xử trí', color: 'gold' },
  CHUYEN_VIEN: { label: 'Chuyển viện', color: 'red' },
}

/** Quyết định của bác sĩ cho từng mũi. */
export const QUYET_DINH_KHAM: StatusMap = {
  DUOC_CHI_DINH: { label: 'Chỉ định tiêm', color: 'blue' },
  TAM_HOAN: { label: 'Tạm hoãn', color: 'orange' },
  CHONG_CHI_DINH: { label: 'Chống chỉ định', color: 'red' },
}

/** Thời gian theo dõi tối thiểu sau tiêm (Nghị định 104/2016/NĐ-CP). */
export const SO_PHUT_THEO_DOI = 30

/** Thân nhiệt từ mức này trở lên là sốt – mặc định tạm hoãn tiêm. */
export const NHIET_DO_SOT = 37.5

export const THUE_SUAT_MAC_DINH = 5

/** Phiếu dịch vụ còn thu tiền tại quầy được. */
/** Thu tiền tại quầy chỉ khi khách đã check-in (bước 3). */
export const PHIEU_DUOC_THU_TIEN = ['CHO_KHAM', 'CHO_TIEM']

/** Chu kỳ tự làm mới hàng chờ (ms). */
export const HANG_CHO_REFETCH_MS = 15_000
