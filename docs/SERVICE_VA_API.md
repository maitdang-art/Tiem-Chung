# Service và API của hệ thống tiêm chủng Đà Nẵng

Tài liệu liệt kê **từng service (tầng nghiệp vụ)**: chức năng, quy tắc nghiệp vụ quan trọng, và **các API** gọi tới service đó.
Danh sách được trích trực tiếp từ code (`TiemChung.Application/Services/<Module>`, `TiemChung.Api/Controllers/Api`).

**Cách đọc**

- Mọi API trả về khung `{ statusCode, success, message, data }`; lỗi trả `{ success: false, message, statusCode, errors? }`.
- Cột **Quyền**: *Công khai* = không cần đăng nhập; *Đăng nhập* = vai trò nào cũng được; còn lại là vai trò cụ thể
  (Người dân, Lễ tân, Bác sĩ, Điều dưỡng, Quản trị). Phân quyền kiểm tra bằng JWT (`[Authorize(Roles = …)]`).
- Mã lỗi nghiệp vụ: 400 dữ liệu sai · 401 chưa đăng nhập · 403 không có quyền · 404 không tìm thấy (cũng dùng khi truy cập
  dữ liệu của người khác, để không lộ dữ liệu đó có tồn tại) · 409 xung đột trạng thái (hết chỗ, đã tồn tại…) · 429 gọi quá nhanh.
- Tài liệu API tương tác (thử gọi trực tiếp): `http://localhost:5111/scalar` khi chạy backend ở môi trường Development.

## Mục lục

