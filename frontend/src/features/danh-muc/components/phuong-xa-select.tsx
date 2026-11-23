import { Select, type SelectProps } from 'antd'
import { usePhuongXa } from '@/features/danh-muc/hooks/use-phuong-xa'
import { khongDau } from '@/utils/format'

const NHOM = [
  { loai: 'PHUONG', nhan: 'Phường' },
  { loai: 'XA', nhan: 'Xã' },
  { loai: 'DAC_KHU', nhan: 'Đặc khu' },
] as const

/**
 * Chọn phường/xã Đà Nẵng (94 đơn vị sau sắp xếp 1/7/2025), có tìm kiếm, nhóm theo Phường / Xã.
 * Dùng trực tiếp trong Form.Item (nhận value/onChange); mode="multiple" để chọn nhiều.
 */
export function PhuongXaSelect(props: Omit<SelectProps<string | string[]>, 'options'>) {
  const { data, isLoading } = usePhuongXa()
  const options = NHOM.map((n) => ({
    label: n.nhan,
    title: n.nhan,
    options: (data ?? []).filter((p) => p.loai === n.loai).map((p) => ({ value: p.maPhuongXa, label: p.tenPhuongXa })),
  })).filter((g) => g.options.length > 0)

  return (
    <Select
      // Gõ không dấu vẫn tìm được: "hai chau" → Phường Hải Châu
      showSearch={{ filterOption: (input, opt) => khongDau(String(opt?.label ?? '')).includes(khongDau(input)) }}
      placeholder="Chọn phường/xã"
      loading={isLoading}
      options={options}
      allowClear
      {...props}
    />
  )
}
