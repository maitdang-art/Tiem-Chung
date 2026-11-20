/**
 * Logo hệ thống: khiên (bảo vệ, miễn dịch) ôm giọt vaccine mang dấu cộng y tế,
 * dải sóng phía dưới gợi biển Đà Nẵng. Cùng hình với public/favicon.svg.
 */
export function LogoMark({ size = 36 }: { size?: number }) {
  return (
    <svg width={size} height={size} viewBox="0 0 48 48" role="img" aria-label="Tiêm chủng Đà Nẵng">
      <defs>
        <linearGradient id="logo-nen" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0" stopColor="#0a4d5a" />
          <stop offset="1" stopColor="#2aa3b3" />
        </linearGradient>
        <linearGradient id="logo-giot" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor="#2aa3b3" />
          <stop offset="1" stopColor="#0f6b7a" />
        </linearGradient>
      </defs>
      <rect width="48" height="48" rx="13" fill="url(#logo-nen)" />
      <path d="M4 40.5c5-3 10-3 15 0s10 3 15 0 7-2.4 10-1.2V48H4z" fill="#ffffff" opacity="0.14" />
      <path d="M24 7.5 37.5 12.6v10.2c0 8.6-5.7 14.8-13.5 17.7-7.8-2.9-13.5-9.1-13.5-17.7V12.6z" fill="#ffffff" />
      <path d="M24 14.2c-3.4 4.1-6.4 8.3-6.4 11.6a6.4 6.4 0 0 0 12.8 0c0-3.3-3-7.5-6.4-11.6z" fill="url(#logo-giot)" />
      <rect x="22.9" y="22.4" width="2.2" height="7.4" rx="1.1" fill="#ffffff" />
      <rect x="20.3" y="25" width="7.4" height="2.2" rx="1.1" fill="#ffffff" />
    </svg>
  )
}
