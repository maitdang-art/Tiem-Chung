import { Button, Card, Flex, Popconfirm, Select, Typography } from 'antd'
import { useState } from 'react'
import { StatusTag } from '@/components/commons/status-tag'
import { TRANG_THAI_CHI_TIET, VI_TRI_TIEM, toOptions } from '@/constants/status'
import { useTiemChungMutations } from '@/pages/staff/tiem-chung/hooks/use-tiem-chung'
import type { ChiTietPhieu, LoVaccine } from '@/types/tai-co-so'
import { formatNgay } from '@/utils/format'

interface Props {
  chiTiet: ChiTietPhieu
  /** Lô dùng được, phần tử đầu là lô gợi ý (hết hạn sớm nhất). */
  loKhaDung: LoVaccine[]
  /** false khi phiếu dịch vụ chưa thanh toán. */
  duocTiem: boolean
}

/** Một mũi trong phiếu: chọn lô + vị trí rồi xác nhận tiêm, hoặc ghi nhận không tiêm. */
export function MuiTiemCard({ chiTiet, loKhaDung, duocTiem }: Props) {
  const { tiem, huyMui } = useTiemChungMutations()
  const [maLo, setMaLo] = useState<string | undefined>(loKhaDung[0]?.maLo)
  const [viTri, setViTri] = useState<string>()
  const choTiem = chiTiet.trangThai === 'DUOC_CHI_DINH'

  return (
    <Card
      size="small"
      title={`${chiTiet.tenVaccine} – mũi ${chiTiet.muiThu}`}
      extra={<StatusTag map={TRANG_THAI_CHI_TIET} value={chiTiet.trangThai} />}
    >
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
          <Select style={{ width: 160 }} placeholder="Vị trí tiêm" value={viTri} onChange={setViTri} options={toOptions(VI_TRI_TIEM)} />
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
        <Typography.Text type="danger">Phiếu dịch vụ chưa thanh toán – mời người tiêm thanh toán tại quầy.</Typography.Text>
      )}
    </Card>
  )
}
