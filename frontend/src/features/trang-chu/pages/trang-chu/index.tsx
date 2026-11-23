import {
  AlertOutlined,
  ArrowRightOutlined,
  BellOutlined,
  BookOutlined,
  CalendarOutlined,
  CheckOutlined,
  ClockCircleOutlined,
  CommentOutlined,
  EnvironmentOutlined,
  ExperimentOutlined,
  FileProtectOutlined,
  MedicineBoxOutlined,
  PhoneOutlined,
  SafetyCertificateOutlined,
  ScheduleOutlined,
  TeamOutlined,
} from '@ant-design/icons'
import { Button, Collapse, Empty, Flex, Segmented, Skeleton, Tag } from 'antd'
import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { useNhomBenh } from '@/features/danh-muc/hooks/use-danh-muc'
import { useTrangChu } from '@/features/trang-chu/hooks/use-trang-chu'
import { useVaccineSearch } from '@/features/danh-muc/hooks/use-vaccine'
import { HeroSection } from '@/features/trang-chu/pages/trang-chu/components/hero-section'
import { useDotDangMo } from '@/features/tcmr/pages/dot-tiem/hooks/use-dot-tiem'
import { PATHS, toPath } from '@/app/routes/paths'
import { formatDoTuoi, formatGio, formatNgay, formatTien } from '@/utils/format'
import { toUploadUrl } from '@/utils/upload'

function SectionHead({
  eyebrow,
  title,
  lead,
  left,
}: {
  eyebrow: string
  title: ReactNode
  lead?: string
  left?: boolean
}) {
  return (
    <div className={`lp-section-head${left ? ' left' : ''}`}>
      <span className="lp-eyebrow">{eyebrow}</span>
      <h2 className="lp-h2">{title}</h2>
      {lead && <p className="lp-lead">{lead}</p>}
    </div>
  )
}

// ---------------- Lối tắt ----------------

const LOI_TAT = [
  {
    icon: <ExperimentOutlined />,
    ten: 'Tôi nên tiêm gì?',
    mo: 'Gợi ý theo tuổi & sổ tiêm',
    path: PATHS.HO_SO,
    nen: 'var(--c-aqua)',
  },
  {
    icon: <MedicineBoxOutlined />,
    ten: 'Danh mục vaccine',
    mo: 'Giá, phác đồ, độ tuổi',
    path: PATHS.VACCINE,
    nen: 'var(--c-dao)',
  },
  {
    icon: <CalendarOutlined />,
    ten: 'Đặt lịch tiêm',
    mo: 'Chọn cơ sở & khung giờ',
    path: PATHS.GIO_TIEM,
    nen: 'var(--c-oai-huong)',
  },
  {
    icon: <BookOutlined />,
    ten: 'Sổ tiêm của tôi',
    mo: 'Lịch sử & mũi tiếp theo',
    path: PATHS.HO_SO,
    nen: 'var(--c-bac-ha)',
  },
  {
    icon: <SafetyCertificateOutlined />,
    ten: 'Tiêm chủng mở rộng',
    mo: 'Đợt tiêm miễn phí',
    path: PATHS.DOT_TIEM,
    nen: 'var(--c-vang)',
  },
  {
    icon: <EnvironmentOutlined />,
    ten: 'Cơ sở tiêm chủng',
    mo: 'Địa chỉ & giờ làm việc',
    path: '#co-so',
    nen: 'var(--c-aqua)',
  },
]

function QuickActions() {
  return (
    <section className="lp-quick">
      {LOI_TAT.map((x) => (
        <Link key={x.ten} to={x.path} className="lp-quick-item">
          <span className="lp-quick-icon" style={{ background: x.nen }}>
            {x.icon}
          </span>
          {x.ten}
          <span>{x.mo}</span>
        </Link>
      ))}
    </section>
  )
}

// ---------------- Vaccine theo bệnh ----------------

const NEN_ANH = ['var(--c-aqua)', 'var(--c-dao)', 'var(--c-oai-huong)', 'var(--c-bac-ha)']

