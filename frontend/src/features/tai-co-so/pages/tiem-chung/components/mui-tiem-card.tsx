import { Button, Card, Flex, Popconfirm, Select, Typography } from 'antd'
import { useState } from 'react'
import { StatusTag } from '@/components/ui/status-tag'
import { DUONG_DUNG, TRANG_THAI_CHI_TIET, VI_TRI_TIEM, toOptions } from '@/constants/status'
import { useTiemChungMutations } from '@/features/tai-co-so/pages/tiem-chung/hooks/use-tiem-chung'
import type { ChiTietPhieu, LoChoMui } from '@/features/tai-co-so/types/tai-co-so'
import { formatLieuLuong, formatNgay } from '@/utils/format'

interface Props {
  chiTiet: ChiTietPhieu
  /** Lô dùng được (phần tử đầu là lô gợi ý) + đường dùng, liều lượng của vaccine. */
  loChoMui?: LoChoMui
  /** false khi phiếu dịch vụ chưa thanh toán. */
  duocTiem: boolean
}

/** Một mũi trong phiếu: chọn lô + vị trí rồi xác nhận tiêm, hoặc ghi nhận không tiêm. */
/** Vaccine uống chỉ chọn "Uống"; vaccine tiêm không được chọn "Uống". */
const viTriHopLe = (duongDung?: string) =>
  toOptions(VI_TRI_TIEM).filter((o) => (duongDung === 'UONG' ? o.value === 'UONG' : o.value !== 'UONG'))

export function MuiTiemCard({ chiTiet, loChoMui, duocTiem }: Props) {
  const { tiem, huyMui } = useTiemChungMutations()
  const loKhaDung = loChoMui?.loKhaDung ?? []
  const duongDung = loChoMui?.duongDung
  const [maLo, setMaLo] = useState<string | undefined>(loKhaDung[0]?.maLo)
  const [viTri, setViTri] = useState<string | undefined>(duongDung === 'UONG' ? 'UONG' : undefined)
  const cachDung = [formatLieuLuong(loChoMui?.lieuLuong), duongDung && (DUONG_DUNG[duongDung]?.label ?? duongDung)]
    .filter(Boolean)
    .join(' · ')
  const choTiem = chiTiet.trangThai === 'DUOC_CHI_DINH'

  return (
    <Card
      size="small"
      title={`${chiTiet.tenVaccine} – mũi ${chiTiet.muiThu}`}
      extra={<StatusTag map={TRANG_THAI_CHI_TIET} value={chiTiet.trangThai} />}
    >
      {cachDung && (
        <Typography.Paragraph type="secondary" style={{ marginBottom: choTiem ? 8 : 0 }}>
          Liều lượng: {cachDung}
        </Typography.Paragraph>
      )}
      {choTiem && (
        <Flex gap={8} wrap align="center">
          <Select
            style={{ minWidth: 280 }}
            placeholder={loKhaDung.length ? 'Chọn lô' : 'Hết vaccine còn hạn tại cơ sở'}
            value={maLo}
            onChange={setMaLo}
            options={loKhaDung.map((l, i) => ({
              value: l.maLo,
              label: `${l.soLo} · HSD ${formatNgay(l.hanSuDung)} · còn ${l.soLuongTon}${i === 0 ? ' (gợi ý)' : ''}`,
            }))}
          />
          <Select
            style={{ width: 160 }}
            placeholder="Vị trí tiêm"
            value={viTri}
            onChange={setViTri}
            options={viTriHopLe(duongDung)}
          />
          <Button
            type="primary"
            disabled={!duocTiem || !maLo || !viTri}
            loading={tiem.isPending}
            onClick={() => tiem.mutate({ maChiTiet: chiTiet.maChiTiet, data: { maLo, viTriTiem: viTri! } })}
          >
            Xác nhận đã tiêm
          </Button>
          <Popconfirm
            title="Không tiêm mũi này?"
            description="Mũi sẽ bị hủy; tiền đã thu của mũi được ghi nhận hoàn khi phiếu kết thúc."
            okText="Không tiêm"
            okButtonProps={{ danger: true }}
            onConfirm={() => huyMui.mutateAsync(chiTiet.maChiTiet)}
          >
            <Button danger>Không tiêm</Button>
          </Popconfirm>
        </Flex>
      )}
      {choTiem && !duocTiem && (
        <Typography.Text type="danger">
          Phiếu dịch vụ chưa thanh toán – mời người tiêm thanh toán tại quầy.
        </Typography.Text>
      )}
    </Card>
  )
}
