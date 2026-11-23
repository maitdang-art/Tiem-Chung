import { Col, Empty, Flex, Input, Pagination, Row, Select, Spin } from 'antd'
import { useSearchParams } from 'react-router'
import { PageHeader } from '@/components/ui/page-header'
import { MOC_TUOI } from '@/features/danh-muc/constants'
import { LOAI_CHUONG_TRINH, toOptions } from '@/constants/status'
import { useNhomBenh } from '@/features/danh-muc/hooks/use-danh-muc'
import { useVaccineSearch } from '@/features/danh-muc/hooks/use-vaccine'
import { VaccineCard } from '@/features/danh-muc/pages/vaccine/components/vaccine-card'
import type { VaccineQuery } from '@/features/danh-muc/types/vaccine'

const PER_PAGE = 12

/** Bộ lọc lưu trên URL để giữ nguyên khi quay lại từ trang chi tiết. */
function useBoLoc() {
  const [params, setParams] = useSearchParams()
  const tuoi = params.get('tuoiThang')
  const query: VaccineQuery = {
    filter: params.get('filter') ?? undefined,
    maNhomBenh: params.get('maNhomBenh') ?? undefined,
    loaiChuongTrinh: params.get('loaiChuongTrinh') ?? undefined,
    tuoiThang: tuoi ? Number(tuoi) : undefined,
    currentPage: Number(params.get('trang') ?? 1),
    perPage: PER_PAGE,
  }

  const set = (key: string, value: string | number | undefined) =>
    setParams((p) => {
      if (value === undefined || value === '') p.delete(key)
      else p.set(key, String(value))
      if (key !== 'trang') p.delete('trang')
      return p
    })

  return { query, set }
}

export default function VaccineListPage() {
  const { query, set } = useBoLoc()
  const { data, isFetching } = useVaccineSearch(query)
  const nhomBenh = useNhomBenh()

  return (
    <>
      <PageHeader
        title="Danh mục vaccine"
        description="Tra cứu vaccine theo bệnh phòng ngừa, độ tuổi và chương trình tiêm; xem phác đồ và giá tiêm dịch vụ."
      />
      <Flex wrap gap={12} style={{ marginBottom: 20 }}>
        <Input.Search
          allowClear
          placeholder="Tên vaccine hoặc tên bệnh…"
          defaultValue={query.filter}
          onSearch={(v) => set('filter', v.trim())}
          style={{ width: 280 }}
        />
        <Select
          allowClear
          showSearch={{ optionFilterProp: 'label' }}
          placeholder="Bệnh phòng ngừa"
          value={query.maNhomBenh}
          onChange={(v) => set('maNhomBenh', v)}
          loading={nhomBenh.isLoading}
          options={nhomBenh.data?.map((n) => ({ value: n.maNhomBenh, label: n.tenNhomBenh }))}
          style={{ width: 220 }}
        />
        <Select
          allowClear
          placeholder="Chương trình"
          value={query.loaiChuongTrinh}
          onChange={(v) => set('loaiChuongTrinh', v)}
          options={toOptions(LOAI_CHUONG_TRINH)}
          style={{ width: 200 }}
        />
        <Select
          allowClear
          placeholder="Độ tuổi người tiêm"
          value={query.tuoiThang}
          onChange={(v) => set('tuoiThang', v)}
          options={MOC_TUOI}
          style={{ width: 200 }}
        />
      </Flex>
      <Spin spinning={isFetching}>
        {data?.data.length === 0 && <Empty description="Không tìm thấy vaccine phù hợp" />}
        <Row gutter={[16, 16]}>
          {data?.data.map((v) => (
            <Col key={v.maVaccine} xs={24} sm={12} lg={8} xl={6}>
              <VaccineCard vaccine={v} />
            </Col>
          ))}
        </Row>
        {data && data.totalCount > PER_PAGE && (
          <Flex justify="center" style={{ marginTop: 24 }}>
            <Pagination
              current={query.currentPage}
              pageSize={PER_PAGE}
              total={data.totalCount}
              onChange={(p) => set('trang', p)}
              showSizeChanger={false}
            />
          </Flex>
        )}
      </Spin>
    </>
  )
}