function VaccineTheoBenh() {
  const { data: dsNhomBenh } = useNhomBenh()
  const nhomCoVaccine = useMemo(
    () =>
      (dsNhomBenh ?? [])
        .filter((n) => n.soVaccine > 0)
        .sort((a, b) => b.soVaccine - a.soVaccine)
        .slice(0, 10),
    [dsNhomBenh],
  )
  const [chon, setChon] = useState<string>()
  const maNhomBenh = chon ?? nhomCoVaccine[0]?.maNhomBenh
  const { data, isFetching } = useVaccineSearch({ maNhomBenh, perPage: 4, currentPage: 1 })

  return (
    <section>
      <SectionHead
        eyebrow="Phòng bệnh chủ động"
        title={
          <>
            Vaccine theo <b>bệnh phòng ngừa</b>
          </>
        }
        lead="Chọn bệnh để xem các loại vaccine đang có, độ tuổi tiêm, số mũi và giá tiêm dịch vụ."
      />
      <div className="lp-chips">
        {nhomCoVaccine.map((n) => (
          <button
            key={n.maNhomBenh}
            type="button"
            className={`lp-chip${n.maNhomBenh === maNhomBenh ? ' active' : ''}`}
            onClick={() => setChon(n.maNhomBenh)}
          >
            {n.tenNhomBenh}
          </button>
        ))}
      </div>
      {!data && isFetching ? (
        <Skeleton active />
      ) : (
        <div className="lp-vaccine-grid">
          {(data?.data ?? []).map((v, i) => (
            <Link key={v.maVaccine} to={toPath(PATHS.VACCINE_CHI_TIET, { id: v.maVaccine })} className="lp-vaccine">
              <div
                className="lp-vaccine-img"
                style={v.hinhAnh ? undefined : { background: NEN_ANH[i % NEN_ANH.length] }}
              >
                {v.hinhAnh ? (
                  <img src={toUploadUrl(v.hinhAnh)} alt="" />
                ) : (
                  <Flex vertical align="center" gap={6}>
                    <MedicineBoxOutlined />
                    <span
                      style={{
                        fontSize: 12,
                        fontWeight: 600,
                        color: 'var(--c-chinh-dam)',
                        textAlign: 'center',
                        padding: '0 8px',
                      }}
                    >
                      {v.dsNhomBenh.length > 2
                        ? `Phòng ${v.dsNhomBenh.length} bệnh`
                        : v.dsNhomBenh.map((n) => n.tenNhomBenh).join(' · ')}
                    </span>
                  </Flex>
                )}
              </div>
              <Flex gap={6} wrap>
                <Tag color={v.loaiChuongTrinh === 'TCMR' ? 'green' : 'cyan'} style={{ margin: 0 }}>
                  {v.loaiChuongTrinh === 'TCMR' ? 'Tiêm chủng mở rộng' : 'Dịch vụ'}
                </Tag>
                <Tag style={{ margin: 0 }}>{v.soMui} mũi</Tag>
              </Flex>
              <strong style={{ fontSize: 15 }}>{v.tenVaccine}</strong>
              <span style={{ color: 'var(--c-chu-phu)', fontSize: 13 }}>
                {v.tenHang} · {formatDoTuoi(v.doTuoiTu, v.doTuoiDen)}
              </span>
              <Flex justify="space-between" align="center" style={{ marginTop: 'auto' }}>
                <strong style={{ color: 'var(--c-chinh)', fontSize: 16 }}>
                  {v.gia > 0 ? formatTien(v.gia) : 'Miễn phí'}
                </strong>
                <span className="lp-round-icon" style={{ width: 30, height: 30, fontSize: 12 }}>
                  <ArrowRightOutlined />
                </span>
              </Flex>
            </Link>
          ))}
        </div>
      )}
      <Flex justify="center" style={{ marginTop: 24 }}>
        <Link to={maNhomBenh ? `${PATHS.VACCINE}?maNhomBenh=${maNhomBenh}` : PATHS.VACCINE}>
          <Button shape="round" size="large">
            Xem tất cả vaccine <ArrowRightOutlined />
          </Button>
        </Link>
      </Flex>
    </section>
  )
}

