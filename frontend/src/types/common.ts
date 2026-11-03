/** Khung phản hồi chung của backend (ApiResponse<T>). */
export interface ApiRes<T> {
  statusCode: number
  success: boolean
  message: string
  data: T
}

/** BasePaginationResponse<T> */
export interface PaginationResponse<T> {
  pageNumber: number
  pageSize: number
  totalCount: number
  totalPages: number
  data: T[]
}

/** BaseQuery – tham số phân trang + tìm kiếm. */
export interface BaseQuery {
  currentPage?: number
  perPage?: number
  filter?: string
}

/** Lỗi đã chuẩn hóa từ ApiErrorResponse. */
export class ApiError extends Error {
  readonly statusCode: number
  readonly errors?: Record<string, string[]>

  constructor(message: string, statusCode: number, errors?: Record<string, string[]>) {
    super(message)
    this.name = 'ApiError'
    this.statusCode = statusCode
    this.errors = errors
  }
}
