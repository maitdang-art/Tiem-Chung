import { CalendarOutlined, ClockCircleOutlined, EnvironmentOutlined, TeamOutlined } from '@ant-design/icons'
import { Button, Card, Divider, Flex, Tag, Typography } from 'antd'
import { useState } from 'react'
import { StatusTag } from '@/components/commons/status-tag'
import { TRANG_THAI_DOT } from '@/constants/status'
import { HoSoTrongDotPanel } from '@/pages/dot-tiem/components/ho-so-trong-dot-panel'
import type { DotTiem } from '@/types/tcmr'
import { formatDoTuoi, formatGio, formatNgay } from '@/utils/format'

interface Props {
  dot: DotTiem
  /** Người dân đã đăng nhập: hiện nút xem hồ sơ & đăng ký. */
  choPhepDangKy: boolean
}

export function DotCard({ dot, choPhepDangKy }: Props) {
  const [moRong, setMoRong] = useState(false)
  const hetCho = dot.conLai === 0

  return (
    <Card
      title={dot.tenDot}
      extra={<StatusTag map={TRANG_THAI_DOT} value={dot.trangThai} />}
      actions={
        choPhepDangKy
          ? [
              <Button key="dang-ky" type="link" onClick={() => setMoRong((v) => !v)}>
                {moRong ? 'Thu gọn' : 'Đăng ký / xem đăng ký của gia đình'}
              </Button>,
            ]
          : undefined
      }
    >
      <Flex vertical gap={8}>
        <span>
          <EnvironmentOutlined /> <strong>{dot.tenCoSo}</strong> – {dot.diaChiCoSo}
        </span>
        <span>
          <CalendarOutlined /> {formatNgay(dot.ngayBatDau)}
          {dot.ngayKetThuc !== dot.ngayBatDau && ` – ${formatNgay(dot.ngayKetThuc)}`}
          {'  '}
          <ClockCircleOutlined /> {formatGio(dot.gioBatDau)} – {formatGio(dot.gioKetThuc)}
        </span>
        <span>
          <TeamOutlined /> Độ tuổi: {formatDoTuoi(dot.doTuoiTuThang, dot.doTuoiDenThang)} · Còn{' '}
          <Typography.Text strong type={hetCho ? 'danger' : 'success'}>
            {dot.conLai}/{dot.soLuongToiDa}
          </Typography.Text>{' '}
          chỗ
        </span>
        <Flex wrap gap={4}>
          {dot.vaccine.map((v) => (
            <Tag key={v.maVaccine} color="green">
              {v.tenVaccine}
            </Tag>
          ))}
        </Flex>
      </Flex>
      {moRong && (
        <>
          <Divider style={{ margin: '16px 0 0' }} />
          <HoSoTrongDotPanel maDot={dot.maDot} />
        </>
      )}
    </Card>
  )
}