// ---------------- Vaccine theo độ tuổi ----------------

const DO_TUOI = [
  { ten: 'Trẻ sơ sinh', mo: 'Lao (BCG), viêm gan B trong 24 giờ đầu', tuoi: 0, nen: 'var(--c-aqua)' },
  { ten: '2 – 6 tháng', mo: '6 trong 1, phế cầu, tiêu chảy do Rota', tuoi: 2, nen: 'var(--c-dao)' },
  { ten: '6 – 12 tháng', mo: 'Cúm, não mô cầu, sởi', tuoi: 6, nen: 'var(--c-oai-huong)' },
  { ten: '1 – 2 tuổi', mo: 'Sởi – quai bị – rubella, thủy đậu, viêm não Nhật Bản', tuoi: 12, nen: 'var(--c-bac-ha)' },
  { ten: '2 – 9 tuổi', mo: 'Nhắc lại các mũi, thương hàn, viêm gan A', tuoi: 24, nen: 'var(--c-vang)' },
  { ten: '9 – 18 tuổi', mo: 'HPV, nhắc lại bạch hầu – ho gà – uốn ván', tuoi: 108, nen: 'var(--c-aqua)' },
  { ten: 'Người trưởng thành', mo: 'Cúm hằng năm, viêm gan B, HPV, sốt xuất huyết', tuoi: 216, nen: 'var(--c-dao)' },
  { ten: 'Người cao tuổi', mo: 'Cúm, phế cầu – phòng biến chứng hô hấp', tuoi: 600, nen: 'var(--c-oai-huong)' },
]

function VaccineTheoTuoi() {
  return (
    <section>
      <SectionHead
        eyebrow="Mỗi độ tuổi, một lịch tiêm"
        title={
          <>
            Vaccine phù hợp <b>theo độ tuổi</b>
          </>
        }
        lead="Gợi ý nhanh các nhóm vaccine thường dùng; hệ thống sẽ kiểm tra lại độ tuổi và khoảng cách mũi theo sổ tiêm khi bạn đặt lịch."
      />
      <div className="lp-age-grid">
        {DO_TUOI.map((d) => (
          <Link
            key={d.ten}
            to={`${PATHS.VACCINE}?tuoiThang=${d.tuoi}`}
            className="lp-age"
            style={{ background: d.nen }}
          >
            <strong>{d.ten}</strong>
            <small style={{ paddingRight: 36 }}>{d.mo}</small>
            <span className="lp-age-arrow">
              <ArrowRightOutlined />
            </span>
          </Link>
        ))}
      </div>
    </section>
  )
}

// ---------------- Quy trình ----------------

interface Buoc {
  ten: string
  mo: string
  ai: string
}

const QUY_TRINH_DICH_VU: Buoc[] = [
  {
    ten: 'Đăng ký tại quầy lễ tân',
    mo: 'Đã đặt lịch online: đưa mã phiếu để check-in. Chưa đặt: lễ tân tạo hồ sơ và đăng ký ngay tại quầy, không cần tài khoản.',
    ai: 'Lễ tân',
  },
  {
    ten: 'Khám sàng lọc & tư vấn',
    mo: 'Bác sĩ đo sinh hiệu, hỏi tiền sử, khám và chỉ định từng mũi: tiêm, tạm hoãn hoặc chống chỉ định.',
    ai: 'Bác sĩ',
  },
  {
    ten: 'Nộp tiền tại quầy thu ngân',
    mo: 'Chỉ tính các mũi được chỉ định. Đã thanh toán online thì bỏ qua bước này; mũi bị tạm hoãn được hoàn tiền.',
    ai: 'Thu ngân',
  },
  {
    ten: 'Tiêm tại phòng tiêm',
    mo: 'Điều dưỡng đối chiếu thông tin, chọn lô vaccine còn hạn và tiêm đúng đường dùng, đúng liều.',
    ai: 'Điều dưỡng',
  },
  {
    ten: 'Theo dõi sau tiêm 30 phút',
    mo: 'Nghỉ tại khu vực theo dõi; mọi phản ứng sau tiêm đều được ghi nhận và xử trí kịp thời.',
    ai: 'Điều dưỡng',
  },
  {
    ten: 'Kiểm tra & hướng dẫn tại nhà',
    mo: 'Kiểm tra sức khỏe trước khi về, hướng dẫn theo dõi 24–48 giờ; sổ tiêm tự cập nhật và nhắc mũi kế tiếp.',
    ai: 'Điều dưỡng · Hệ thống',
  },
]

