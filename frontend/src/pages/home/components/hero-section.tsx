import {
  ArrowRightOutlined,
  BellOutlined,
  CalendarOutlined,
  CheckCircleFilled,
  SafetyCertificateOutlined,
  SearchOutlined,
} from '@ant-design/icons'
import { Button, Flex } from 'antd'
import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { PATHS } from '@/routes/paths'
import type { TrangChuTongQuan } from '@/types/trang-chu'

const fmt = (n: number | undefined) => (n === undefined ? '…' : n.toLocaleString('vi-VN'))

/** Minh họa "sổ tiêm điện tử" – mô phỏng giao diện, không phải dữ liệu thật. */
function SoTiemMinhHoa() {
  const muiTiem = [
    { ten: 'Viêm gan B sơ sinh', ngay: 'Đã tiêm', mau: '#2bb673' },
    { ten: '6 trong 1 – mũi 1', ngay: 'Đã tiêm', mau: '#2bb673' },
    { ten: '6 trong 1 – mũi 2', ngay: 'Đến hạn 14/12', mau: '#f2a33a' },
    { ten: 'Phế cầu – mũi 2', ngay: 'Dự kiến 28/12', mau: '#b9cdd1' },
  ]
  return (
    <div className="lp-so-tiem">
      <Flex justify="space-between" align="center" style={{ marginBottom: 10 }}>
        <div>
          <div style={{ fontSize: 12, color: 'var(--c-chu-phu)' }}>Sổ tiêm chủng điện tử</div>
          <div style={{ fontWeight: 700 }}>Bé Gia An · 4 tháng tuổi</div>
        </div>
        <span className="lp-round-icon" style={{ background: 'var(--c-aqua)', color: 'var(--c-chinh)' }}>
          <SafetyCertificateOutlined />
        </span>
      </Flex>
      {muiTiem.map((m) => (
        <div key={m.ten} className="lp-so-tiem-row">
          <span className="lp-dot" style={{ background: m.mau }} />
          <span style={{ flex: 1, fontWeight: 500 }}>{m.ten}</span>
          <span style={{ color: 'var(--c-chu-phu)' }}>{m.ngay}</span>
        </div>
      ))}
    </div>
  )
}

export function HeroSection({ tongQuan }: { tongQuan?: TrangChuTongQuan }) {
  const navigate = useNavigate()
  const [tuKhoa, setTuKhoa] = useState('')
  const timKiem = () =>
    navigate(tuKhoa.trim() ? `${PATHS.VACCINE}?filter=${encodeURIComponent(tuKhoa.trim())}` : PATHS.VACCINE)

  return (
    <section className="lp-hero">
      <div className="lp-hero-left">
        <span className="lp-eyebrow" style={{ alignSelf: 'flex-start' }}>
          <CheckCircleFilled /> Hệ thống tiêm chủng TP. Đà Nẵng
        </span>
        <h1 className="lp-h1">
          Tiêm chủng <b>an toàn, đúng lịch</b> cho cả gia đình
        </h1>
        <p className="lp-lead" style={{ maxWidth: 500 }}>
          Quản lý sổ tiêm điện tử, nhận nhắc lịch mũi tiếp theo, đặt lịch tiêm dịch vụ và đăng ký tiêm chủng mở rộng miễn phí
          tại trạm y tế phường – tất cả ở một nơi.
        </p>

        <form
          className="lp-search"
          onSubmit={(e) => {
            e.preventDefault()
            timKiem()
          }}
        >
          <SearchOutlined style={{ marginLeft: 12, color: 'var(--c-chu-phu)' }} />
          <input
            value={tuKhoa}
            onChange={(e) => setTuKhoa(e.target.value)}
            placeholder="Bạn cần tìm vaccine gì? VD: cúm, 6 trong 1…"
            aria-label="Tìm vaccine"
          />
          <Button type="primary" shape="round" htmlType="submit">
            Tìm kiếm
          </Button>
        </form>

        <Flex gap={10} wrap>
          <Button type="primary" size="large" shape="round" onClick={() => navigate(PATHS.GIO_TIEM)}>
            Đặt lịch tiêm
          </Button>
          <Button size="large" shape="round" onClick={() => navigate(PATHS.HO_SO)}>
            Xem sổ tiêm của tôi
          </Button>
        </Flex>

        <div className="lp-hero-mini">
          <Link to={PATHS.GIO_TIEM} className="lp-mini-card" style={{ background: 'var(--c-dao)' }}>
            <Flex justify="space-between" align="center">
              <strong>Đặt lịch 24/7</strong>
              <span className="lp-round-icon">
                <CalendarOutlined />
              </span>
            </Flex>
            <span>Chọn cơ sở, khung giờ phù hợp – không phải xếp hàng chờ.</span>
          </Link>
          <Link to={PATHS.DOT_TIEM} className="lp-mini-card" style={{ background: 'var(--c-oai-huong)' }}>
            <Flex justify="space-between" align="center">
              <strong>Tiêm chủng mở rộng</strong>
              <span className="lp-round-icon">
                <ArrowRightOutlined />
              </span>
            </Flex>
            <span>Miễn phí cho trẻ em và phụ nữ có thai theo lịch quốc gia.</span>
          </Link>
        </div>
      </div>

      <div className="lp-hero-right">
        <div className="lp-float" style={{ top: 26, right: 22 }}>
          <span className="lp-round-icon" style={{ background: 'var(--c-vang)', color: '#a86b00' }}>
            <BellOutlined />
          </span>
          <div>
            <div style={{ fontWeight: 600 }}>Nhắc lịch tiêm</div>
            <div style={{ color: 'var(--c-chu-phu)', fontSize: 12 }}>Mũi 2 đến hạn sau 3 ngày</div>
          </div>
        </div>

        <div style={{ flex: 1, display: 'flex', alignItems: 'center', paddingTop: 48 }}>
          <SoTiemMinhHoa />
        </div>

        <div className="lp-float" style={{ left: 22, bottom: 112 }}>
          <span className="lp-round-icon" style={{ background: 'var(--c-bac-ha)', color: '#16794b' }}>
            <CheckCircleFilled />
          </span>
          <div>
            <div style={{ fontWeight: 600 }}>Đủ điều kiện tiêm</div>
            <div style={{ color: 'var(--c-chu-phu)', fontSize: 12 }}>Đã kiểm tra tuổi & khoảng cách mũi</div>
          </div>
        </div>

        <div className="lp-stats">
          <div className="lp-stat">
            <b>{fmt(tongQuan?.soCoSo)}</b>
            <span>Cơ sở tiêm chủng</span>
          </div>
          <div className="lp-stat">
            <b>{fmt(tongQuan?.soVaccine)}</b>
            <span>Loại vaccine</span>
          </div>
          <div className="lp-stat">
            <b>{fmt(tongQuan?.soNhomBenh)}</b>
            <span>Bệnh được phòng ngừa</span>
          </div>
        </div>
      </div>
    </section>
  )
}
