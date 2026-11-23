import { DeleteOutlined, EditOutlined, ImportOutlined, StopOutlined } from '@ant-design/icons'
import { keepPreviousData, useQuery } from '@tanstack/react-query'
import {
  Alert,
  App,
  Button,
  Card,
  Col,
  Flex,
  Input,
  Row,
  Segmented,
  Select,
  Space,
  Statistic,
  Table,
  Tag,
  Tooltip,
  type TableColumnsType,
} from 'antd'
import { useState } from 'react'
import { PageHeader } from '@/components/ui/page-header'
import { StatusTag } from '@/components/ui/status-tag'
import { CANH_BAO_KHO } from '@/features/danh-muc/constants'
import { NGUON_CAP } from '@/constants/status'
import { useCoSoQuanTri } from '@/features/danh-muc/hooks/use-danh-muc'
import { useVaccineOptions } from '@/features/danh-muc/hooks/use-vaccine'
import { BaoHuyModal } from '@/features/kho/pages/quan-tri-kho-vaccine/components/bao-huy-modal'
import { LoFormModal } from '@/features/kho/pages/quan-tri-kho-vaccine/components/lo-form-modal'
import { KHO_KEYS, useKhoMutations } from '@/features/kho/pages/quan-tri-kho-vaccine/hooks/use-kho-mutations'
import quanTriKhoService from '@/features/kho/api/quan-tri-kho-service'
import type { KhoVaccineQuery, LoVaccine } from '@/features/kho/types/kho-vaccine'
import { formatNgay } from '@/utils/format'

type ModalState = { open: false } | { open: true; lo: LoVaccine | null }
type CheDoLoc = 'tat-ca' | 'sap-het-han' | 'het-hang'

/** Màu nền dòng: hết hạn (đỏ), sắp hết hạn (cam), hết hàng (xám). */
const nenDong = (lo: LoVaccine) =>
  lo.daHetHan && lo.soLuongTon > 0
    ? '#fff1f0'
    : lo.sapHetHan && lo.soLuongTon > 0
      ? '#fff7e6'
      : lo.soLuongTon === 0
        ? '#fafafa'
        : undefined