const QUY_TRINH_TCMR: Buoc[] = [
  {
    ten: 'Khai báo hồ sơ',
    mo: 'Thêm hồ sơ của trẻ hoặc phụ nữ có thai với ngày sinh và các mũi đã tiêm.',
    ai: 'Người dân',
  },
  {
    ten: 'Tính mũi đến hạn',
    mo: 'Hệ thống đối chiếu lịch tiêm chủng quốc gia với sổ tiêm để biết mũi nào đã đến hạn.',
    ai: 'Hệ thống',
  },
  {
    ten: 'Mở đợt & mời tiêm',
    mo: 'Trạm y tế phường mở đợt tiêm, gửi lời mời đến những người có mũi đến hạn.',
    ai: 'Quản trị · Trạm y tế',
  },
  {
    ten: 'Đăng ký tham gia đợt',
    mo: 'Chọn đợt và mũi cần tiêm. Đăng ký được xác nhận ngay, không cần chờ duyệt, miễn phí.',
    ai: 'Người dân',
  },
  {
    ten: 'Đến trạm & khám sàng lọc',
    mo: 'Trong thời gian của đợt, đến trạm check-in và được bác sĩ khám sàng lọc.',
    ai: 'Lễ tân · Bác sĩ',
  },
  {
    ten: 'Tiêm & cập nhật sổ',
    mo: 'Tiêm, theo dõi 30 phút sau tiêm và ghi nhận vào sổ tiêm chủng điện tử.',
    ai: 'Điều dưỡng · Hệ thống',
  },
]

function QuyTrinh() {
  const [loai, setLoai] = useState<'DV' | 'MR'>('DV')
  const buoc = loai === 'DV' ? QUY_TRINH_DICH_VU : QUY_TRINH_TCMR

  return (
    <section id="quy-trinh" style={{ scrollMarginTop: 90 }}>
      <SectionHead
        eyebrow="Quy trình tiêm chủng"
        title={
          <>
            Từ đặt lịch đến <b>sổ tiêm điện tử</b>
          </>
        }
        lead="6 bước tại cơ sở, mỗi bước có người phụ trách và được hệ thống ghi nhận. Đặt lịch và thanh toán online trước để đến nơi chỉ cần check-in."
      />
      <Flex justify="center" style={{ marginBottom: 24 }}>
        <Segmented
          size="large"
          shape="round"
          value={loai}
          onChange={(v) => setLoai(v as 'DV' | 'MR')}
          options={[
            { value: 'DV', label: 'Tiêm dịch vụ' },
            { value: 'MR', label: 'Tiêm chủng mở rộng' },
          ]}
        />
      </Flex>
      <div className="lp-steps">
        {buoc.map((b, i) => (
          <div key={b.ten} className="lp-step">
            <span className="lp-step-no">Bước {i + 1}</span>
            <h3>{b.ten}</h3>
            <p>{b.mo}</p>
            <div className="lp-step-who">
              <TeamOutlined /> {b.ai}
            </div>
          </div>
        ))}
      </div>
    </section>
  )
}

// ---------------- Tính năng + tư vấn ----------------

