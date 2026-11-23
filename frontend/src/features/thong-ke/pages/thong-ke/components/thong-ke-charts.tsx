import { Empty } from 'antd'
import dayjs from 'dayjs'
import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  Legend,
  Line,
  LineChart,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { LOAI_CHUONG_TRINH, TRANG_THAI_PHIEU } from '@/constants/status'
import type { ThongKe } from '@/features/thong-ke/types/thong-ke'

/** Bảng màu phân loại cố định theo thứ tự (không xoay vòng); màu đi theo đối tượng, không theo hạng. */
const MAU = { mot: '#2a78d6', tcmr: '#1baf7a', dichVu: '#2a78d6' }
const MAU_CHUONG_TRINH: Record<string, string> = { TCMR: MAU.tcmr, DICH_VU: MAU.dichVu }
const LUOI = '#f0f0f0'
const CHU_PHU = '#8c8c8c'
const truc = { fontSize: 12, fill: CHU_PHU }

/** Mũi tiêm theo ngày – một chuỗi nên không cần chú giải. */
export function MuiTheoNgayChart({ data }: { data: ThongKe['muiTiemTheoNgay'] }) {
  return (
    <ResponsiveContainer width="100%" height={280}>
      <LineChart data={data} margin={{ top: 8, right: 16, left: -16, bottom: 0 }}>
        <CartesianGrid stroke={LUOI} vertical={false} />
        <XAxis dataKey="ngay" tickFormatter={(v: string) => dayjs(v).format('DD/MM')} tick={truc} minTickGap={24} />
        <YAxis allowDecimals={false} tick={truc} axisLine={false} tickLine={false} />
        <Tooltip
          labelFormatter={(v) => dayjs(String(v)).format('DD/MM/YYYY')}
          formatter={(v) => [`${v} mũi`, 'Số mũi']}
        />
        <Line type="monotone" dataKey="soMui" stroke={MAU.mot} strokeWidth={2} dot={false} activeDot={{ r: 5 }} />
      </LineChart>
    </ResponsiveContainer>
  )
}

export function TopVaccineChart({ data }: { data: ThongKe['topVaccine'] }) {
  if (data.length === 0) return <Empty description="Chưa có mũi tiêm" />
  return (
    <ResponsiveContainer width="100%" height={Math.max(160, data.length * 36)}>
      <BarChart data={data} layout="vertical" margin={{ top: 0, right: 24, left: 8, bottom: 0 }}>
        <CartesianGrid stroke={LUOI} horizontal={false} />
        <XAxis type="number" allowDecimals={false} tick={truc} />
        <YAxis type="category" dataKey="tenVaccine" width={180} tick={truc} />
        <Tooltip formatter={(v) => [`${v} mũi`, 'Số mũi']} cursor={{ fill: '#fafafa' }} />
        <Bar dataKey="soMui" fill={MAU.mot} radius={[0, 4, 4, 0]} barSize={18} />
      </BarChart>
    </ResponsiveContainer>
  )
}

export function ChuongTrinhChart({ data }: { data: ThongKe['muiTheoChuongTrinh'] }) {
  if (data.length === 0) return <Empty description="Chưa có mũi tiêm" />
  const ds = data.map((x) => ({ ...x, ten: LOAI_CHUONG_TRINH[x.nhom]?.label ?? x.nhom }))
  return (
    <ResponsiveContainer width="100%" height={260}>
      <PieChart>
        <Pie
          data={ds}
          dataKey="soLuong"
          nameKey="ten"
          innerRadius={60}
          outerRadius={95}
          paddingAngle={2}
          stroke="#fff"
          strokeWidth={2}
          label
        >
          {ds.map((x) => (
            <Cell key={x.nhom} fill={MAU_CHUONG_TRINH[x.nhom] ?? CHU_PHU} />
          ))}
        </Pie>
        <Tooltip formatter={(v) => `${v} mũi`} />
        <Legend />
      </PieChart>
    </ResponsiveContainer>
  )
}

export function PhieuTheoTrangThaiChart({ data }: { data: ThongKe['phieuTheoTrangThai'] }) {
  if (data.length === 0) return <Empty description="Chưa có phiếu đăng ký" />
  const thuTu = Object.keys(TRANG_THAI_PHIEU)
  const ds = [...data]
    .sort((a, b) => thuTu.indexOf(a.nhom) - thuTu.indexOf(b.nhom))
    .map((x) => ({ ...x, ten: TRANG_THAI_PHIEU[x.nhom]?.label ?? x.nhom }))
  return (
    <ResponsiveContainer width="100%" height={260}>
      <BarChart data={ds} margin={{ top: 8, right: 16, left: -16, bottom: 0 }}>
        <CartesianGrid stroke={LUOI} vertical={false} />
        <XAxis dataKey="ten" tick={truc} interval={0} />
        <YAxis allowDecimals={false} tick={truc} axisLine={false} tickLine={false} />
        <Tooltip formatter={(v) => [`${v} phiếu`, 'Số phiếu']} cursor={{ fill: '#fafafa' }} />
        <Bar dataKey="soLuong" fill={MAU.mot} radius={[4, 4, 0, 0]} barSize={28} />
      </BarChart>
    </ResponsiveContainer>
  )
}
