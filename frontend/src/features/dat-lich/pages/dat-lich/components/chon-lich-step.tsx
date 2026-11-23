import { Alert, Button, DatePicker, Descriptions, Empty, Flex, Radio, Select, Spin, Typography } from 'antd'
import dayjs from 'dayjs'
import { useState } from 'react'
import { useCoSoDatLich, useKhungGio, type LichDaChon } from '@/features/dat-lich/pages/dat-lich/hooks/use-dat-lich'
import { formatGio, formatNgay, toDateOnly } from '@/utils/format'

interface Props {
  /** YYYY-MM-DD – ngày hẹn sớm nhất (hôm nay hoặc ngày Rule Engine cho phép muộn nhất trong các vaccine đã chọn). */
  ngayToiThieu: string
  lich?: LichDaChon
  onChon: (lich: LichDaChon) => void
  onQuayLai: () => void
}

/** Bước 2: chọn cơ sở, ngày và khung giờ còn chỗ. */
export function ChonLichStep({ ngayToiThieu, lich, onChon, onQuayLai }: Props) {
  const coSo = useCoSoDatLich()
  const [maCoSo, setMaCoSo] = useState(lich?.coSo.maCoSo)
  const [ngay, setNgay] = useState(lich?.khungGio.ngay)
  const [maKhungGio, setMaKhungGio] = useState(lich?.khungGio.maKhungGio)
  const khungGio = useKhungGio(maCoSo, ngayToiThieu)

  const coSoDaChon = coSo.data?.find((c) => c.maCoSo === maCoSo)
  const ngayConCho = new Set(khungGio.data?.filter((k) => k.conLai > 0).map((k) => k.ngay))
  const trongNgay = khungGio.data?.filter((k) => k.ngay === ngay) ?? []
  const khungGioDaChon = trongNgay.find((k) => k.maKhungGio === maKhungGio && k.conLai > 0)
  const homNay = toDateOnly(dayjs())

  return (
    <Flex vertical gap={16}>
      {ngayToiThieu > homNay && (
        <Alert
          type="info"
          showIcon
          title={`Theo độ tuổi và khoảng cách mũi, các vaccine đã chọn tiêm được từ ngày ${formatNgay(ngayToiThieu)}.`}
        />
      )}
      <Spin spinning={coSo.isLoading}>
        <Typography.Text strong>Cơ sở tiêm chủng</Typography.Text>
        <Select
          value={maCoSo}
          placeholder="Chọn cơ sở"
          style={{ width: '100%', marginTop: 8 }}
          onChange={(v) => {
            setMaCoSo(v)
            setNgay(undefined)
            setMaKhungGio(undefined)
          }}
          options={coSo.data?.map((c) => ({ value: c.maCoSo, label: `${c.tenCoSo} – ${c.tenPhuongXa}` }))}
          notFoundContent={<Empty description="Hiện chưa có cơ sở nào còn lịch trống" />}
        />
        {coSoDaChon && (
          <Descriptions
            size="small"
            column={{ xs: 1, md: 3 }}
            style={{ marginTop: 8 }}
            items={[
              { label: 'Địa chỉ', children: coSoDaChon.diaChi },
              { label: 'Giờ làm việc', children: coSoDaChon.gioLamViec ?? '—' },
              { label: 'Điện thoại', children: coSoDaChon.soDienThoai ?? '—' },
            ]}
          />
        )}
      </Spin>

      {maCoSo && (
        <Spin spinning={khungGio.isLoading}>
          <Flex vertical gap={12}>
            <Flex gap={8} align="center" wrap>
              <Typography.Text strong>Ngày tiêm</Typography.Text>
              <DatePicker
                format="DD/MM/YYYY"
                value={ngay ? dayjs(ngay) : null}
                disabledDate={(d) => !ngayConCho.has(toDateOnly(d))}
                onChange={(d) => {
                  setNgay(d ? toDateOnly(d) : undefined)
                  setMaKhungGio(undefined)
                }}
                placeholder="Chọn ngày còn chỗ"
              />
              {khungGio.data && ngayConCho.size === 0 && (
                <Typography.Text type="warning">
                  Cơ sở không còn chỗ trong thời gian tới, vui lòng chọn cơ sở khác.
                </Typography.Text>
              )}
            </Flex>
            {ngay && (
              <Radio.Group
                optionType="button"
                value={maKhungGio}
                onChange={(e) => setMaKhungGio(e.target.value as string)}
                options={trongNgay.map((k) => ({
                  value: k.maKhungGio,
                  disabled: k.conLai === 0,
                  label: `${formatGio(k.gioBatDau)}–${formatGio(k.gioKetThuc)} · ${k.conLai === 0 ? 'hết chỗ' : `còn ${k.conLai}`}`,
                }))}
              />
            )}
          </Flex>
        </Spin>
      )}

      <Flex justify="space-between">
        <Button onClick={onQuayLai}>Quay lại</Button>
        <Button
          type="primary"
          disabled={!coSoDaChon || !khungGioDaChon}
          onClick={() => coSoDaChon && khungGioDaChon && onChon({ coSo: coSoDaChon, khungGio: khungGioDaChon })}
        >
          Tiếp tục
        </Button>
      </Flex>
    </Flex>
  )
}