const TINH_NANG = [
  {
    icon: <BookOutlined />,
    ten: 'Sổ tiêm chủng điện tử',
    mo: 'Lưu trọn đời lịch sử tiêm của cả gia đình',
    path: PATHS.HO_SO,
  },
  {
    icon: <ScheduleOutlined />,
    ten: 'Lịch tiêm cá nhân hóa',
    mo: 'Mũi đến hạn, quá hạn và dự kiến theo từng hồ sơ',
    path: PATHS.HO_SO,
  },
  {
    icon: <CalendarOutlined />,
    ten: 'Đặt lịch tiêm dịch vụ',
    mo: 'Chọn vaccine, cơ sở, khung giờ trong vài bước',
    path: PATHS.GIO_TIEM,
  },
  {
    icon: <BellOutlined />,
    ten: 'Nhắc lịch & thông báo',
    mo: 'Nhắc mũi sắp đến hạn, thông báo trạng thái phiếu',
    path: PATHS.THONG_BAO,
  },
  {
    icon: <FileProtectOutlined />,
    ten: 'Phiếu đăng ký của tôi',
    mo: 'Theo dõi, đổi lịch hoặc hủy phiếu trước khi đến cơ sở',
    path: PATHS.PHIEU_CUA_TOI,
  },
]

function TinhNang() {
  const navigate = useNavigate()
  return (
    <section className="lp-features">
      <div>
        <SectionHead
          left
          eyebrow="Tính năng"
          title={
            <>
              Mọi thứ về tiêm chủng <b>trong một tài khoản</b>
            </>
          }
        />
        <div className="lp-feature-list">
          {TINH_NANG.map((t) => (
            <Link key={t.ten} to={t.path} className="lp-feature-row">
              <span
                className="lp-quick-icon"
                style={{ background: 'var(--c-aqua)', width: 42, height: 42, fontSize: 18 }}
              >
                {t.icon}
              </span>
              <div>
                <strong>{t.ten}</strong>
                <small>{t.mo}</small>
              </div>
              <ArrowRightOutlined style={{ color: 'var(--c-chu-phu)' }} />
            </Link>
          ))}
        </div>
      </div>

      <div className="lp-panel" style={{ display: 'flex', flexDirection: 'column', gap: 18 }}>
        <Flex justify="space-between" align="flex-start" gap={16}>
          <h2 className="lp-h2" style={{ margin: 0 }}>
            Tư vấn <b>trực tuyến</b>
          </h2>
          <span className="lp-quick-icon" style={{ background: '#fff', fontSize: 24 }}>
            <CommentOutlined />
          </span>
        </Flex>
        <img className="lp-panel-photo" src="/images/tu-van-bac-si.jpg" alt="Bác sĩ tư vấn cho người dân" />
        <p className="lp-lead">
          Thắc mắc về lịch tiêm, phản ứng sau tiêm hay cách đặt lịch? Nhắn tin để được nhân viên y tế của hệ thống hỗ
          trợ.
        </p>
        <div style={{ background: '#fff', borderRadius: 20, padding: '6px 18px' }}>
          {[
            ['Tư vấn lịch tiêm theo hồ sơ của bạn', <ScheduleOutlined key="a" />],
            ['Giải đáp phản ứng sau tiêm', <AlertOutlined key="b" />],
            ['Hướng dẫn đặt lịch, đổi lịch', <CalendarOutlined key="c" />],
          ].map(([ten, icon]) => (
            <div key={ten as string} className="lp-check">
              <span className="lp-check-icon">{icon}</span>
              <span style={{ paddingTop: 3 }}>{ten}</span>
            </div>
          ))}
        </div>
        <Button
          type="primary"
          size="large"
          shape="round"
          style={{ alignSelf: 'flex-start' }}
          onClick={() => navigate(PATHS.TU_VAN)}
        >
          Bắt đầu trò chuyện
        </Button>
      </div>
    </section>
  )
}

// ---------------- Cam kết ----------------

const CAM_KET = [
  'Khám sàng lọc bởi bác sĩ trước mỗi lần tiêm',
  'Tự động kiểm tra độ tuổi, mũi thứ và khoảng cách giữa các mũi',
  'Vaccine rõ nguồn gốc, quản lý theo lô và hạn sử dụng',
  'Theo dõi tối thiểu 30 phút sau tiêm, ghi nhận mọi phản ứng',
  'Sổ tiêm điện tử lưu trọn đời, xem lại mọi lúc',
]

