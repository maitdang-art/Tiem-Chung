import { Result } from 'antd'

/** Trang giữ chỗ cho chức năng chưa làm xong. */
export function UnderConstruction({ title }: { title: string }) {
  return <Result status="info" title={title} subTitle="Chức năng đang được xây dựng." />
}
