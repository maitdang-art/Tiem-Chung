import { HeartFilled, HeartOutlined } from '@ant-design/icons'
import { Button, Tooltip } from 'antd'
import { VAI_TRO } from '@/constants/roles'
import { useAuth } from '@/hooks/use-auth'
import { useBaseMutation } from '@/hooks/use-base-mutation'
import { useVaccineQuanTam, VACCINE_QUAN_TAM_KEYS } from '@/hooks/use-vaccine-quan-tam'
import vaccineQuanTamService from '@/services/vaccine-quan-tam-service'

/** Nút trái tim "Quan tâm" vaccine – chỉ hiện với tài khoản người dân. */
export function QuanTamButton({ maVaccine }: { maVaccine: string }) {
  const { user } = useAuth()
  const laNguoiDan = user?.vaiTro === VAI_TRO.NGUOI_DAN
  const { data } = useVaccineQuanTam(laNguoiDan)
  const doiTrangThai = useBaseMutation({
    mutationFn: () => vaccineQuanTamService.doiTrangThai(maVaccine),
    invalidateQueries: [VACCINE_QUAN_TAM_KEYS.all],
  })

  if (!laNguoiDan) return null
  const dangQuanTam = data?.some((v) => v.maVaccine === maVaccine) ?? false

  return (
    <Tooltip title={dangQuanTam ? 'Bỏ quan tâm' : 'Quan tâm vaccine này'}>
      <Button
        type="text"
        shape="circle"
        aria-label={dangQuanTam ? 'Bỏ quan tâm' : 'Quan tâm'}
        icon={dangQuanTam ? <HeartFilled style={{ color: '#eb2f96' }} /> : <HeartOutlined />}
        loading={doiTrangThai.isPending}
        onClick={(e) => {
          e.stopPropagation()
          doiTrangThai.mutate()
        }}
      />
    </Tooltip>
  )
}