function CamKet() {
  return (
    <section className="lp-commit">
      <div className="lp-panel">
        <SectionHead
          left
          eyebrow="An toàn là trên hết"
          title={
            <>
              Cam kết <b>tiêm chủng an toàn</b>
            </>
          }
          lead="Quy trình được chuẩn hóa theo hướng dẫn của Bộ Y tế và được hệ thống kiểm soát ở từng bước."
        />
        {CAM_KET.map((c) => (
          <div key={c} className="lp-check">
            <span className="lp-check-icon">
              <CheckOutlined />
            </span>
            <span style={{ paddingTop: 3 }}>{c}</span>
          </div>
        ))}
      </div>
      <div className="lp-mosaic">
        <div className="lp-photo tall" style={{ backgroundImage: 'url(/images/kham-cho-be.jpg)', gridRow: 'span 2' }}>
          <span>Chăm sóc tận tình cho trẻ</span>
        </div>
        <div className="lp-photo" style={{ backgroundImage: 'url(/images/ong-tiem-lo-vaccine.jpg)' }}>
          <span>Đúng liều</span>
        </div>
        <div className="lp-photo" style={{ backgroundImage: 'url(/images/lo-vaccine.jpg)' }}>
          <span>Quản lý theo lô</span>
        </div>
        <div
          className="lp-photo"
          style={{ backgroundImage: 'url(/images/bac-si-kham-tai-nha.jpg)', gridColumn: 'span 2' }}
        >
          <span>Khám sàng lọc trước tiêm</span>
        </div>
        <div
          className="lp-photo"
          style={{ backgroundImage: 'url(/images/tiem-chung-cong-dong.jpg)', gridColumn: 'span 2' }}
        >
          <span>Tiêm chủng mở rộng tại phường</span>
        </div>
        <div className="lp-tile" style={{ background: 'var(--c-vang)' }}>
          <BellOutlined />
          Nhắc lịch mũi tiếp theo
        </div>
      </div>
    </section>
  )
}

// ---------------- Đợt TCMR ----------------

function DotSapToi() {
  const { data, isLoading } = useDotDangMo()
  const ds = (data ?? []).slice(0, 3)
  return (
    <section>
      <SectionHead
        eyebrow="Miễn phí theo chương trình quốc gia"
        title={
          <>
            Đợt <b>tiêm chủng mở rộng</b> sắp diễn ra
          </>
        }
        lead="Đăng nhập để biết mũi nào của con bạn đã đến hạn và đăng ký tham gia đợt tiêm tại trạm y tế phường."
      />
      {isLoading ? (
        <Skeleton active />
      ) : ds.length === 0 ? (
        <Empty description="Hiện chưa có đợt tiêm nào đang mở đăng ký" />
      ) : (
        <div className="lp-cards-3">
          {ds.map((d) => (
            <div key={d.maDot} className="lp-card">
              <Tag color="green" style={{ alignSelf: 'flex-start', margin: 0 }}>
                Còn {d.conLai}/{d.soLuongToiDa} chỗ
              </Tag>
              <h3>{d.tenDot}</h3>
              <span className="lp-card-line">
                <EnvironmentOutlined />
                {d.tenCoSo}
              </span>
              <span className="lp-card-line">
                <CalendarOutlined />
                {formatNgay(d.ngayBatDau)}
                {d.ngayKetThuc !== d.ngayBatDau && ` – ${formatNgay(d.ngayKetThuc)}`} · {formatGio(d.gioBatDau)}–
                {formatGio(d.gioKetThuc)}
              </span>
              <span className="lp-card-line">
                <TeamOutlined />
                Độ tuổi: {formatDoTuoi(d.doTuoiTuThang, d.doTuoiDenThang)}
              </span>
              <Flex wrap gap={4}>
                {d.vaccine.map((v) => (
                  <Tag key={v.maVaccine} style={{ margin: 0 }}>
                    {v.tenVaccine}
                  </Tag>
                ))}
              </Flex>
            </div>
          ))}
        </div>
      )}
      <Flex justify="center" style={{ marginTop: 24 }}>
        <Link to={PATHS.DOT_TIEM}>
          <Button shape="round" size="large">
            Xem tất cả đợt tiêm <ArrowRightOutlined />
          </Button>
        </Link>
      </Flex>
    </section>
  )
}

