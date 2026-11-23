import { ShoppingCartOutlined } from '@ant-design/icons'
import { Alert, Button, Empty, Flex, Modal, Radio, Spin, Typography } from 'antd'
import { useState, type MouseEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { StatusTag } from '@/components/ui/status-tag'
import { VAI_TRO } from '@/constants/roles'
import { QUAN_HE } from '@/constants/status'
import { useAuth } from '@/features/nguoi-dung/hooks/use-auth'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { GIO_TIEM_KEYS } from '@/features/dat-lich/hooks/use-gio-tiem'
import { useHoSoList } from '@/features/ho-so/hooks/use-ho-so'
import { PATHS } from '@/app/routes/paths'
import gioTiemService from '@/features/dat-lich/api/gio-tiem-service'
import { formatTuoi } from '@/utils/format'
import { getApiErrorMessage } from '@/utils/error'

interface Props {
  maVaccine: string
  tenVaccine: string
  block?: boolean
}

/**
 * Nút "Thêm vào danh sách tiêm" – dùng ở trang danh sách / chi tiết vaccine.
 * Chưa đăng nhập thì chuyển tới trang đăng nhập; người dân chọn hồ sơ người tiêm rồi thêm vào giỏ.
 * Ẩn với tài khoản nhân viên/quản trị.
 */
export function ThemVaoGioButton({ maVaccine, tenVaccine, block }: Props) {
  const { user } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [open, setOpen] = useState(false)

  if (user && user.vaiTro !== VAI_TRO.NGUOI_DAN) return null

  const onClick = (e: MouseEvent) => {
    e.stopPropagation() // nút thường nằm trong Card có onClick
    if (!user) navigate(PATHS.DANG_NHAP, { state: { from: location.pathname + location.search } })
    else setOpen(true)
  }

  return (
    <>
      <Button type="primary" icon={<ShoppingCartOutlined />} block={block} onClick={onClick}>
        Thêm vào danh sách tiêm
      </Button>
      {/* Sự kiện trong Modal (portal) vẫn nổi bọt theo cây React – chặn để không kích hoạt Card cha */}
      <span onClick={(e) => e.stopPropagation()}>
        {user && (
          <ChonHoSoModal open={open} maVaccine={maVaccine} tenVaccine={tenVaccine} onClose={() => setOpen(false)} />
        )}
      </span>
    </>
  )
}

interface ModalProps {
  open: boolean
  maVaccine: string
  tenVaccine: string
  onClose: () => void
}

function ChonHoSoModal({ open, maVaccine, tenVaccine, onClose }: ModalProps) {
  const { data: dsHoSo, isLoading } = useHoSoList(open)
  const [maHoSo, setMaHoSo] = useState<string>()
  const them = useBaseMutation({
    mutationFn: (ma: string) => gioTiemService.them({ maHoSo: ma, maVaccine }),
    invalidateQueries: [GIO_TIEM_KEYS.all],
    onSuccess: () => dong(),
  })

  const dong = () => {
    setMaHoSo(undefined)
    them.reset()
    onClose()
  }

  return (
    <Modal
      open={open}
      title={`Thêm ${tenVaccine} vào danh sách tiêm`}
      okText="Thêm vào danh sách"
      okButtonProps={{ disabled: !maHoSo }}
      onOk={() => maHoSo && them.mutate(maHoSo)}
      onCancel={dong}
      confirmLoading={them.isPending}
      destroyOnHidden
    >
      <Spin spinning={isLoading}>
        <Typography.Paragraph type="secondary">
          Chọn người sẽ tiêm. Hệ thống kiểm tra độ tuổi, khoảng cách giữa các mũi và vaccine trùng bệnh trước khi thêm.
        </Typography.Paragraph>
        {dsHoSo?.length === 0 && (
          <Empty description="Bạn chưa có hồ sơ người tiêm">
            <Link to={PATHS.HO_SO}>Tạo hồ sơ</Link>
          </Empty>
        )}
        <Radio.Group
          value={maHoSo}
          onChange={(e) => {
            setMaHoSo(e.target.value as string)
            them.reset()
          }}
          style={{ width: '100%' }}
        >
          <Flex vertical gap={8}>
            {dsHoSo?.map((h) => (
              <Radio key={h.maHoSo} value={h.maHoSo}>
                {h.hoTen} <StatusTag map={QUAN_HE} value={h.quanHe} />
                <Typography.Text type="secondary">{formatTuoi(h.tuoiThang)}</Typography.Text>
              </Radio>
            ))}
          </Flex>
        </Radio.Group>
        {them.error && (
          <Alert
            type="error"
            showIcon
            style={{ marginTop: 16 }}
            title="Không thể thêm vaccine"
            description={getApiErrorMessage(them.error)}
          />
        )}
      </Spin>
    </Modal>
  )
}
