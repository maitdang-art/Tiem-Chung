/**
 * Logo hệ thống (vẽ trong public/favicon.svg – sửa logo chỉ sửa một file đó):
 * khiên ôm ống tiêm (tiêm chủng, bảo vệ) phía trên cầu Rồng phun lửa (Đà Nẵng).
 */
export function LogoMark({ size = 36 }: { size?: number }) {
  return <img src="/favicon.svg" width={size} height={size} alt="Tiêm chủng Đà Nẵng" style={{ display: 'block' }} />
}