// ---------------- Cơ sở ----------------

function CoSo() {
  const { data, isLoading } = useTrangChu()
  return (
    <section id="co-so" style={{ scrollMarginTop: 90 }}>
      <div className="lp-banner-dn">
        <span className="lp-eyebrow">Mạng lưới cơ sở</span>
        <h2 className="lp-h2">
          Cơ sở <b>tiêm chủng</b> tại Đà Nẵng
        </h2>
        <p className="lp-lead">
          {data ? `${data.soCoSo} cơ sở đang hoạt động. ` : ''}Trung tâm tiêm chủng phục vụ tiêm dịch vụ; trạm y tế
          phường tổ chức các đợt tiêm chủng mở rộng.
        </p>
      </div>
      {isLoading ? (
        <Skeleton active />
      ) : (
        <div className="lp-cards-3">
          {(data?.dsCoSo ?? []).map((c) => (
            <div key={c.maCoSo} className="lp-card">
              <Tag color={c.laTramYTe ? 'green' : 'cyan'} style={{ alignSelf: 'flex-start', margin: 0 }}>
                {c.laTramYTe ? 'Trạm y tế · Tiêm chủng mở rộng' : 'Trung tâm · Tiêm dịch vụ'}
              </Tag>
              <h3>{c.tenCoSo}</h3>
              <span className="lp-card-line">
                <EnvironmentOutlined />
                {c.diaChi}
              </span>
              {c.gioLamViec && (
                <span className="lp-card-line">
                  <ClockCircleOutlined />
                  {c.gioLamViec}
                </span>
              )}
              {c.soDienThoai && (
                <span className="lp-card-line">
                  <PhoneOutlined />
                  {c.soDienThoai}
                </span>
              )}
            </div>
          ))}
        </div>
      )}
    </section>
  )
}

// ---------------- Hỏi đáp ----------------

const HOI_DAP = [
  {
    hoi: 'Tôi cần chuẩn bị gì khi đi tiêm?',
    dap: 'Mang theo sổ tiêm chủng (nếu có) hoặc giấy tờ tùy thân, ăn uống đầy đủ trước khi tiêm và báo cho bác sĩ tiền sử dị ứng, bệnh lý đang mắc hoặc phản ứng ở lần tiêm trước.',
  },
  {
    hoi: 'Đặt lịch xong có phải chờ duyệt không?',
    dap: 'Không. Đặt xong là có lịch hẹn ngay – đặt được cả trong ngày hôm nay; đến đúng ngày, bạn đưa mã phiếu cho lễ tân để check-in. Hệ thống nhắc lịch trước ngày hẹn. Nếu không đến, lịch hẹn tự chuyển sang quá hạn và tiền đã trả online được hoàn lại.',
  },
  {
    hoi: 'Tôi có thể đổi lịch hoặc hủy phiếu không?',
    dap: 'Có, trước khi đến cơ sở (kể cả trong ngày hẹn) bạn có thể đổi sang khung giờ khác hoặc hủy lịch trong mục “Phiếu đăng ký của tôi”. Tiền đã thanh toán online sẽ được hoàn lại khi hủy.',
  },
  {
    hoi: 'Tôi không có tài khoản, đến tiêm trực tiếp được không?',
    dap: 'Được. Lễ tân sẽ tạo hồ sơ và đăng ký ngay tại quầy. Phiếu tiêm có in mã liên kết – sau này bạn tạo tài khoản trên website và dùng mã đó (hoặc số định danh) để nhận lại toàn bộ sổ tiêm.',
  },
  {
    hoi: 'Tiêm chủng mở rộng có mất phí không?',
    dap: 'Không. Vaccine trong chương trình tiêm chủng mở rộng được Nhà nước cấp miễn phí cho trẻ em và phụ nữ có thai theo lịch tiêm chủng quốc gia.',
  },
  {
    hoi: 'Khi nào tôi thanh toán tiền tiêm dịch vụ?',
    dap: 'Sau khi bác sĩ khám sàng lọc, bạn thanh toán tại quầy thu ngân cho những mũi được chỉ định tiêm. Mũi bị tạm hoãn hoặc chống chỉ định sẽ không tính tiền.',
  },
  {
    hoi: 'Vì sao phải ở lại theo dõi 30 phút sau tiêm?',
    dap: 'Phần lớn phản ứng nặng (như sốc phản vệ) xảy ra trong 30 phút đầu. Điều dưỡng theo dõi và ghi nhận để xử trí kịp thời; sau đó bạn vẫn nên theo dõi tại nhà 24–48 giờ.',
  },
]

