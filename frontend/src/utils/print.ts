/** Kiểu in chung cho giấy tờ (hóa đơn, giấy xác nhận tiêm chủng): giống văn bản hành chính. */
export const KIEU_IN_GIAY_TO = `
  body { font-family: 'Times New Roman', serif; padding: 24px; color: #000; }
  h2 { text-align: center; margin: 0 0 4px; }
  .giua { text-align: center; }
  table { width: 100%; border-collapse: collapse; margin: 12px 0; }
  th, td { border: 1px solid #000; padding: 6px; }
  .so { text-align: right; }
  .ky { display: flex; justify-content: space-between; margin-top: 32px; text-align: center; }
`

/** Mở cửa sổ mới chỉ chứa nội dung cần in rồi gọi lệnh in của trình duyệt. */
export function inNoiDung(noiDung: HTMLElement | null, tieuDe: string, kieu = KIEU_IN_GIAY_TO) {
  const w = window.open('', '_blank', 'width=820,height=900')
  if (!noiDung || !w) return
  w.document.title = tieuDe
  const style = w.document.createElement('style')
  style.textContent = kieu
  w.document.head.appendChild(style)
  w.document.body.innerHTML = noiDung.innerHTML
  w.focus()
  w.print()
}
