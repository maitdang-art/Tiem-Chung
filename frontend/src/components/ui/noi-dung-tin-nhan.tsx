import { Typography } from 'antd'
import type { ReactNode } from 'react'

/** **đậm** -> <strong> */
function inDam(dong: string): ReactNode[] {
  return dong
    .split(/(\*\*[^*]+\*\*)/g)
    .map((phan, i) =>
      phan.startsWith('**') && phan.endsWith('**') && phan.length > 4 ? (
        <strong key={i}>{phan.slice(2, -2)}</strong>
      ) : (
        phan
      ),
    )
}

/**
 * Hiển thị nội dung tin nhắn dạng "markdown đơn giản": xuống dòng, gạch đầu dòng (- hoặc •), **in đậm**, tiêu đề #.
 * Không render HTML từ nội dung nên an toàn với dữ liệu người dùng/AI.
 */
export function NoiDungTinNhan({ text }: { text: string }) {
  const khoi: ReactNode[] = []
  let danhSach: string[] = []

  const dongDanhSach = () => {
    if (danhSach.length === 0) return
    khoi.push(
      <ul key={`ul-${khoi.length}`} style={{ margin: '2px 0', paddingInlineStart: 20 }}>
        {danhSach.map((d, i) => (
          <li key={i}>{inDam(d)}</li>
        ))}
      </ul>,
    )
    danhSach = []
  }

  text.split('\n').forEach((dongGoc) => {
    const dong = dongGoc.trimEnd()
    const gach = /^\s*[-•*]\s+(.*)$/.exec(dong)
    if (gach) {
      danhSach.push(gach[1])
      return
    }
    dongDanhSach()
    if (dong.trim() === '') return
    const tieuDe = /^#{1,6}\s+(.*)$/.exec(dong)
    khoi.push(
      <Typography.Paragraph key={`p-${khoi.length}`} strong={!!tieuDe} style={{ margin: '2px 0', color: 'inherit' }}>
        {inDam(tieuDe ? tieuDe[1] : dong)}
      </Typography.Paragraph>,
    )
  })
  dongDanhSach()

  return <div style={{ wordBreak: 'break-word' }}>{khoi}</div>
}
