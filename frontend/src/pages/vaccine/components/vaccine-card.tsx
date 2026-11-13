import { MedicineBoxOutlined } from '@ant-design/icons'
import { Card, Flex, Tag, Typography } from 'antd'
import { Link } from 'react-router'
import { StatusTag } from '@/components/commons/status-tag'
import { QuanTamButton } from '@/components/vaccine/quan-tam-button'
import { ThemVaoGioButton } from '@/components/vaccine/them-vao-gio-button'
import { LOAI_CHUONG_TRINH } from '@/constants/status'
import { PATHS, toPath } from '@/routes/paths'
import type { VaccineTomTat } from '@/types/vaccine'
import { formatDoTuoi, formatTien } from '@/utils/format'
import { toUploadUrl } from '@/utils/upload'

/** Ảnh vaccine hoặc biểu tượng thay thế khi chưa có ảnh. */
export function VaccineImage({ hinhAnh, height = 160 }: { hinhAnh: string | null; height?: number }) {
  if (hinhAnh)
    return <img src={toUploadUrl(hinhAnh)} alt="" style={{ height, width: '100%', objectFit: 'contain', background: '#fafafa' }} />
  return (
    <Flex align="center" justify="center" style={{ height, background: 'var(--tc-color-primary-bg)', color: 'var(--tc-color-primary)', fontSize: 48 }}>
      <MedicineBoxOutlined />
    </Flex>
  )
}

export function VaccineCard({ vaccine: v }: { vaccine: VaccineTomTat }) {
  const link = toPath(PATHS.VACCINE_CHI_TIET, { id: v.maVaccine })

  return (
    <Card
      hoverable
      // Thẻ cao bằng nhau trong một hàng: thân thẻ giãn hết chiều cao, giá + nút luôn nằm sát đáy
      style={{ height: '100%', display: 'flex', flexDirection: 'column' }}
      styles={{ body: { display: 'flex', flexDirection: 'column', gap: 8, flex: 1 } }}
      cover={
        <Link to={link}>
          <VaccineImage hinhAnh={v.hinhAnh} />
        </Link>
      }
    >
      <Flex justify="space-between" align="flex-start" gap={8}>
        <Link to={link}>
          <Typography.Title level={5} ellipsis={{ rows: 2, tooltip: v.tenVaccine }} style={{ margin: 0, minHeight: 48 }}>
            {v.tenVaccine}
          </Typography.Title>
        </Link>
        <QuanTamButton maVaccine={v.maVaccine} />
      </Flex>
      <Typography.Text type="secondary">{v.tenHang}</Typography.Text>
      <Flex wrap gap={4} style={{ minHeight: 52, alignContent: 'flex-start' }}>
        <StatusTag map={LOAI_CHUONG_TRINH} value={v.loaiChuongTrinh} />
        {v.dsNhomBenh.map((n) => (
          <Tag key={n.maNhomBenh}>{n.tenNhomBenh}</Tag>
        ))}
      </Flex>
      <Typography.Text>
        {formatDoTuoi(v.doTuoiTu, v.doTuoiDen)} · {v.soMui} mũi
      </Typography.Text>
      <Flex vertical gap={8} style={{ marginTop: 'auto' }}>
        <Typography.Text strong style={{ fontSize: 16, color: '#cf1322' }}>
          {formatTien(v.gia)}
        </Typography.Text>
        <ThemVaoGioButton maVaccine={v.maVaccine} tenVaccine={v.tenVaccine} block />
      </Flex>
    </Card>
  )
}