function HoiDap() {
  return (
    <section id="hoi-dap" className="lp-faq" style={{ scrollMarginTop: 90 }}>
      <SectionHead
        left
        eyebrow="Hỏi đáp"
        title={
          <>
            Câu hỏi <b>thường gặp</b>
          </>
        }
        lead="Chưa tìm thấy câu trả lời? Hãy nhắn tin cho chúng tôi trong mục Tư vấn."
      />
      <Collapse
        accordion
        size="large"
        expandIconPlacement="end"
        defaultActiveKey={['0']}
        items={HOI_DAP.map((x, i) => ({
          key: String(i),
          label: <strong>{x.hoi}</strong>,
          children: (
            <p className="lp-lead" style={{ fontSize: 15 }}>
              {x.dap}
            </p>
          ),
          style: { marginBottom: 10, background: '#fff', borderRadius: 16, border: '1px solid var(--c-vien)' },
        }))}
        bordered={false}
        style={{ background: 'transparent' }}
      />
    </section>
  )
}

function KeuGoi() {
  const navigate = useNavigate()
  return (
    <section className="lp-cta co-anh">
      <div>
        <span className="lp-eyebrow">Bắt đầu ngay hôm nay</span>
        <h2 className="lp-h2" style={{ margin: '14px 0 10px' }}>
          Chủ động lịch tiêm cho <b>cả gia đình</b>
        </h2>
        <p className="lp-lead" style={{ marginBottom: 24 }}>
          Tạo tài khoản miễn phí để có sổ tiêm điện tử, nhận nhắc lịch và đặt lịch tiêm chỉ trong vài phút.
        </p>
        <Flex gap={12} wrap>
          <Button type="primary" size="large" shape="round" onClick={() => navigate(PATHS.DANG_KY)}>
            Tạo tài khoản
          </Button>
          <Button size="large" shape="round" onClick={() => navigate(PATHS.VACCINE)}>
            Tra cứu vaccine
          </Button>
        </Flex>
      </div>
      <img className="lp-cta-img" src="/images/cta-me-va-be.jpg" alt="Mẹ đưa bé đi tiêm chủng" />
    </section>
  )
}

export default function HomePage() {
  const { data: tongQuan } = useTrangChu()
  const { hash } = useLocation()

  // Liên kết dạng /#co-so: cuộn tới mục sau khi trang hiển thị
  useEffect(() => {
    if (hash) document.getElementById(hash.slice(1))?.scrollIntoView({ behavior: 'smooth' })
  }, [hash])

  return (
    <div className="lp">
      <div>
        <HeroSection tongQuan={tongQuan} />
        <QuickActions />
      </div>
      <VaccineTheoBenh />
      <QuyTrinh />
      <VaccineTheoTuoi />
      <TinhNang />
      <CamKet />
      <DotSapToi />
      <CoSo />
      <HoiDap />
      <KeuGoi />
    </div>
  )
}