0. [Mã khóa chính có ý nghĩa](#0-mã-khóa-chính-có-ý-nghĩa) – bảng mẫu mã từng bảng
1. [Xác thực & tài khoản](#1-xác-thực--tài-khoản) – AuthService
2. [Hồ sơ người tiêm & Rule Engine](#2-hồ-sơ-người-tiêm--rule-engine) – HoSoService, LichTiemRuleEngine, TraCuuHoSoService
3. [Danh mục & quản trị hệ thống](#3-danh-mục--quản-trị-hệ-thống) – VaccineService, DanhMucService, CoSoService, QuanLyKhungGioService, QuanLyKhoService, QuanLyTaiKhoanService, ThongKeService, QuanLyPhieuService
4. [Đặt lịch dịch vụ & thanh toán](#4-đặt-lịch-dịch-vụ--thanh-toán) – GioTiemService, DatLichService, PhieuCuaToiService, ThanhToanOnlineService
5. [Quy trình tại cơ sở](#5-quy-trình-tại-cơ-sở) – TiepNhanService, ThuNganService, KhamSangLocService, TiemChungService
6. [Tiêm chủng mở rộng (TCMR)](#6-tiêm-chủng-mở-rộng-tcmr) – ChuongTrinhService, LichTcmrService, DotTiemService, MoiTiemService, DieuKienTcmrService, DangKyTcmrService
7. [Thông báo & nhắc lịch](#7-thông-báo--nhắc-lịch) – ThongBaoService, NhacLichService
8. [Chat & AI](#8-chat--ai) – TroChuyenService, HoTroTuVanService, TroLyAiService, KhoTriThucService, GiaiThichLichService, TaiLieuAiService, CauHinhAiService
9. [Dịch vụ hạ tầng (Infrastructure)](#9-dịch-vụ-hạ-tầng-infrastructure)
10. [Sự kiện thời gian thực (SignalR)](#10-sự-kiện-thời-gian-thực-signalr)
11. [Vòng đời trạng thái phiếu](#11-vòng-đời-trạng-thái-phiếu)

---

## 0. Mã khóa chính có ý nghĩa

Mọi `{id}` trên đường dẫn API là mã có ý nghĩa (không còn UUID), vd. `GET /api/vaccine/DV-6T1-SAN-01`,
`POST /api/thu-ngan/PDK-DV-261113-003/thu-tien`. Service không tự gán mã: mã được sinh khi lưu
(`SinhMaKhoaChinhInterceptor` + `QuyTacMaKhoaChinh`). Số đơn của phiếu và số hóa đơn chính là mã khóa chính.

**Nguyên tắc đặt mã**

1. Chữ in hoa, không dấu; các phần cách nhau bằng dấu gạch ngang `-`.
2. Chỉ ghép **dữ liệu không đổi** của bản ghi (cơ sở, vaccine, ngày tạo…), không ghép dữ liệu có thể sửa (tên, giá, trạng thái).
3. Mã bảng con **chứa nguyên mã bảng cha**, nên nhìn mã là biết bản ghi thuộc về đâu.
4. Phần số thứ tự (STT) lấy từ bảng đếm `BoDemMa` (bảng kỹ thuật, không có trên ERD), tăng nguyên tử bằng
   `INSERT … ON CONFLICT DO UPDATE … RETURNING` nên hai người đặt lịch cùng lúc không bị trùng mã.
5. Mã được sinh tự động khi lưu (lớp `SinhMaKhoaChinhInterceptor` + `QuyTacMaKhoaChinh` ở
   `TiemChung.Infrastructure/Data/MaKhoa`). Vì mã chứa dữ liệu nên hệ thống **không cho sửa** các trường nằm trong mã
   (hãng / chương trình của vaccine; vaccine / mũi của lịch TCMR; cơ sở / tháng bắt đầu của đợt tiêm). Muốn đổi thì tạo bản ghi mới.
6. Bảng trung gian nhiều – nhiều (`vaccineNhomBenh`, `dotTiemVaccine`, `danhSachDangKy`…) dùng khóa chính ghép từ 2 mã cha.

| Bảng | Mẫu mã | Ví dụ | Đọc mã |
|---|---|---|---|
| vaiTro | viết tắt vai trò | `QTV`, `LT`, `BS`, `DD`, `ND` | Quản trị viên, lễ tân – thu ngân, bác sĩ, điều dưỡng, người dân |
| chuongTrinhTiemChung | `MR` / `DV` | `MR` | Tiêm chủng mở rộng / dịch vụ |
| nhomBenh | viết tắt tên bệnh | `VGB`, `SOI`, `HG`, `CUM` | Viêm gan B, sởi, ho gà, cúm |
| hangSanXuat | viết tắt tên hãng | `SAN`, `GSK`, `MSD`, `PFI` | Sanofi, GSK, MSD, Pfizer |
| phuongXa | mã đơn vị hành chính 5 số (không tự sinh) | `20242`, `20209` | Phường Hải Châu, Phường Thanh Khê (94 đơn vị sau sắp xếp 1/7/2025) |
| coSoYTe | `{TT/TYT}-{viết tắt phường/xã}-{STT}` | `TT-HC-01`, `TYT-TK-01` | Trung tâm số 1 ở phường Hải Châu; trạm y tế số 1 ở phường Thanh Khê |
| taiKhoan | `{ND/NV}-{STT 5 số}` | `ND-00001`, `NV-00003` | Người dân / nhân viên |
| hoSoBenhNhan | `{mã tài khoản}-H{STT}` / `HS-{yyMMdd}-{STT}` | `ND-00001-H02`, `HS-261114-0003` | Hồ sơ thứ 2 của tài khoản ND-00001; hồ sơ lễ tân tạo tại quầy (chưa có tài khoản) – giữ nguyên mã khi được liên kết |
| vaccine | `{chương trình}-{loại}-{hãng}-{STT}` | `DV-6T1-SAN-01`, `MR-VGB-VAB-01` | Vaccine dịch vụ 6 trong 1 của Sanofi; vaccine TCMR viêm gan B của Vabiotech. Loại = mã bệnh nếu phòng 1 bệnh, `nT1` nếu phòng n bệnh |
| phacDoTiem / lichTiemChuongTrinh | `{mã vaccine}-M{mũi}` | `DV-6T1-SAN-01-M3` | Mũi 3 của vaccine đó |
| loVaccine | `{cơ sở}-{vaccine}-{yyMM nhập}-{STT}` | `TT-HC-01-DV-6T1-SAN-01-2611-01` | Lô 6 trong 1 thứ nhất nhập tại TT Hải Châu tháng 11/2026 |
| khungGio | `{cơ sở}-{yyMMdd}-{HHmm}` | `TT-HC-01-261114-0730` | Khung 7h30 ngày 14/11/2026 tại TT Hải Châu |
| dotTiemChung | `DOT-{cơ sở}-{yyMM bắt đầu}-{STT}` | `DOT-TYT-TK-01-2611-01` | Đợt TCMR thứ 1 tháng 11/2026 ở TYT Thanh Khê |
| moiTiem | `MT-{mã đợt}-{STT 4 số}` | `MT-DOT-TYT-TK-01-2611-01-0007` | Lời mời thứ 7 của đợt đó |
| phieuDangKy | `PDK-{DV/MR}-{yyMMdd}-{STT 3 số}` | `PDK-DV-261113-003` | Phiếu dịch vụ thứ 3 đặt ngày 13/11/2026 (cũng là **số đơn**) |
| chiTietPhieuDangKy | `{mã phiếu}-{mã vaccine}` | `PDK-DV-261113-003-DV-TH-SAN-01` | Mũi Typhim Vi trong phiếu đó |
| thanhToan | `{mã phiếu}-{VNP/TM/CK/THE}-{lần}` | `PDK-DV-261113-003-TM-1` | Lần thu tiền mặt thứ 1 của phiếu |
| hoaDon | `HD-{yyMMdd}-{STT}` | `HD-261113-001` | Hóa đơn thứ 1 ngày 13/11/2026 (cũng là **số hóa đơn**) |
| khamSangLoc | `{mã phiếu}-KSL-{lần}` | `PDK-DV-261113-003-KSL-1` | Lần khám sàng lọc thứ 1 của phiếu |
| lichSuTiem | `{mã hồ sơ}-{mã vaccine}-M{mũi}` | `ND-00001-H01-DV-TH-SAN-01-M1` | Hồ sơ đó đã tiêm mũi 1 Typhim Vi |
| theoDoiSauTiem | `{mã lịch sử}-TD` | `ND-00001-H01-DV-TH-SAN-01-M1-TD` | Theo dõi sau mũi tiêm đó |
| thongBao | `TB-{loại}-{yyMMdd}-{STT}` | `TB-DUYET-261113-0001` | Loại: NHAC, MOI, DUYET, DANDO, PHIEU, HOTRO, HT |
| nhatKyEmail | `EM-{yyMMdd}-{STT 4 số}` | `EM-261124-0042` | Email thứ 42 xếp vào hàng đợi trong ngày |
| cuocTroChuyen / tinNhan | `CHAT-{yyMMdd}-{STT}` / `{mã cuộc}-{ND/AI/NV}-{STT}` | `CHAT-261113-002-AI-005` | Tin thứ 5 trong cuộc, do AI gửi |
| ketQuaGoiYLich | `{mã hồ sơ}-GY-{yyMMdd}-{STT}` | `ND-00001-H02-GY-261113-01` | Lần gợi ý lịch đầu tiên trong ngày cho hồ sơ |
| taiLieuAi / cauHinhAi | `TL-{PL/YK/VC/FAQ}-{STT}` / `AI-{STT}` | `TL-FAQ-004`, `AI-01` | Tài liệu AI loại FAQ thứ 4; cấu hình AI số 1 |
| xacThucOtp / refreshToken | `OTP-{yyMMdd}-{STT}` / `RT-{yyMMdd}-{STT}` | `OTP-261113-0012` | Mã kỹ thuật, không hiển thị cho người dùng |

## 1. Xác thực & tài khoản

### AuthService
Đăng ký, đăng nhập, phiên làm việc (JWT + refresh token), OTP, mật khẩu, thông tin cá nhân.

| Hàm | Chức năng / quy tắc |
|---|---|
| `DangNhapAsync` | Đăng nhập bằng **SĐT, email hoặc CCCD** + mật khẩu (so bằng BCrypt). Tài khoản bị khóa → 403; chưa kích hoạt OTP → 403 kèm hướng dẫn. Trả access token (15 phút) + refresh token (7 ngày). |
| `LamMoiTokenAsync` | Đổi refresh token lấy access token mới. **Xoay vòng**: token cũ bị hủy ngay. Kiểm tra cả hạn tuyệt đối và hạn không hoạt động (120 phút). |
| `DangXuatAsync` | Xóa refresh token của thiết bị hiện tại. |
| `DangKyAsync` | Tạo tài khoản **người dân** trạng thái CHUA_KICH_HOAT, chống trùng SĐT/email (409), gửi **OTP 6 số** qua email (hiệu lực 5 phút). |
| `GuiLaiOtpKichHoatAsync` | Gửi lại OTP; giới hạn **60 giây/lần** (429). |
| `XacThucOtpAsync` | Đúng OTP → tài khoản HOAT_DONG và đăng nhập luôn. OTP chỉ dùng 1 lần. |
| `QuenMatKhauAsync` / `DatLaiMatKhauAsync` | Gửi OTP đặt lại mật khẩu → đặt mật khẩu mới, **đăng xuất mọi thiết bị**. |
| `DoiMatKhauAsync` | Đổi mật khẩu khi biết mật khẩu cũ, đăng xuất mọi thiết bị. |
| `LayThongTinAsync` / `CapNhatThongTinAsync` | Xem / sửa họ tên, email, CCCD của chính mình. |

> Refresh token chỉ lưu **bản băm SHA-256** trong CSDL – lộ CSDL cũng không dùng được token.

| API | Quyền | Mô tả |
|---|---|---|
| `POST /api/auth/dang-nhap` | Công khai | Đăng nhập |
| `POST /api/auth/lam-moi-token` | Công khai | Làm mới token |
| `POST /api/auth/dang-xuat` | Công khai | Đăng xuất |
| `POST /api/auth/dang-ky` | Công khai | Đăng ký người dân |
| `POST /api/auth/gui-lai-otp` | Công khai | Gửi lại OTP kích hoạt |
| `POST /api/auth/xac-thuc-otp` | Công khai | Kích hoạt tài khoản |
| `POST /api/auth/quen-mat-khau` | Công khai | Gửi OTP quên mật khẩu |
| `POST /api/auth/dat-lai-mat-khau` | Công khai | Đặt lại mật khẩu bằng OTP |
| `GET /api/auth/toi` | Đăng nhập | Thông tin tài khoản đang đăng nhập |
| `PUT /api/auth/toi` | Đăng nhập | Cập nhật thông tin cá nhân |
| `PUT /api/auth/doi-mat-khau` | Đăng nhập | Đổi mật khẩu |

---

## 2. Hồ sơ người tiêm & Rule Engine

### HoSoService
Hồ sơ **người được tiêm** của tài khoản (bản thân, con, cha mẹ…). Một tài khoản quản lý nhiều hồ sơ. Hồ sơ thuộc về người tiêm: hồ sơ lễ tân tạo **tại quầy** chưa có tài khoản, người dân **liên kết** về sau.

| Hàm | Chức năng / quy tắc |
|---|---|
| `LayCuaToiAsync` | Danh sách hồ sơ của tôi, hồ sơ "bản thân" đứng đầu, kèm **tuổi tính theo tháng**. |
| `LayAsync` | Chi tiết một hồ sơ. |
| `TaoAsync` / `CapNhatAsync` | Kiểm tra ngày sinh không ở tương lai; mỗi tài khoản chỉ **một hồ sơ "bản thân"** (409). **Số định danh** không trùng (409; trùng hồ sơ tạo tại quầy thì hướng dẫn dùng "Liên kết hồ sơ"). Không đổi ngày sinh khi hồ sơ đã có lịch sử tiêm. |
| `LienKetAsync` | Nhận hồ sơ tạo tại quầy về tài khoản, **giữ nguyên sổ tiêm**: tìm theo số định danh hoặc mã liên kết; **ngày sinh phải khớp**; chỉ có số định danh thì SĐT tài khoản phải trùng SĐT người liên hệ (403 → yêu cầu mã liên kết). Các phiếu tại quầy của hồ sơ chuyển về tài khoản. |
| `XoaAsync` | Chỉ xóa được hồ sơ **chưa có phiếu và chưa có lịch sử tiêm** (409); xóa kèm giỏ của hồ sơ. |
| `SoTiemAsync` | **Sổ tiêm chủng điện tử**: các mũi đã tiêm (vaccine, mũi, số lô, cơ sở, vị trí, ngày hẹn mũi tiếp). |
| `LichDeXuatAsync` | Lịch tiêm đề xuất = lịch TCMR + mũi tiếp theo của vaccine dịch vụ đang tiêm dở (gọi Rule Engine). |
| `KiemTraQuyenAsync` | Người dân chỉ xem được hồ sơ của mình (hồ sơ người khác → 404); nhân viên/quản trị xem được mọi hồ sơ. Các module khác gọi hàm này để kiểm tra quyền. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/ho-so` | Đăng nhập | Hồ sơ của tôi |
| `GET /api/ho-so/{id}` | Đăng nhập | Chi tiết hồ sơ |
| `POST /api/ho-so` | Đăng nhập | Thêm hồ sơ |
| `POST /api/ho-so/lien-ket` | Đăng nhập | Liên kết hồ sơ tạo tại quầy `{soDinhDanh?, maLienKet?, ngaySinh, quanHe}` |
| `PUT /api/ho-so/{id}` | Đăng nhập | Sửa hồ sơ |
| `DELETE /api/ho-so/{id}` | Đăng nhập | Xóa hồ sơ |
| `GET /api/ho-so/{id}/so-tiem` | Đăng nhập | Sổ tiêm chủng |
| `GET /api/ho-so/{id}/lich-de-xuat` | Đăng nhập | Lịch tiêm đề xuất (Rule Engine) |

### LichTiemRuleEngine (không có API riêng – các service khác dùng)
**Bộ luật lịch tiêm**: áp quy tắc cố định (lịch TCMR quốc gia, phác đồ từng vaccine, độ tuổi) lên dữ liệu thật
(ngày sinh, lịch sử tiêm). Mọi quyết định "được tiêm / chưa được tiêm / tiêm mũi mấy / hẹn ngày nào" đều đi qua đây;
AI chỉ **giải thích** kết quả của Rule Engine.

| Hàm | Chức năng / quy tắc |
|---|---|
| `LichTcmrAsync` | Với từng dòng của lịch TCMR quốc gia, xếp trạng thái: **Đã tiêm** / **Đến hạn** (đủ tuổi và đủ khoảng cách mũi trước) / **Quá hạn** (đến hạn hơn 30 ngày chưa tiêm) / **Chưa đến hạn**; kèm ngày dự kiến. |
| `MuiTiepTheoDichVuAsync` | Với vaccine dịch vụ đang tiêm dở phác đồ: mũi kế tiếp, ngày sớm nhất được tiêm, trạng thái. |
| `KiemTraAsync` | Kiểm tra trước khi cho vào giỏ / đặt lịch / khám: **chưa đủ tuổi** (kèm ngày sớm nhất), **quá tuổi bắt đầu**, **chưa đủ khoảng cách mũi**, **đã tiêm đủ phác đồ**, vaccine ngừng cung cấp. Trả về mũi thứ mấy. |
| `TinhNgayHenMuiTiepAsync` | Sau khi tiêm: ngày hẹn mũi tiếp = ngày tiêm + khoảng cách phác đồ (không sớm hơn tuổi tối thiểu); `null` nếu hết phác đồ. |

> ⚠️ **Lỗi đã biết, chưa sửa**: `LichTcmrAsync` đang tính một mũi cho mọi dòng lịch có cùng bệnh (vd. tiêm 5 trong 1 bị tính luôn
> là đã tiêm "Viêm gan B sơ sinh" và "DPT nhắc lại"). Hướng sửa: vaccine TCMR chỉ tính cho đúng loạt mũi của nó; vaccine dịch vụ
> chỉ thay thế khi phòng đủ bệnh và tiêm đúng độ tuổi của loạt; mũi sơ sinh không có thay thế.

### TraCuuHoSoService
| Hàm | Chức năng / quy tắc |
|---|---|
| `TimKiemAsync` | Nhân viên tìm hồ sơ (mọi cơ sở) theo họ tên người tiêm, SĐT chủ tài khoản hoặc CCCD. **Từ khóa rỗng trả rỗng** – không cho liệt kê toàn bộ dữ liệu người dân. Xem chi tiết dùng lại các API `/api/ho-so/{id}`. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tra-cuu-ho-so?filter=` | Lễ tân, Bác sĩ, Điều dưỡng | Tìm hồ sơ |

---

## 3. Danh mục & quản trị hệ thống

### VaccineService
Danh mục vaccine: tra cứu công khai và quản trị.

| Hàm | Chức năng / quy tắc |
|---|---|
| `TimKiemAsync` | Tìm theo tên vaccine/tên bệnh, lọc theo nhóm bệnh, chương trình (TCMR/dịch vụ), **tuổi người tiêm (tháng)**; chỉ vaccine đang cung cấp; phân trang. |
| `LayChiTietAsync` | Chi tiết công khai: hãng, xuất xứ, bệnh phòng, độ tuổi, **phác đồ từng mũi**, chống chỉ định, giá. Vaccine đã ngừng → 404. |
| `LayDanhSachQuanTriAsync` / `LayChiTietQuanTriAsync` | Như trên nhưng gồm cả vaccine đã ngừng. |
| `TaoAsync` / `CapNhatAsync` | Lưu vaccine + **nhóm bệnh** + **phác đồ** (thay toàn bộ); số mũi = số dòng phác đồ. |
| `DoiTrangThaiAsync` | Ngừng / mở lại cung cấp. |
| `XoaAsync` | Chỉ xóa được vaccine **chưa từng được dùng** (phiếu, lô, lịch sử…); còn lại 409 – phải "ngừng" thay vì xóa. |
| `CapNhatHinhAnhAsync` | Tải ảnh jpg/png/webp ≤ 2 MB, xóa ảnh cũ. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/vaccine` | Công khai | Tìm kiếm vaccine |
| `GET /api/vaccine/{id}` | Công khai | Chi tiết vaccine |
| `GET /api/quan-tri/vaccine` | Quản trị | Danh sách quản trị |
| `GET /api/quan-tri/vaccine/{id}` | Quản trị | Chi tiết quản trị |
| `POST /api/quan-tri/vaccine` | Quản trị | Thêm vaccine |
| `PUT /api/quan-tri/vaccine/{id}` | Quản trị | Sửa vaccine |
| `PUT /api/quan-tri/vaccine/{id}/trang-thai` | Quản trị | Ngừng / mở cung cấp |
| `DELETE /api/quan-tri/vaccine/{id}` | Quản trị | Xóa vaccine |
| `POST /api/quan-tri/vaccine/{id}/hinh-anh` | Quản trị | Tải ảnh (multipart) |

### DanhMucService
Nhóm bệnh, hãng sản xuất, chương trình tiêm chủng.

| Hàm | Chức năng / quy tắc |
|---|---|
| `LayNhomBenhAsync` / `LayHangSanXuatAsync` / `LayChuongTrinhAsync` | Danh mục dùng cho bộ lọc và form. |
| `TaoHang/CapNhatHang/XoaHangAsync` | Trùng tên → 409; còn vaccine thuộc hãng thì không xóa (409). |
| `TaoNhomBenh/CapNhatNhomBenh/XoaNhomBenhAsync` | Trùng tên → 409; nhóm bệnh đang gắn vaccine thì không xóa (409). |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/danh-muc/nhom-benh` | Công khai | Nhóm bệnh |
| `GET /api/danh-muc/hang-san-xuat` | Công khai | Hãng sản xuất |
| `GET /api/danh-muc/chuong-trinh` | Công khai | Chương trình đang áp dụng |
| `POST /api/quan-tri/hang-san-xuat` | Quản trị | Thêm hãng |
| `PUT /api/quan-tri/hang-san-xuat/{id}` | Quản trị | Sửa hãng |
| `DELETE /api/quan-tri/hang-san-xuat/{id}` | Quản trị | Xóa hãng |
| `POST /api/quan-tri/nhom-benh` | Quản trị | Thêm nhóm bệnh |
| `PUT /api/quan-tri/nhom-benh/{id}` | Quản trị | Sửa nhóm bệnh |
| `DELETE /api/quan-tri/nhom-benh/{id}` | Quản trị | Xóa nhóm bệnh |

### CoSoService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDangHoatDongAsync` | Cơ sở đang hoạt động (công khai). |
| `LayTatCaAsync` | Mọi cơ sở, kể cả đã ngừng (quản trị). |
| `TaoAsync` / `CapNhatAsync` / `DoiTrangThaiAsync` | Thêm, sửa, ngừng/mở cơ sở. Bắt buộc chọn **phường/xã** (`maPhuongXa`) – với trạm y tế đây là địa bàn quản lý TCMR. |
| `XoaAsync` | Chỉ xóa cơ sở chưa có dữ liệu (nhân viên, khung giờ, kho, phiếu…), còn lại 409. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/co-so` | Công khai | Cơ sở đang hoạt động |
| `GET /api/phuong-xa` | Công khai | Danh mục 94 phường/xã Đà Nẵng (`PhuongXaService`, trình duyệt lưu đệm 1 ngày) |
| `GET /api/quan-tri/co-so` | Quản trị | Tất cả cơ sở |
| `POST /api/quan-tri/co-so` | Quản trị | Thêm cơ sở |
| `PUT /api/quan-tri/co-so/{id}` | Quản trị | Sửa cơ sở |
| `PUT /api/quan-tri/co-so/{id}/trang-thai` | Quản trị | Ngừng / mở |
| `DELETE /api/quan-tri/co-so/{id}` | Quản trị | Xóa cơ sở |

### QuanLyKhungGioService
Khung giờ tiêm **dịch vụ** của từng cơ sở (TCMR dùng đợt tiêm, không dùng khung giờ).

| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Khung giờ của một cơ sở trong khoảng ngày (mặc định 7, tối đa 62 ngày), kèm số đã đặt. |
| `TaoAsync` | Tạo một khung; **chồng giờ** với khung có sẵn → 409. |
| `SinhHangLoatAsync` | Sinh hàng loạt theo khoảng ngày + danh sách giờ bắt đầu + thời lượng + sức chứa (+ thứ trong tuần); bỏ qua khung trùng hoặc đã qua. |
| `CapNhatAsync` | Đổi sức chứa – không nhỏ hơn số người đã đặt. |
| `XoaAsync` | Chỉ xóa khung chưa ai đặt. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/khung-gio` | Quản trị | Danh sách khung giờ |
| `POST /api/quan-tri/khung-gio` | Quản trị | Thêm một khung |
| `POST /api/quan-tri/khung-gio/sinh-hang-loat` | Quản trị | Sinh hàng loạt |
| `PUT /api/quan-tri/khung-gio/{id}` | Quản trị | Đổi sức chứa |
| `DELETE /api/quan-tri/khung-gio/{id}` | Quản trị | Xóa khung |

### QuanLyKhoService
Lô vaccine **ở mức phục vụ tiêm chủng** tại từng cơ sở: còn liều không, còn hạn không, mũi tiêm dùng lô nào (truy vết).
Nghiệp vụ kho dược (chứng từ, nhà cung cấp, kiểm kê, chuỗi lạnh) nằm ngoài phạm vi.

| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Lọc theo cơ sở, vaccine, từ khóa, **sắp hết hạn (≤ 30 ngày)**, hết hàng; hạn gần nhất trước. |
| `TraCuuSoLoAsync` | Số lô đã có trong hệ thống → điền sẵn NSX/HSD, quy cách; cho biết sẽ **cộng dồn** vào lô của cơ sở hay tạo lô mới. |
| `NhapLoAsync` | Nhập theo **số đơn vị** (lọ / bơm tiêm…), quy ra liều = số đơn vị × số liều mỗi đơn vị (mặc định theo vaccine, sửa được nếu lô khác quy cách). **Nguồn cấp tự động** theo chương trình (TCMR → Nhà nước cấp). Số lô đã có tại cơ sở → bắt buộc `congDon` (cộng vào lô cũ, cùng quy cách). Cùng vaccine + số lô ở cơ sở khác phải **cùng NSX/HSD** (một mẻ sản xuất). |
| `CapNhatAsync` | Chỉ sửa **ngày** gõ nhầm (NSX, HSD, ngày nhập); số lượng không sửa tay. |
| `BaoHuyLieuAsync` | Báo hủy liều hỏng / vỡ / hết hạn: giảm tồn (UPDATE có điều kiện, không để tồn âm), cộng `soLieuHuy`, ghi nhật ký lý do + người báo. |
| `XoaAsync` | Chỉ xóa lô nhập nhầm (chưa tiêm, chưa hủy liều nào). |
| `LayCanhBaoAsync` | Số lô sắp hết hạn, đã hết hạn còn hàng, hết hàng; vaccine tồn thấp (≤ 20 liều). |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/kho-vaccine` | Quản trị | Danh sách lô |
| `GET /api/quan-tri/kho-vaccine/canh-bao` | Quản trị | Cảnh báo kho |
| `GET /api/quan-tri/kho-vaccine/so-lo?maVaccine&soLo&maCoSo` | Quản trị | Tra cứu số lô |
| `POST /api/quan-tri/kho-vaccine` | Quản trị | Nhập lô `{maVaccine, maCoSo, soLo, ngaySanXuat?, hanSuDung, ngayNhap?, soDonVi, donViTinh?, soLieuMoiDonVi?, congDon}` |
| `PUT /api/quan-tri/kho-vaccine/{id}` | Quản trị | Sửa ngày `{ngaySanXuat?, hanSuDung, ngayNhap}` |
| `POST /api/quan-tri/kho-vaccine/{id}/bao-huy` | Quản trị | Báo hủy liều `{soLieu, lyDo}` |
| `DELETE /api/quan-tri/kho-vaccine/{id}` | Quản trị | Xóa lô nhập nhầm |

### QuanLyTaiKhoanService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` / `LayAsync` | Tìm kiếm, lọc theo vai trò, trạng thái, cơ sở. |
| `TaoAsync` | Tạo tài khoản nhân viên/quản trị (đã kích hoạt); **nhân viên bắt buộc gắn cơ sở**. |
| `CapNhatAsync` | Sửa thông tin, **phân quyền**; đổi vai trò/cơ sở thì buộc đăng nhập lại. Không chuyển qua lại giữa người dân và nhân viên. |
| `KhoaAsync` / `MoKhoaAsync` | Khóa thì **hủy mọi phiên đăng nhập**; quản trị không tự khóa chính mình. |
| `DatLaiMatKhauAsync` | Đặt mật khẩu mới, hủy mọi phiên. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/tai-khoan` | Quản trị | Danh sách tài khoản |
| `GET /api/quan-tri/tai-khoan/{id}` | Quản trị | Chi tiết |
| `POST /api/quan-tri/tai-khoan` | Quản trị | Tạo tài khoản |
| `PUT /api/quan-tri/tai-khoan/{id}` | Quản trị | Sửa / phân quyền |
| `PUT /api/quan-tri/tai-khoan/{id}/khoa` | Quản trị | Khóa |
| `PUT /api/quan-tri/tai-khoan/{id}/mo-khoa` | Quản trị | Mở khóa |
| `PUT /api/quan-tri/tai-khoan/{id}/dat-lai-mat-khau` | Quản trị | Đặt lại mật khẩu |

### ThongKeService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayThongKeAsync` | Trong khoảng ngày (mặc định 30, tối đa 366) và theo cơ sở: **tổng mũi đã tiêm**, số người được tiêm, **phiếu theo trạng thái**, **doanh thu** (thu thành công – hoàn tiền), **mũi tiêm theo ngày** (biểu đồ), **top 10 vaccine**, tỷ lệ **TCMR / dịch vụ**, **phản ứng sau tiêm** theo mức độ, cảnh báo kho. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/thong-ke?tuNgay&denNgay&maCoSo` | Quản trị | Số liệu thống kê |

### QuanLyPhieuService
Quản trị viên theo dõi **mọi phiếu ở mọi cơ sở** (đơn hàng, thanh toán, hoàn tiền).

| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Lọc theo cơ sở, trạng thái, trạng thái thanh toán, loại (dịch vụ/TCMR), khoảng ngày hẹn, từ khóa; kèm số tiền đã thu, đã hoàn. |
| `LayChiTietAsync` | Phiếu + các mũi + **toàn bộ giao dịch thanh toán/hoàn tiền**. |
| `HuyAsync` | Hủy phiếu chưa kết thúc: hủy mũi chưa tiêm, trả chỗ khung giờ, **ghi nhận hoàn phần tiền chưa tiêm**, báo người dân. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/phieu` | Quản trị | Danh sách phiếu |
| `GET /api/quan-tri/phieu/{id}` | Quản trị | Chi tiết phiếu |
| `PUT /api/quan-tri/phieu/{id}/huy` | Quản trị | Hủy phiếu |

---

## 4. Đặt lịch dịch vụ & thanh toán

### GioTiemService – "Danh sách đăng ký tiêm" (giỏ)
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayCuaToiAsync` | Giỏ nhóm theo hồ sơ, mỗi vaccine kèm **kết quả Rule Engine** ("Đủ điều kiện", "Tiêm được từ dd/MM"…). |
| `DemAsync` | Số vaccine trong giỏ (badge trên header). |
| `ThemAsync` | Chỉ nhận **vaccine dịch vụ**; Rule Engine phải cho phép (chỉ vướng thời gian trong 60 ngày tới thì vẫn nhận, ghi chú ngày sớm nhất); **không nhận 2 vaccine phòng trùng bệnh** trong giỏ của cùng hồ sơ hoặc trùng với phiếu đang mở. |
| `XoaAsync` | Bỏ một vaccine khỏi giỏ. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/gio-tiem` | Người dân | Giỏ của tôi |
| `GET /api/gio-tiem/so-luong` | Người dân | Đếm số vaccine |
| `POST /api/gio-tiem` | Người dân | Thêm `{maHoSo, maVaccine}` |
| `DELETE /api/gio-tiem/{maHoSo}/{maVaccine}` | Người dân | Bỏ khỏi giỏ |

### DatLichService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayCoSoConChoAsync` | Cơ sở đang hoạt động còn khung giờ trống **từ hôm nay** (khung hôm nay phải chưa kết thúc). |
| `LayKhungGioAsync` | Khung giờ của cơ sở (mặc định 14, tối đa 60 ngày), kể cả khung đã đầy (`conLai = 0`). |
| `DatLichAsync` | Tạo **phiếu DA_DAT_LICH** (không cần duyệt) từ vaccine trong giỏ của **một hồ sơ** + một khung giờ: Rule Engine **kiểm tra lại theo đúng ngày hẹn**; đơn giá chốt tại thời điểm đặt; **giữ chỗ bằng một câu UPDATE có điều kiện** (nhiều người cùng đặt chỗ cuối thì chỉ một người được); xóa vaccine đã đặt khỏi giỏ; **báo lễ tân của cơ sở** có lịch hẹn mới. Tất cả trong một transaction. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/dat-lich/co-so` | Người dân | Cơ sở còn chỗ |
| `GET /api/dat-lich/co-so/{maCoSo}/khung-gio` | Người dân | Khung giờ của cơ sở |
| `POST /api/dat-lich` | Người dân | Đặt lịch `{maHoSo, dsMaVaccine, maKhungGio}` |

### PhieuCuaToiService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Phiếu của tôi (cả dịch vụ và TCMR), lọc theo trạng thái, hồ sơ, từ khóa. |
| `LayChiTietAsync` | Người tiêm, cơ sở, lịch hẹn (khung giờ hoặc đợt), các mũi, giao dịch, **kết quả khám sàng lọc**; kèm cờ `duocHuy`, `duocDoiLich`, `duocThanhToan` để giao diện bật/tắt nút. |
| `HuyAsync` | Hủy phiếu DA_DAT_LICH **trước khi đến cơ sở** (kể cả trong ngày hẹn; lịch đã qua thì không): trả chỗ khung giờ, hủy các mũi; đã thanh toán online thì **ghi nhận hoàn tiền**. Phiếu người khác → 404. |
| `DoiLichHenAsync` | Phiếu dịch vụ DA_DAT_LICH, **trước khi đến cơ sở**, đổi sang khung giờ khác: kiểm tra lại Rule Engine theo ngày mới, giữ chỗ khung mới, trả chỗ khung cũ; báo lễ tân. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/phieu-cua-toi` | Người dân | Danh sách phiếu |
| `GET /api/phieu-cua-toi/{id}` | Người dân | Chi tiết phiếu |
| `PUT /api/phieu-cua-toi/{id}/doi-lich` | Người dân | Đổi khung giờ hẹn |
| `PUT /api/phieu-cua-toi/{id}/huy` | Người dân | Hủy phiếu |

### ThanhToanOnlineService
Thanh toán trực tuyến phiếu dịch vụ qua cổng **VNPay** (chưa cấu hình khóa VNPay thì dùng **cổng giả lập** để chạy thử).

| Hàm | Chức năng / quy tắc |
|---|---|
| `TaoAsync` | Phiếu của tôi, chưa thanh toán, còn DA_DAT_LICH / CHO_KHAM / CHO_TIEM (từ lúc đặt đến trước khi tiêm) → tạo giao dịch DANG_XU_LY và trả **URL sang cổng thanh toán** (ký HMAC-SHA512). |
| `XacNhanAsync` | Trang kết quả gửi lại tham số cổng trả về: **kiểm tra chữ ký** rồi ghi THANH_CONG/THAT_BAI; thành công → phiếu DA_THANH_TOAN. **Gọi lại nhiều lần không ghi trùng**. Tiền về khi phiếu **không còn được thanh toán** (đã hủy, quá hạn, tạm hoãn, đã xong…) → ghi nhận cần hoàn tiền. |
| `XuLyIpnAsync` | VNPay gọi máy chủ báo kết quả (IPN); trả đúng mã `RspCode` theo chuẩn VNPay. |

| API | Quyền | Mô tả |
|---|---|---|
| `POST /api/thanh-toan-online/{maPhieu}` | Người dân | Tạo URL thanh toán |
| `POST /api/thanh-toan-online/xac-nhan` | Công khai | Xác nhận kết quả từ trang trả về |
| `GET /api/thanh-toan-online/vnpay-ipn` | Công khai | IPN của VNPay |

---

## 5. Quy trình tại cơ sở

Theo quy trình 6 bước tại cơ sở (Nghị định 104/2016/NĐ-CP): **(1) đăng ký tại quầy lễ tân → (2) khám sàng lọc & tư vấn → (3) nộp tiền tại quầy thu ngân (bỏ qua nếu đã trả online) → (4) tiêm → (5) theo dõi ≥ 30 phút → (6) kiểm tra & hướng dẫn theo dõi tại nhà**. Website chỉ giúp làm trước bước 1 (đặt lịch, thanh toán online) – **không có bước duyệt phiếu**. Nhân viên **chỉ thấy phiếu của cơ sở mình**
(phiếu cơ sở khác → 404; tài khoản chưa gán cơ sở → 403). Phiếu dịch vụ và phiếu TCMR đi chung một quy trình.

Hàm hỗ trợ dùng chung `PhieuTaiCoSo` (không phải service): tìm phiếu theo cơ sở, lọc theo từ khóa, khoảng ngày được check-in,
và **tính hoàn tiền** (đã thu − tổng tiền các mũi thực sự đã tiêm).

### TiepNhanService – Lễ tân (bước 1)
| Hàm | Chức năng / quy tắc |
|---|---|
| `DanhSachAsync` | Phiếu của cơ sở theo ngày hẹn, trạng thái, từ khóa (số đơn, tên / số định danh người tiêm, SĐT người đặt hoặc người liên hệ); xếp theo giờ hẹn. |
| `DemTheoTrangThaiAsync` | Số phiếu mỗi trạng thái (hiện trên các tab). |
| `LayAsync` | Chi tiết một phiếu. |
| `CheckInAsync` | Khách đặt online đến **đúng ngày hẹn** (hoặc trong thời gian đợt TCMR, đợt không tạm dừng): DA_DAT_LICH → **CHO_KHAM**, ghi người tiếp nhận. |
| `HuyAsync` | Hủy lịch hẹn khách chưa đến (DA_DAT_LICH) kèm lý do: hủy mũi, trả chỗ khung giờ, ghi nhận hoàn tiền nếu đã trả online, báo người đặt. |
| `TaoHoSoTaiQuayAsync` | Khách **đến trực tiếp** chưa có hồ sơ: tạo hồ sơ **không cần tài khoản** (họ tên, ngày sinh, giới tính, số định danh nếu có, **người liên hệ + SĐT**), sinh **mã liên kết** 8 ký tự để khách nhận hồ sơ về tài khoản sau này. |
| `KhungGioHomNayAsync` | Khung giờ hôm nay của cơ sở (số chỗ còn lại). |
| `DangKyTaiQuayAsync` | Đăng ký tiêm tại quầy cho một hồ sơ: vaccine **dịch vụ** → kiểm tra Rule Engine theo hôm nay, gắn khung giờ hôm nay (bỏ trống = khung hiện tại / gần nhất còn chỗ) và giữ chỗ; vaccine **TCMR** → gắn đợt đang diễn ra tại cơ sở. Không trộn hai loại. Chống trùng phiếu đang chờ cùng vaccine/bệnh. Phiếu vào thẳng **CHO_KHAM**, trả số đơn + mã liên kết. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tiep-nhan?ngay&trangThai&filter` | Lễ tân | Hàng phiếu của cơ sở |
| `GET /api/tiep-nhan/dem-theo-trang-thai` | Lễ tân | Đếm theo trạng thái |
| `GET /api/tiep-nhan/khung-gio-hom-nay` | Lễ tân | Khung giờ hôm nay |
| `GET /api/tiep-nhan/{id}` | Lễ tân | Chi tiết phiếu |
| `POST /api/tiep-nhan/{id}/check-in` | Lễ tân | Check-in |
| `POST /api/tiep-nhan/{id}/huy` | Lễ tân | Hủy lịch hẹn `{lyDo}` |
| `POST /api/tiep-nhan/ho-so` | Lễ tân | Tạo hồ sơ tại quầy |
| `POST /api/tiep-nhan/dang-ky` | Lễ tân | Đăng ký tại quầy `{maHoSo, dsMaVaccine, maKhungGio?}` |

### ThuNganService – Thu ngân
| Hàm | Chức năng / quy tắc |
|---|---|
| `ThuTienAsync` | Bước 3 – thu tại quầy (tiền mặt / chuyển khoản / thẻ) cho phiếu dịch vụ chưa thanh toán, **chỉ khi khách đã check-in** (CHO_KHAM / CHO_TIEM); chỉ thu tiền các mũi còn được tiêm. |
| `LapHoaDonAsync` | **Mỗi phiếu một hóa đơn**, chỉ cho phiếu dịch vụ HOAN_THANH, tính từ các mũi DA_TIEM. Giá đã gồm VAT nên **tách thuế**: tiền trước thuế = tổng / (1 + thuế suất), thuế suất mặc định 5%. |
| `LayHoaDonAsync` | Xem / in hóa đơn. |

| API | Quyền | Mô tả |
|---|---|---|
| `POST /api/thu-ngan/{maPhieu}/thu-tien` | Lễ tân | Thu tiền tại quầy |
| `POST /api/thu-ngan/{maPhieu}/hoa-don` | Lễ tân | Lập hóa đơn `{thueSuat}` |
| `GET /api/thu-ngan/{maPhieu}/hoa-don` | Lễ tân | Xem hóa đơn |

### KhamSangLocService – Bác sĩ
| Hàm | Chức năng / quy tắc |
|---|---|
| `HangChoAsync` | Phiếu đã check-in chờ khám, đến trước khám trước. |
| `LayAsync` | Thông tin để khám: hồ sơ (tiền sử bệnh, dị ứng), **sổ tiêm**, và **kết quả Rule Engine cho từng mũi** + chống chỉ định của vaccine. |
| `KhamAsync` | Lưu sinh hiệu (nhiệt độ, cân nặng, huyết áp, nhịp tim), kết luận, cam kết tiêm, và **quyết định từng mũi** (chỉ định / tạm hoãn / chống chỉ định). Quy tắc: kết luận "đủ điều kiện" phải có cam kết + ≥ 1 mũi chỉ định; **nhiệt độ ≥ 37,5 °C chặn chỉ định** trừ khi bác sĩ ghi lý do bỏ qua; mũi Rule Engine không cho phép thì không được chỉ định. Kết quả: phiếu → **CHO_TIEM**, hoặc **TAM_HOAN** (ghi nhận hoàn tiền + báo người dân). |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/kham-sang-loc` | Bác sĩ | Hàng chờ khám |
| `GET /api/kham-sang-loc/{maPhieu}` | Bác sĩ | Thông tin để khám |
| `POST /api/kham-sang-loc/{maPhieu}` | Bác sĩ | Lưu kết quả khám |

### TiemChungService – Điều dưỡng
| Hàm | Chức năng / quy tắc |
|---|---|
| `HangChoAsync` | Phiếu CHO_TIEM còn mũi chờ tiêm. |
| `LayAsync` | Phiếu + tóm tắt khám + tiền sử/dị ứng + cờ "được tiêm" (phiếu dịch vụ **phải thanh toán trước**) + **danh sách lô dùng được** cho từng mũi. |
| `TiemAsync` | Trong một transaction: chọn lô (mặc định **hết hạn sớm nhất trước**, đúng vaccine, đúng cơ sở, còn hàng, chưa hết hạn, **lô Nhà nước cấp cho TCMR / lô mua cho dịch vụ**), **trừ tồn kho** (hết hàng → lỗi), ghi **lịch sử tiêm** (vị trí, số lô, **ngày hẹn mũi tiếp** từ Rule Engine), bắt đầu **theo dõi sau tiêm**. Dịch vụ chưa thanh toán → 409. |
| `HuyMuiAsync` | Mũi đã chỉ định nhưng không tiêm (người tiêm từ chối, về sớm) → DA_HUY. |
| `DangTheoDoiAsync` | Người đang theo dõi + giờ dự kiến kết thúc (đếm ngược trên giao diện). |
| `KetThucTheoDoiAsync` | **Không cho kết thúc trước 30 phút** trừ khi có phản ứng nặng (phải ghi xử trí). Lịch sử tiêm → HOAN_TAT. Khi mọi mũi đã có kết cục và mọi lượt theo dõi xong: phiếu → **HOAN_THANH**, hoàn tiền mũi không tiêm, gửi **dặn dò theo dõi 24 giờ tại nhà + ngày hẹn mũi tiếp**. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tiem-chung` | Điều dưỡng | Hàng chờ tiêm |
| `GET /api/tiem-chung/{maPhieu}` | Điều dưỡng | Chi tiết + lô gợi ý |
| `POST /api/tiem-chung/chi-tiet/{maChiTiet}/tiem` | Điều dưỡng | Tiêm một mũi `{maLo?, viTriTiem}` |
| `POST /api/tiem-chung/chi-tiet/{maChiTiet}/huy` | Điều dưỡng | Không tiêm mũi này |
| `GET /api/tiem-chung/theo-doi` | Điều dưỡng | Đang theo dõi sau tiêm |
| `POST /api/tiem-chung/theo-doi/{maTheoDoi}/ket-thuc` | Điều dưỡng | Kết thúc theo dõi |

---

## 6. Tiêm chủng mở rộng (TCMR)

Theo **Nghị định 13/2024/NĐ-CP**: vắc xin TCMR miễn phí cho trẻ em và phụ nữ có thai, tổ chức **theo đợt, lịch cố định** tại trạm y tế.
Phiếu TCMR: gắn **đợt** (không có khung giờ), **0 đồng**, MIEN_PHI, tạo thẳng ở trạng thái **DA_DAT_LICH**. Sau khi check-in, phiếu TCMR đi đúng
quy trình của mục 5.

Hàm hỗ trợ dùng chung `DotTiemQuyTac`: quy tắc chuyển trạng thái đợt, đếm chỗ còn lại.

### ChuongTrinhService
| Hàm | Chức năng |
|---|---|
| `LayDanhSachAsync` / `CapNhatAsync` | Xem / sửa thông tin chương trình (TCMR, dịch vụ). |
| `LayVaccineTcmrAsync` | Vaccine thuộc TCMR (lựa chọn khi lập lịch và tạo đợt). |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/chuong-trinh` | Quản trị | Danh sách chương trình |
| `PUT /api/quan-tri/chuong-trinh/{id}` | Quản trị | Sửa chương trình |
| `GET /api/quan-tri/chuong-trinh/tcmr/vaccine` | Quản trị | Vaccine TCMR |

### LichTcmrService – lịch TCMR quốc gia
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Toàn bộ lịch (vaccine – mũi – tháng tuổi), sắp theo tuổi. |
| `TaoAsync` / `CapNhatAsync` / `XoaAsync` | Vaccine phải thuộc TCMR; trùng vaccine + mũi → 409. Đây là căn cứ để Rule Engine tính mũi đến hạn. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tcmr/lich` | Công khai | Lịch TCMR quốc gia |
| `GET /api/quan-tri/lich-tcmr` | Quản trị | Lịch TCMR |
| `POST /api/quan-tri/lich-tcmr` | Quản trị | Thêm mũi |
| `PUT /api/quan-tri/lich-tcmr/{id}` | Quản trị | Sửa mũi |
| `DELETE /api/quan-tri/lich-tcmr/{id}` | Quản trị | Xóa mũi |

### DotTiemService – đợt tiêm
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` / `LayAsync` / `LayCoSoAsync` | Danh sách đợt (lọc trạng thái, cơ sở), chi tiết, cơ sở để chọn. |
| `TaoAsync` / `CapNhatAsync` | Cơ sở, ngày, giờ, độ tuổi, sức chứa, **vaccine + số liều cấp**, **phạm vi địa bàn** (`phamVi`): đợt của **trạm y tế** tự lấy đúng phường/xã của trạm; đợt của **trung tâm** lưu các phường/xã đã chọn, trống = toàn thành phố. Đã có người đăng ký thì khóa cơ sở/ngày, không giảm sức chứa dưới số đã đăng ký, không bỏ vaccine đã có người đăng ký. |
| `XoaAsync` | Chỉ xóa đợt chưa có đăng ký và chưa gửi lời mời; còn lại phải hủy đợt. |
| `DoiTrangThaiAsync` | SAP_DIEN_RA → DANG_DIEN_RA → DA_KET_THUC; **TAM_DUNG** (vd. có phản ứng nặng phải dừng buổi tiêm) và **DA_HUY** bắt buộc lý do. Không mở đợt trước ngày bắt đầu. Hủy đợt → hủy mọi phiếu chưa xong; hủy/tạm dừng/tiếp tục đều **báo người đã đăng ký**. |
| `LayDangKyAsync` | Danh sách người đã đăng ký của đợt. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/dot-tiem` | Quản trị | Danh sách đợt |
| `GET /api/quan-tri/dot-tiem/co-so` | Quản trị | Cơ sở để chọn |
| `GET /api/quan-tri/dot-tiem/{id}` | Quản trị | Chi tiết đợt |
| `POST /api/quan-tri/dot-tiem` | Quản trị | Tạo đợt |
| `PUT /api/quan-tri/dot-tiem/{id}` | Quản trị | Sửa đợt |
| `DELETE /api/quan-tri/dot-tiem/{id}` | Quản trị | Xóa đợt |
| `PUT /api/quan-tri/dot-tiem/{id}/trang-thai` | Quản trị | Đổi trạng thái `{trangThai, lyDo}` |
| `GET /api/quan-tri/dot-tiem/{id}/dang-ky` | Quản trị | Người đã đăng ký |

### MoiTiemService – mời tiêm theo địa bàn
TCMR quản lý đối tượng **theo địa bàn**: trạm y tế phường/xã mời trẻ thường trú tại phường/xã của mình. Mỗi lời mời ghi vào bảng `moiTiem` (unique `maDot` + `maHoSo`) nên **mỗi hồ sơ chỉ được mời 1 lần cho 1 đợt**.

**Đối tượng mời:** hồ sơ có `maPhuongXa` thuộc phạm vi đợt (phạm vi trống = toàn thành phố), trong độ tuổi của đợt, có ít nhất 1 **mũi đến hạn/quá hạn** với vaccine của đợt (Rule Engine), chưa đăng ký, chưa được mời. Hồ sơ **chưa khai phường/xã** không được xét (đếm riêng để cán bộ biết).

| Kênh | Hồ sơ | Cách mời |
|---|---|---|
| `TAI_KHOAN` | Có tài khoản người dân đang hoạt động | Thông báo **MOI_TIEM_TCMR** + email, **1 thông báo/tài khoản** gộp các hồ sơ và mũi |
| `LIEN_HE` | Chưa có tài khoản (tạo tại quầy), có SĐT người liên hệ | Vào **danh sách cần liên hệ** (`CHO_LIEN_HE`); cán bộ gọi điện / in giấy mời rồi ghi `DA_LIEN_HE` / `KHONG_LIEN_LAC_DUOC` |

| Hàm | Chức năng / quy tắc |
|---|---|
| `XemTruocAsync` | Đối tượng mời kèm cờ đã mời / đã đăng ký, số tài khoản và số hồ sơ cần liên hệ sẽ mời, số hồ sơ chưa khai phường/xã. |
| `GuiAsync` | Mời ngay những hồ sơ chưa mời (`tuDong = false`, ghi người bấm). |
| `TuDongMoiAsync` | **Tác vụ nền** (cùng chu kỳ nhắc lịch): mời cho các đợt SAP_DIEN_RA / DANG_DIEN_RA, còn chỗ, bắt đầu trong **`NhacLich:SoNgayMoiTruoc`** ngày tới (mặc định 7). Trẻ mới đủ điều kiện được mời bổ sung ở lần chạy sau; không bao giờ mời trùng. |
| `LayDotAsync` | Đợt đang mở kèm số đã đăng ký, số đã mời qua tài khoản, số cần liên hệ / còn chờ liên hệ. Lễ tân chỉ thấy đợt của cơ sở mình. |
| `LayCanLienHeAsync` | Danh sách hồ sơ kênh `LIEN_HE` của đợt: người liên hệ, SĐT, địa chỉ, mũi cần tiêm (tính lại lúc xem), kết quả liên hệ, đã đăng ký chưa. |
| `CapNhatLienHeAsync` | Ghi kết quả liên hệ + ghi chú; chỉ cho lời mời kênh `LIEN_HE`. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/moi-tiem/dot` | Lễ tân (cơ sở mình), quản trị | Đợt đang mở + tình hình mời |
| `GET /api/moi-tiem/dot/{maDot}` | Lễ tân (cơ sở mình), quản trị | Xem trước đối tượng mời |
| `POST /api/moi-tiem/dot/{maDot}/gui` | Lễ tân (cơ sở mình), quản trị | Gửi lời mời ngay |
| `GET /api/moi-tiem/dot/{maDot}/can-lien-he` | Lễ tân (cơ sở mình), quản trị | Hồ sơ cần liên hệ |
| `PUT /api/moi-tiem/{maMoiTiem}` | Lễ tân (cơ sở mình), quản trị | Ghi kết quả liên hệ `{trangThai, ghiChu}` |

### DieuKienTcmrService (không có API riêng)
| Hàm | Chức năng |
|---|---|
| `MuiCoTheTiemAsync` | Một hồ sơ được tiêm những mũi nào trong một đợt: mũi đến hạn/quá hạn theo lịch TCMR (xét tại ngày của đợt), vaccine có trong đợt, qua được kiểm tra tuổi/khoảng cách. Dùng chung cho **mời tiêm** và **đăng ký**. |

### DangKyTcmrService – người dân đăng ký đợt
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDotDangMoAsync` | Đợt sắp/đang diễn ra kèm **số chỗ còn lại** (công khai). |
| `LayHoSoTrongDotAsync` | Từng hồ sơ của tôi với đợt: mũi được tiêm, phiếu đã đăng ký, hoặc lý do không đủ điều kiện. |
| `DangKyAsync` | Tạo phiếu TCMR. Từ chối khi: đợt đóng, ngoài độ tuổi, đã đăng ký, **hết chỗ**, mũi chưa đến hạn, vaccine hết liều cấp. Đăng ký đồng thời được tuần tự hóa bằng **khóa dòng của đợt** trong transaction. |
| `HuyAsync` | Hủy phiếu TCMR của tôi trước ngày diễn ra đợt. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tcmr/dot` | Công khai | Đợt đang mở |
| `GET /api/tcmr/dot/{id}/ho-so` | Người dân | Hồ sơ của tôi với đợt |
| `POST /api/tcmr/dot/{id}/dang-ky` | Người dân | Đăng ký `{maHoSo, maVaccine[]}` |
| `PUT /api/tcmr/phieu/{id}/huy` | Người dân | Hủy đăng ký |

---

## 7. Thông báo & nhắc lịch

### ThongBaoService
| Hàm | Chức năng / quy tắc |
|---|---|
| `TaoAsync` / `TaoNhieuAsync` | Lưu thông báo và **đẩy ngay tới trình duyệt** (SignalR `thongBaoMoi`). Các loại quan trọng (nhắc lịch, dặn dò sau tiêm, thay đổi lịch hẹn, mời tiêm TCMR) **xếp thêm email vào hàng đợi trong cùng lần lưu** với thông báo (xem `HangDoiEmailService`). |
| `GuiChoLeTanCoSoAsync` | Báo cho **mọi lễ tân đang hoạt động của một cơ sở** (phiếu mới, người dân đổi lịch). |
| `LayCuaToiAsync` / `DemChuaDocAsync` | Thông báo của tôi (lọc chưa đọc), số chưa đọc cho chuông. |
| `DanhDauDaDocAsync` / `DanhDauTatCaDaDocAsync` | Đánh dấu đã đọc (thông báo người khác → 404). |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/thong-bao` | Đăng nhập | Thông báo của tôi |
| `GET /api/thong-bao/chua-doc` | Đăng nhập | Số chưa đọc |
| `PUT /api/thong-bao/{id}/da-doc` | Đăng nhập | Đánh dấu đã đọc |
| `PUT /api/thong-bao/da-doc-tat-ca` | Đăng nhập | Đọc tất cả |

### HangDoiEmailService – hàng đợi email (tác vụ nền `GuiEmailHostedService`, không có API)
Mẫu *transactional outbox* (theo LLV): nghiệp vụ không gửi SMTP trực tiếp mà ghi email vào bảng `NhatKyEmail`, tác vụ nền gửi sau.

| Hàm | Chức năng / quy tắc |
|---|---|
| `Them` | Thêm email vào hàng đợi (`CHO_GUI`), **chưa lưu**: người gọi lưu cùng dữ liệu của mình (OTP + email chứa mã; thông báo + email kèm theo). Ưu tiên theo loại: OTP 100, dặn dò 60, nhắc lịch 50, kết quả 40, mời tiêm 30. |
| `DanhThuc` | Báo tác vụ nền chạy ngay (mã OTP đến gần như tức thì), không chờ chu kỳ quét 5 giây. |
| `GuiLoAsync` | Lấy tối đa 20 email đến lượt theo ưu tiên → `DANG_GUI` → gửi SMTP → `DA_GUI` (ghi `ngayGui`). Lỗi: tăng `soLanThu`, ghi `loiGanNhat` (gồm cả lỗi bên trong), về `CHO_GUI` chờ 30 giây × số lần lỗi; lỗi lần 3 → `THAT_BAI`. Email kẹt `DANG_GUI` quá 5 phút (máy chủ tắt giữa chừng) được đưa lại hàng đợi. Chưa cấu hình SMTP: ghi nội dung ra log, trạng thái `CHUA_CAU_HINH`. |

### PhieuQuaHanService (tác vụ nền, không có API)
Chạy cùng tác vụ nhắc lịch, và khi quản trị **kết thúc đợt TCMR**: phiếu DA_DAT_LICH quá ngày hẹn (khung giờ đã qua, đợt đã kết thúc) → **QUA_HAN**, hủy các mũi, **ghi nhận hoàn tiền** nếu đã trả online, báo người đặt. Phiếu quá hạn không còn chặn việc đặt lại vaccine đó.

### NhacLichService (tác vụ nền, không có API)
Chạy định kỳ (mặc định mỗi 60 phút, cấu hình `NhacLich:*`) cùng **tự động mời tiêm TCMR** (`MoiTiemService.TuDongMoiAsync`) và đóng phiếu quá hạn; chạy lại nhiều lần **không gửi trùng**.

| Hàm | Chức năng |
|---|---|
| `ChayAsync` | (1) **Nhắc lịch hẹn**: phiếu DA_DAT_LICH có lịch hẹn **ngày mai** (khung giờ hoặc đợt chưa bị hủy/tạm dừng) – 1 lần/phiếu. (2) **Nhắc mũi tiếp**: mũi đã tiêm có ngày hẹn mũi tiếp trong **3 ngày tới** mà chưa tiêm mũi sau – 1 lần/mũi. |

---

## 8. Chat & AI

**Nguyên tắc AI**: Rule Engine quyết định lịch, AI (Claude) chỉ giải thích; trả lời dựa trên **tài liệu tri thức (RAG)** và dữ liệu hệ thống;
không thay thế bác sĩ. Chưa cấu hình `Ai:ApiKey` → **chế độ ngoại tuyến** (soạn câu trả lời từ tài liệu + Rule Engine, vẫn demo được).

### TroChuyenService – chat phía người dân / khách vãng lai
Khách vãng lai được nhận diện bằng header `X-Phien-Khach` (chuỗi ngẫu nhiên trình duyệt tự sinh) và chỉ truy cập được cuộc trò chuyện của phiên đó.

| Hàm | Chức năng / quy tắc |
|---|---|
| `TaoAsync` | Bắt đầu cuộc trò chuyện (người dân có thể gắn một hồ sơ để AI tra lịch theo hồ sơ đó). Giới hạn 20 cuộc mới/giờ. |
| `LayCuaToiAsync` / `LayAsync` | Danh sách / lịch sử tin nhắn. Khách đăng nhập sau vẫn giữ cuộc trò chuyện. |
| `GuiTinNhanAsync` | Lưu tin; **chế độ AI** → AI trả lời; tin kiểu **"Gặp nhân viên"** → chuyển sang nhân viên; **chế độ nhân viên** → chỉ chuyển tới nhân viên (AI im lặng). Tối đa 1000 ký tự, 8 tin/phút. |
| `GapNhanVienAsync` | Chuyển sang nhân viên (**bắt buộc đăng nhập**): CHO_NHAN_VIEN, báo realtime cho lễ tân + thông báo YEU_CAU_HO_TRO_CHAT. |
| `DoiHoSoAsync` | Đổi hồ sơ đang hỏi. |
| `DanhDauDaDocAsync` | Đánh dấu đã đọc tin của AI/nhân viên. |

| API | Quyền | Mô tả |
|---|---|---|
| `POST /api/tro-chuyen` | Công khai (+ header khách) | Bắt đầu cuộc trò chuyện |
| `GET /api/tro-chuyen` | Công khai | Cuộc trò chuyện của tôi |
| `GET /api/tro-chuyen/{id}` | Công khai | Lịch sử tin nhắn |
| `POST /api/tro-chuyen/{id}/tin-nhan` | Công khai | Gửi tin, nhận trả lời AI |
| `POST /api/tro-chuyen/{id}/gap-nhan-vien` | Đăng nhập | Chuyển sang nhân viên |
| `PUT /api/tro-chuyen/{id}/ho-so` | Đăng nhập | Đổi hồ sơ đang hỏi |
| `PUT /api/tro-chuyen/{id}/da-doc` | Công khai | Đánh dấu đã đọc |

### HoTroTuVanService – bàn tư vấn của nhân viên
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` | Yêu cầu đang chờ / đang hỗ trợ / của tôi / đã đóng. |
| `LayAsync` | Toàn bộ lịch sử, **gồm cả phần người dân đã chat với AI**. |
| `TiepNhanAsync` | Nhận hỗ trợ (cập nhật có điều kiện: hai người cùng bấm thì người sau nhận 409). |
| `GuiTinNhanAsync` | Chỉ nhân viên đã nhận mới trả lời (người khác 403); tin đẩy realtime tới người dân. |
| `DongAsync` | Đóng cuộc trò chuyện (người nhận hoặc quản trị). |
| `DanhDauDaDocAsync` | Đánh dấu đã đọc tin của người dân. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/tu-van` | Lễ tân, Quản trị | Danh sách yêu cầu |
| `GET /api/tu-van/{id}` | Lễ tân, Quản trị | Lịch sử đầy đủ |
| `POST /api/tu-van/{id}/tiep-nhan` | Lễ tân, Quản trị | Nhận hỗ trợ |
| `POST /api/tu-van/{id}/tin-nhan` | Lễ tân, Quản trị | Trả lời |
| `POST /api/tu-van/{id}/dong` | Lễ tân, Quản trị | Đóng |
| `PUT /api/tu-van/{id}/da-doc` | Lễ tân, Quản trị | Đánh dấu đã đọc |

### TroLyAiService (không có API riêng)
| Hàm | Chức năng |
|---|---|
| `TraLoiAsync` | Ghép prompt: cấu hình AI đang dùng + quy tắc an toàn (chỉ dùng dữ liệu được cung cấp, không bịa lịch, dấu hiệu nặng → đến cơ sở y tế / 115) + **đoạn tài liệu tìm được** + **dòng vaccine liên quan** + **hồ sơ & lịch Rule Engine** (khi cuộc trò chuyện gắn hồ sơ) + các tin nhắn gần nhất → gọi AI. |
| `GiaiThichLichAsync` | Đưa kết quả Rule Engine của một hồ sơ cho AI diễn giải dễ hiểu cho phụ huynh. |

### KhoTriThucService – RAG (không có API riêng)
| Hàm | Chức năng |
|---|---|
| `TimTaiLieuAsync` | Chia tài liệu đang bật thành đoạn (theo tiêu đề, đoạn văn), xếp hạng bằng **BM25** trên tiếng Việt đã bỏ dấu (âm tiết + cặp âm tiết, bỏ từ dừng; tiêu đề tính nặng hơn); chỉ mục lưu bộ nhớ, làm mới khi tài liệu đổi. |
| `TimVaccineAsync` | Dòng mô tả vaccine (bệnh, tuổi, giá, phác đồ) – **chỉ khi câu hỏi nhắc đúng tên vaccine hoặc tên bệnh**. |
| `LamMoi` | Xóa chỉ mục để tạo lại. |

### GiaiThichLichService – "AI tra cứu & giải thích lịch tiêm"
| Hàm | Chức năng / quy tắc |
|---|---|
| `TaoAsync` | Rule Engine tính lịch → AI giải thích → lưu **mỗi mũi gợi ý một dòng `KetQuaGoiYLich`** (ngày gợi ý theo Rule Engine). Tối đa 1 lần/30 giây/hồ sơ. |
| `LayLichSuAsync` | Các lần giải thích trước. |

| API | Quyền | Mô tả |
|---|---|---|
| `POST /api/ho-so/{maHoSo}/giai-thich-lich` | Đăng nhập | Tạo giải thích mới |
| `GET /api/ho-so/{maHoSo}/giai-thich-lich` | Đăng nhập | Lịch sử giải thích |

### TaiLieuAiService – kho tri thức
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` / `DoiTrangThaiAsync` / `XoaAsync` | Quản lý tài liệu (chỉ tài liệu đang bật mới được tìm). |
| `TaoAsync` | Tải tệp `.txt`/`.md` UTF-8 ≤ 2 MB, phân loại (văn bản pháp luật, hướng dẫn y khoa, thông tin vaccine, câu hỏi thường gặp). |
| `NapTaiLieuMauAsync` | Nạp 2 tài liệu mẫu đóng gói sẵn (hướng dẫn tiêm chủng an toàn, câu hỏi thường gặp). **Tự chạy ở lần khởi động đầu** khi kho trống. |
| `TimThuAsync` | Xem trước AI sẽ nhận được những đoạn nào cho một câu hỏi. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/tai-lieu-ai` | Quản trị | Danh sách tài liệu |
| `POST /api/quan-tri/tai-lieu-ai` | Quản trị | Tải tài liệu (multipart) |
| `PUT /api/quan-tri/tai-lieu-ai/{id}/trang-thai` | Quản trị | Bật/tắt |
| `DELETE /api/quan-tri/tai-lieu-ai/{id}` | Quản trị | Xóa |
| `POST /api/quan-tri/tai-lieu-ai/nap-mau` | Quản trị | Nạp tài liệu mẫu |
| `GET /api/quan-tri/tai-lieu-ai/tim-thu?cauHoi=` | Quản trị | Thử tìm kiếm |

### CauHinhAiService
| Hàm | Chức năng / quy tắc |
|---|---|
| `LayDanhSachAsync` / `TaoAsync` / `CapNhatAsync` | Mã mô hình, prompt hệ thống, nhiệt độ (0–1; lưu để tham khảo – API Claude hiện tại không nhận tham số này). |
| `KichHoatAsync` | Bật một cấu hình, tắt các cấu hình khác – **luôn đúng một cấu hình đang dùng**. |
| `XoaAsync` | Không xóa được cấu hình đang dùng. |

| API | Quyền | Mô tả |
|---|---|---|
| `GET /api/quan-tri/cau-hinh-ai` | Quản trị | Danh sách cấu hình |
| `POST /api/quan-tri/cau-hinh-ai` | Quản trị | Thêm |
| `PUT /api/quan-tri/cau-hinh-ai/{id}` | Quản trị | Sửa |
| `PUT /api/quan-tri/cau-hinh-ai/{id}/kich-hoat` | Quản trị | Dùng cấu hình này |
| `DELETE /api/quan-tri/cau-hinh-ai/{id}` | Quản trị | Xóa |

---

## 9. Dịch vụ hạ tầng (Infrastructure)

Tầng nghiệp vụ chỉ biết **interface**; phần cài đặt nằm ở `TiemChung.Infrastructure` nên đổi nhà cung cấp không phải sửa nghiệp vụ.

| Interface | Cài đặt | Vai trò |
|---|---|---|
| `IAppDbContext` | `AppDbContext` (EF Core + PostgreSQL) | Truy cập CSDL; entity và cấu hình **sinh tự động từ ERD** |
| `IPasswordHasher` | `BCryptPasswordHasher` | Băm / kiểm tra mật khẩu |
| `ITokenService` | `JwtTokenService` | Tạo access token JWT (claim: mã tài khoản, vai trò, cơ sở) |
| `IEmailSender` | `EmailSender` (MailKit, SMTP) | Gửi email; chưa cấu hình SMTP thì ghi nội dung ra log |
| `IFileStorage` | `LocalFileStorage` | Lưu ảnh vaccine, tài liệu AI vào `uploads/`, phục vụ tại `/uploads`; chặn đường dẫn `../` |
| `IPaymentGateway` | `VnPayGateway` / `GiaLapPaymentGateway` | Cổng VNPay sandbox; cổng giả lập khi chưa có khóa |
| `IAiChatProvider` | `AnthropicAiChatProvider` / `OfflineAiChatProvider` | Gọi Claude; chế độ ngoại tuyến khi chưa có khóa hoặc khi API lỗi |
| `IKhoTaiLieuMau` | `KhoTaiLieuMau` | Tài liệu AI mẫu nhúng trong chương trình |
| `IRealtimeNotifier` | `SignalRRealtimeNotifier` (ở Api) | Đẩy sự kiện qua hub `/hubs/app` |
| `ICurrentUser` | `CurrentUser` (ở Api) | Đọc người dùng hiện tại từ JWT |

Cấu hình (`appsettings.json`; bí mật đặt bằng `dotnet user-secrets`): `Jwt`, `Smtp`, `Storage`, `VnPay`, `Ai`, `NhacLich`, `Cors`.

---

## 10. Sự kiện thời gian thực (SignalR)

Một hub duy nhất `/hubs/app` (bắt buộc đăng nhập). Mỗi kết nối tự vào nhóm của tài khoản; lễ tân/quản trị vào thêm nhóm nhận yêu cầu tư vấn;
client gọi `ThamGiaCuocTroChuyen(id)` để nghe tin của một cuộc trò chuyện (chỉ nhân viên tư vấn hoặc chính chủ cuộc trò chuyện).

| Sự kiện | Gửi tới | Khi nào |
|---|---|---|
| `thongBaoMoi` | Người nhận thông báo | Có thông báo mới (chuông nhảy số + popup) |
| `yeuCauHoTro` | Nhóm nhân viên tư vấn | Người dân bấm "Gặp nhân viên" |
| `tinNhanMoi` | Nhóm cuộc trò chuyện + tài khoản người dân | Có tin nhắn mới |
| `cuocTroChuyenCapNhat` | Nhóm nhân viên tư vấn + người dân | Nhận / đóng cuộc trò chuyện |

---

## 11. Vòng đời trạng thái phiếu

```
ĐẶT ONLINE:      DA_DAT_LICH ──(1) check-in──▶ CHO_KHAM ──(2) khám──▶ CHO_TIEM ──(3)(4)(5)(6) thu tiền, tiêm, theo dõi──▶ HOAN_THANH
                   │  ▲                                          └──▶ TAM_HOAN (không mũi nào được chỉ định)
                   │  └─ đổi lịch (trước khi đến cơ sở)
                   ├─▶ DA_HUY  (người dân trước khi đến / lễ tân / quản trị)
                   └─▶ QUA_HAN (hệ thống: quá ngày hẹn hoặc đợt TCMR kết thúc mà không đến)

TẠI QUẦY:        (lễ tân tạo hồ sơ + đăng ký) ─────────────▶ CHO_KHAM ──▶ … như trên … ──▶ HOAN_THANH
TCMR:            DA_DAT_LICH (đăng ký đợt, 0đ, không cần duyệt) ──▶ … như trên (bỏ bước 3) …
```

Trạng thái thanh toán của phiếu: `CHUA_THANH_TOAN` → `DA_THANH_TOAN` (online hoặc tại quầy) → `HOAN_TIEN` (khi hủy/không tiêm);
phiếu TCMR luôn `MIEN_PHI`.