export default function AdminKhoVaccinePage() {
  const { modal } = App.useApp()
  const [query, setQuery] = useState<KhoVaccineQuery>({ currentPage: 1, perPage: 10 })
  const [modalState, setModalState] = useState<ModalState>({ open: false })
  const [loBaoHuy, setLoBaoHuy] = useState<LoVaccine | null>(null)
  const coSo = useCoSoQuanTri()
  const vaccine = useVaccineOptions()
  const { remove } = useKhoMutations()

  const { data, isFetching } = useQuery({
    queryKey: [...KHO_KEYS.all, query],
    queryFn: async () => (await quanTriKhoService.getAll(query)).data,
    placeholderData: keepPreviousData,
  })
  const canhBao = useQuery({
    queryKey: KHO_KEYS.canhBao(query.maCoSo),
    queryFn: async () => (await quanTriKhoService.getCanhBao(query.maCoSo)).data,
  })

  const loc = (patch: Partial<KhoVaccineQuery>) => setQuery((q) => ({ ...q, ...patch, currentPage: 1 }))
  const cheDo: CheDoLoc = query.sapHetHan ? 'sap-het-han' : query.hetHang ? 'het-hang' : 'tat-ca'

  const xacNhanXoa = (lo: LoVaccine) =>
    modal.confirm({
      title: `Xóa lô ${lo.soLo}?`,
      content: 'Chỉ xóa được lô nhập nhầm, chưa xuất dùng hay báo hủy liều nào.',
      okText: 'Xóa',
      okButtonProps: { danger: true },
      onOk: () => remove.mutateAsync(lo.maLo),
    })

  const columns: TableColumnsType<LoVaccine> = [
    { title: 'Vaccine', dataIndex: 'tenVaccine' },
    { title: 'Số lô', dataIndex: 'soLo', width: 130 },
    { title: 'Quy cách', dataIndex: 'quyCach', width: 130, responsive: ['md'] },
    { title: 'Cơ sở', dataIndex: 'tenCoSo', responsive: ['lg'] },
    {
      title: 'Nguồn',
      dataIndex: 'nguonCap',
      width: 130,
      render: (v: string) => <StatusTag map={NGUON_CAP} value={v} />,
    },
    {
      title: 'Hạn sử dụng',
      dataIndex: 'hanSuDung',
      width: 160,
      render: (v: string, lo) => (
        <Space size={4}>
          {formatNgay(v)}
          {lo.daHetHan && <Tag color="red">Hết hạn</Tag>}
          {lo.sapHetHan && <Tag color="orange">Sắp hết hạn</Tag>}
        </Space>
      ),
    },
    { title: 'Ngày nhập', dataIndex: 'ngayNhap', width: 110, render: formatNgay, responsive: ['xl'] },
    {
      title: 'Tồn / Nhập (liều)',
      key: 'ton',
      width: 140,
      align: 'right',
      render: (_, lo) => (
        <span
          style={{
            color: lo.soLuongTon === 0 ? '#8c8c8c' : lo.soLuongTon <= CANH_BAO_KHO.tonThap ? '#d46b08' : undefined,
          }}
        >
          <b>{lo.soLuongTon}</b> / {lo.soLuongNhap}
        </span>
      ),
    },
    {
      title: 'Đã hủy',
      dataIndex: 'soLieuHuy',
      width: 90,
      align: 'right',
      render: (v: number, lo) =>
        v > 0 ? (
          <Tooltip title={<span style={{ whiteSpace: 'pre-line' }}>{lo.lyDoHuy ?? 'Không ghi lý do'}</span>}>
            <span style={{ color: '#cf1322', cursor: 'help', textDecoration: 'underline dotted' }}>{v}</span>
          </Tooltip>
        ) : (
          <span style={{ color: '#8c8c8c' }}>0</span>
        ),
    },
    {
      title: '',
      key: 'actions',
      width: 140,
      render: (_, lo) => (
        <Space size={0}>
          <Tooltip title="Sửa ngày">
            <Button type="text" icon={<EditOutlined />} onClick={() => setModalState({ open: true, lo })} />
          </Tooltip>
          <Tooltip title="Báo hủy liều">
            <Button
              type="text"
              icon={<StopOutlined />}
              disabled={lo.soLuongTon === 0}
              onClick={() => setLoBaoHuy(lo)}
            />
          </Tooltip>
          <Button
            type="text"
            danger
            icon={<DeleteOutlined />}
            disabled={lo.daDung || lo.soLuongTon !== lo.soLuongNhap}
            onClick={() => xacNhanXoa(lo)}
          />
        </Space>
      ),
    },
  ]

  const cb = canhBao.data

  return (
    <>
      <PageHeader
        title="Kho vaccine"
        description="Quản lý lô vaccine tại từng cơ sở; lô hạn gần nhất hiển thị trước."
        extra={
          <Button type="primary" icon={<ImportOutlined />} onClick={() => setModalState({ open: true, lo: null })}>
            Nhập lô
          </Button>
        }
      />
      <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
        <Col xs={12} md={6}>
          <Card size="small">
            <Statistic
              title={`Lô sắp hết hạn (≤ ${CANH_BAO_KHO.soNgaySapHetHan} ngày)`}
              value={cb?.soLoSapHetHan ?? 0}
              styles={{ content: { color: '#d46b08' } }}
            />
          </Card>
        </Col>
        <Col xs={12} md={6}>
          <Card size="small">
            <Statistic
              title="Lô hết hạn còn tồn"
              value={cb?.soLoDaHetHan ?? 0}
              styles={{ content: { color: '#cf1322' } }}
            />
          </Card>
        </Col>
        <Col xs={12} md={6}>
          <Card size="small">
            <Statistic title="Lô đã hết hàng" value={cb?.soLoHetHang ?? 0} />
          </Card>
        </Col>
        <Col xs={12} md={6}>
          <Card size="small">
            <Statistic
              title={`Vaccine tồn thấp (≤ ${CANH_BAO_KHO.tonThap} liều)`}
              value={cb?.dsTonThap.length ?? 0}
              styles={{ content: { color: '#d46b08' } }}
            />
          </Card>
        </Col>
      </Row>
      {!!cb?.dsTonThap.length && (
        <Alert
          type="warning"
          showIcon
          style={{ marginBottom: 16 }}
          title="Vaccine sắp hết trong kho"
          description={cb.dsTonThap
            .slice(0, 8)
            .map((t) => `${t.tenVaccine} – ${t.tenCoSo}: còn ${t.soLuongTon} liều`)
            .join('; ')}
        />
      )}
      <Flex wrap gap={12} style={{ marginBottom: 16 }}>
        <Input.Search
          allowClear
          placeholder="Số lô hoặc tên vaccine…"
          onSearch={(v) => loc({ filter: v.trim() })}
          style={{ width: 240 }}
        />
        <Select
          allowClear
          placeholder="Cơ sở"
          options={coSo.data?.map((c) => ({ value: c.maCoSo, label: c.tenCoSo }))}
          onChange={(v) => loc({ maCoSo: v })}
          style={{ width: 260 }}
        />
        <Select
          allowClear
          showSearch={{ optionFilterProp: 'label' }}
          placeholder="Vaccine"
          options={vaccine.data}
          onChange={(v) => loc({ maVaccine: v })}
          style={{ width: 260 }}
        />
        <Segmented<CheDoLoc>
          value={cheDo}
          onChange={(v) => loc({ sapHetHan: v === 'sap-het-han' || undefined, hetHang: v === 'het-hang' || undefined })}
          options={[
            { value: 'tat-ca', label: 'Tất cả' },
            { value: 'sap-het-han', label: 'Sắp hết hạn' },
            { value: 'het-hang', label: 'Hết hàng' },
          ]}
        />
      </Flex>
      <Table
        rowKey="maLo"
        columns={columns}
        dataSource={data?.data}
        loading={isFetching}
        onRow={(lo) => ({ style: { background: nenDong(lo) } })}
        pagination={{
          current: query.currentPage,
          pageSize: query.perPage,
          total: data?.totalCount,
          onChange: (currentPage, perPage) => setQuery((q) => ({ ...q, currentPage, perPage })),
        }}
      />
      <LoFormModal
        open={modalState.open}
        lo={modalState.open ? modalState.lo : null}
        onClose={() => setModalState({ open: false })}
      />
      <BaoHuyModal lo={loBaoHuy} onClose={() => setLoBaoHuy(null)} />
    </>
  )
}
