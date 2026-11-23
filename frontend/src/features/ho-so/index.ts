// API công khai của feature: code ngoài feature chỉ import từ '@/features/ho-so'.
// Trang (pages/) không export ở đây, app/routes lazy-load theo đường dẫn.

export * from './components/so-tiem-table'
export * from './hooks/use-ho-so'
export * from './types/ho-so'
export { default as traCuuHoSoService } from './api/tra-cuu-ho-so-service'
