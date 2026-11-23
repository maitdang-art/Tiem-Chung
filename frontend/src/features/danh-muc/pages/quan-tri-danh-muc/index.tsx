import { Card, Tabs } from 'antd'
import { PageHeader } from '@/components/ui/page-header'
import { HangTab } from '@/features/danh-muc/pages/quan-tri-danh-muc/components/hang-tab'
import { NhomBenhTab } from '@/features/danh-muc/pages/quan-tri-danh-muc/components/nhom-benh-tab'

export default function AdminDanhMucPage() {
  return (
    <>
      <PageHeader
        title="Hãng sản xuất & nhóm bệnh"
        description="Danh mục dùng khi khai báo vaccine và làm bộ lọc tra cứu."
      />
      <Card>
        <Tabs
          items={[
            { key: 'nhom-benh', label: 'Nhóm bệnh', children: <NhomBenhTab /> },
            { key: 'hang', label: 'Hãng sản xuất', children: <HangTab /> },
          ]}
        />
      </Card>
    </>
  )
}
