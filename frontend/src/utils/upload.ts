/** Đường dẫn file tải lên lưu trong CSDL ("uploads/vaccine/a.png") -> URL hiển thị (proxy /uploads). */
export const toUploadUrl = (path: string | null | undefined) => (path ? `/${path.replace(/^\/+/, '')}` : undefined)
