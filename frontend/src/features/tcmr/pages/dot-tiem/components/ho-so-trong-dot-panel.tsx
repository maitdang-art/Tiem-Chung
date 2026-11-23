import { CheckCircleTwoTone, UserOutlined } from '@ant-design/icons'
import { App, Avatar, Button, Checkbox, Empty, Flex, Spin, Tag, Typography } from 'antd'
import { useState } from 'react'
import { Link } from 'react-router'
import { ListRow } from '@/components/ui/list-row'
import { StatusTag } from '@/components/ui/status-tag'
import { TRANG_THAI_MUI_DE_XUAT, TRANG_THAI_PHIEU } from '@/constants/status'
import { useDangKyTcmrMutations, useHoSoTrongDot } from '@/features/tcmr/pages/dot-tiem/hooks/use-dot-tiem'
import { PATHS } from '@/app/routes/paths'
import type { HoSoTrongDot } from '@/features/tcmr/types/tcmr'
import { formatTuoi } from '@/utils/format'

/** Một hồ sơ: phiếu đã đăng ký (có thể hủy) hoặc chọn mũi đến hạn để đăng ký. */
function HoSoItem({ maDot, hoSo }: { maDot: string; hoSo: HoSoTrongDot }) {
  const { modal } = App.useApp()
  const { dangKy, huy } = useDangKyTcmrMutations()
  const [chon, setChon] = useState<string[]>(() => hoSo.muiCoTheTiem.map((m) => m.maVaccine))
  const phieu = hoSo.phieuDaDangKy

  const xacNhanHuy = (maPhieu: string) =>
    modal.confirm({
      title: `Hủy đăng ký của ${hoSo.hoTen}?`,
      content: 'Chỗ đã giữ sẽ được trả lại cho người khác. Bạn có thể đăng ký lại nếu đợt còn chỗ.',
      okText: 'Hủy đăng ký',
      okButtonProps: { danger: true },
      cancelText: 'Đóng',
      onOk: () => huy.mutateAsync(maPhieu),
    })

  const thaoTac = phieu
    ? phieu.duocHuy
      ? [
          <Button key="huy" danger loading={huy.isPending} onClick={() => xacNhanHuy(phieu.maPhieu)}>
            Hủy đăng ký
          </Button>,
        ]
      : []
    : hoSo.muiCoTheTiem.length > 0
      ? [
          <Button
            key="dang-ky"
            type="primary"
            disabled={chon.length === 0}
            loading={dangKy.isPending}
            onClick={() => dangKy.mutate({ maDot, data: { maHoSo: hoSo.maHoSo, maVaccine: chon } })}
          >
            Đăng ký tham gia
          </Button>,
        ]
      : []

  return (
    <ListRow actions={thaoTac}>
      <Flex gap={12} align="flex-start">
        <Avatar icon={<UserOutlined />} />
        <Flex vertical gap={4} style={{ minWidth: 0 }}>
          <Typography.Text strong>
            {hoSo.hoTen}{' '}
            <Typography.Text type="secondary">· {formatTuoi(hoSo.tuoiThang)} vào ngày tiêm</Typography.Text>
          </Typography.Text>
          {phieu ? (
            <Flex vertical gap={4}>
              <span>
                <CheckCircleTwoTone twoToneColor="#52c41a" /> Đã đăng ký – phiếu <strong>{phieu.soDon}</strong>{' '}
                <StatusTag map={TRANG_THAI_PHIEU} value={phieu.trangThai} />
              </span>
              <Flex wrap gap={4}>
                {phieu.mui.map((m) => (
                  <Tag key={m.maVaccine}>
                    {m.tenVaccine} – mũi {m.muiThu}
                  </Tag>
                ))}
              </Flex>
            </Flex>
          ) : hoSo.lyDoKhongDuDieuKien ? (
            hoSo.lyDoKhongDuDieuKien
          ) : (
            <Checkbox.Group value={chon} onChange={setChon}>
              <Flex vertical gap={4}>
                {hoSo.muiCoTheTiem.map((m) => (
                  <Checkbox key={m.maVaccine} value={m.maVaccine}>
                    {m.tenVaccine} – mũi {m.muiThu} <StatusTag map={TRANG_THAI_MUI_DE_XUAT} value={m.trangThai} />
                  </Checkbox>
                ))}
              </Flex>
            </Checkbox.Group>
          )}
        </Flex>
      </Flex>
    </ListRow>
  )
}

/** Các hồ sơ của tài khoản với một đợt – điều kiện do Rule Engine xét theo lịch TCMR và lịch sử tiêm. */
export function HoSoTrongDotPanel({ maDot }: { maDot: string }) {
  const { data, isLoading } = useHoSoTrongDot(maDot, true)

  if (isLoading) return <Spin style={{ display: 'block', margin: '16px auto' }} />
  if (!data?.length)
    return (
      <Empty description="Bạn chưa có hồ sơ người tiêm.">
        <Link to={PATHS.HO_SO}>Thêm hồ sơ</Link>
      </Empty>
    )
  return (
    <div>
      {data.map((h) => (
        <HoSoItem key={h.maHoSo} maDot={maDot} hoSo={h} />
      ))}
    </div>
  )
}
