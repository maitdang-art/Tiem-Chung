// API công khai của feature: code ngoài feature chỉ import từ '@/features/danh-muc'.
// Trang (pages/) không export ở đây, app/routes lazy-load theo đường dẫn.

export * from './components/phuong-xa-select'
export * from './constants'
export * from './hooks/use-danh-muc'
export * from './hooks/use-phuong-xa'
export * from './hooks/use-vaccine'
export * from './types/phuong-xa'
export * from './types/vaccine'
export { default as vaccineService } from './api/vaccine-service'
