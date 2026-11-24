# AGENTS.md — Website tiêm chủng Đà Nẵng (đồ án tốt nghiệp)

Hướng dẫn cho AI coding agent (Claude Code, Codex, Cursor...) và người mới. Đọc trước khi viết code.
`CLAUDE.md` chỉ import file này, **sửa ở đây, không sửa ở `CLAUDE.md`**. Danh sách service/API và bảng mã khóa chính: `docs/SERVICE_VA_API.md`.
Mô tả CSDL (nguồn sự thật cùng ERD): `../mo_ta_co_so_du_lieu.md` và `../126_ERD_DangThanhMai_2123.mdj` (nằm ngoài repo).

Stack: **Backend** .NET 10 · ASP.NET Core Web API · EF Core 10 + Npgsql (PostgreSQL 15, Docker cổng 5433) · JWT + refresh token · SignalR · Serilog · Scalar · xUnit trên PostgreSQL thật.
**Frontend** React 19 · TypeScript · Vite · Ant Design 6 · TanStack Query · @microsoft/signalr · dayjs · oxlint.
**AI** Rule Engine lịch tiêm (C#) + Claude (Anthropic SDK) giải thích, RAG trên kho tài liệu.

## 1. Quy trình làm việc

- **Trước khi báo xong, chạy và đọc kết quả** (không nói "xong" khi chưa chạy):
  - Backend: `dotnet build backend/TiemChung.slnx` (0 error, không thêm warning mới) rồi `dotnet test backend/Tests/TiemChung.Tests` (cần container `tiemchung-db` đang chạy).
  - Frontend (trong `frontend/`): `npm run check` (typecheck + lint + format + test), đổi UI thì thêm `npm run build`.
  - Thay đổi nhìn thấy trên giao diện: mở trình duyệt kiểm tra; phần nào **chưa** xem được thì nói rõ.
- Logic nghiệp vụ mới phải có test (mục 9). Sửa đúng phạm vi được yêu cầu; không refactor hay đổi style code không liên quan. Thấy việc cần làm thêm thì báo, đừng tự làm.
- Không xóa file, không `git push -f`, không bỏ qua hook khi chưa được yêu cầu. Chỉ commit khi người dùng yêu cầu hoặc đã đồng ý quy trình commit theo từng việc.
- Commit message tiếng Việt, dòng đầu tóm tắt việc đã làm (theo lịch sử repo), thân liệt kê các thay đổi chính.
- **Quyết định nghiệp vụ đã chốt thì không tự đổi** (mục 12). Muốn đổi luồng nghiệp vụ, hỏi trước.

## 2. Kiến trúc backend: 4 tầng

```
backend/                     TiemChung.slnx
 src/
  TiemChung.Domain/          Entities/ (SINH TỰ ĐỘNG từ ERD), Constants/ (HangSo.cs, TcmrConstants...)
  TiemChung.Application/     Services/<Module>/ (XxxService + IXxxService cạnh nhau), Dtos/<Module>/{Requests,Responses}/, Options/,
                             Common/{Interfaces, Models, Exceptions, Utilities, Ai}/
  TiemChung.Infrastructure/  Data/ (AppDbContext, Migrations/, Seed/, MaKhoa/), Ai/, Email/, Payments/, Security/, Storage/
  TiemChung.Api/             Controllers/Api/, Hubs/, BackgroundJobs/, Common/{Extensions, Middlewares}/, Program.cs
  Tests/TiemChung.Tests/     Services/<Module>/, Api/, Payments/, Infrastructure/ (ServiceTestBase, TestDatabase, Fakes)
```

**Chiều phụ thuộc, không có chiều ngược:** `Application → Domain`; `Infrastructure → Application, Domain`; `Api → Application, Infrastructure, Domain`.
Application **không** tham chiếu Infrastructure: dùng `IAppDbContext` (sinh từ ERD) và các interface ở `Application/Common/Interfaces` (`ICurrentUser`, `IEmailSender`, `IRealtimeNotifier`, `IFileStorage`, `IPaymentGateway`...).

| Loại code | Đặt ở |
|---|---|
| Entity EF Core | `Domain/Entities`: **không sửa tay**, sửa ERD rồi sinh lại (mục 8) |
| Hằng trạng thái / loại / vai trò | `Domain/Constants/HangSo.cs` (theo class: `TrangThaiPhieu`, `KenhMoiTiem`...) |
| Service + interface | `Application/Services/<Module>/XxxService.cs` + `IXxxService.cs` cùng thư mục, namespace `TiemChung.Application.Services.<Module>` |
| Quy tắc dùng chung giữa service | `Application/Services/<Module>/XxxQuyTac.cs` (static, ví dụ `Tcmr/DotTiemQuyTac`, `DatLich/DieuKienDatLich`) |
| DTO | `Application/Dtos/<Module>/Requests` hoặc `Responses`; namespace khớp thư mục |
| Options class | `Application/Options` (hoặc cạnh adapter ở Infrastructure nếu chỉ adapter dùng) |
| DbContext, index, ràng buộc thêm, seed, quy tắc mã khóa | `Infrastructure/Data` (`AppDbContext.cs`, `Seed/`, `MaKhoa/`) |
| Tích hợp ngoài (SMTP, VNPay, Anthropic, lưu file) | `Infrastructure/<Tên>`, cài interface của Application; không gọi thẳng từ service |
| Controller | `Api/Controllers/Api`; hub SignalR `Api/Hubs`; tác vụ nền `Api/BackgroundJobs` |
| Middleware, đăng ký DI/JWT/CORS | `Api/Common` |

**Module của service** (tên module không được trùng tên entity, vì namespace sẽ che kiểu, ví dụ không đặt `Services.TaiKhoan`):
`NguoiDung` (đăng nhập, tài khoản) · `HoSo` · `LichTiem` (Rule Engine) · `DanhMuc` (vaccine, hãng/nhóm bệnh, cơ sở, phường/xã, khung giờ) · `Kho` · `DatLich` (giỏ, đặt lịch, phiếu, thanh toán online, quá hạn) · `TaiCoSo` (tiếp nhận, thu ngân, khám, tiêm) · `Tcmr` (chương trình, lịch, đợt, đăng ký, mời tiêm) · `ThongBaoNhacLich` · `TroChuyen` (chat, AI, kho tri thức) · `ThongKe` (thống kê, trang chủ). Test đặt ở `Tests/.../Services/<Module>/` cùng tên module.

**Cố ý đơn giản (đừng "nâng cấp"):** service gọi thẳng `IAppDbContext`; **không** thêm repository / unit-of-work / MediatR / AutoMapper. Service `XxxService` có interface `IXxxService` được **đăng ký DI tự động theo tên** (`Application/DependencyInjection.cs`).

**Thêm module nghiệp vụ:** ERD + mô tả CSDL → sinh entity + migration → hằng trong `HangSo.cs` → DTO → `IXxxService` + `XxxService` → controller → test → cập nhật `docs/SERVICE_VA_API.md`.

## 3. Phong cách code C#

- `Nullable` + `ImplicitUsings` bật; namespace file-scoped, **khớp thư mục**. Không dùng `!` để dập cảnh báo khi không chắc.
- **Constructor chính (primary constructor)** cho service/controller: `public class XxxService(IAppDbContext db, ICurrentUser currentUser) : IXxxService`.
- **Đặt tên tiếng Việt không dấu** cho nghiệp vụ (`DatLichAsync`, `PhieuDangKy`, `TrangThaiMoiTiem`), PascalCase cho kiểu/phương thức, camelCase cho biến; phương thức async kết thúc `Async`; interface `IXxx`.
- **Async:** mọi IO là `async`, nhận `CancellationToken ct = default` và truyền xuống EF. Không `.Result`/`.Wait()`.
- **Lỗi nghiệp vụ: ném exception** ở `Application/Common/Exceptions` với **câu tiếng Việt hiển thị thẳng cho người dùng**: `BadRequestException` (400, lỗi theo trường dùng `BadRequestException.Truong("tenTruong", "...")`), `UnauthorizedException` (401), `ForbiddenException` (403), `NotFoundException` (404), `ConflictException` (409), `TooManyRequestsException` (429), `CanhBaoException` (409 kèm `errors.canhBao`: cảnh báo, người dùng xác nhận rồi gửi lại `BoQuaCanhBao = true`). Không trả `null`/`false` để báo lỗi.
- Request DTO là `record` + DataAnnotations (message tiếng Việt); ràng buộc nghiệp vụ kiểm tra trong service.
- **Trạng thái/loại luôn dùng hằng** trong `HangSo.cs`, không gõ chuỗi. Thiếu hằng thì thêm vào đúng class.
- **Thời gian:** cột `TIMESTAMP` lưu `DateTime.UtcNow`; ngày/giờ địa phương (khung giờ, lịch hẹn, tuổi) dùng `GioVietNam.Today/Now/TuoiThang`.
- **Truy vấn:** chiếu thẳng sang DTO bằng `.Select(...)`, đọc thuần dùng `AsNoTracking()`, danh sách phân trang bằng `.ToPageAsync(query)`. Không trả entity ra API, không tải cả bảng rồi lọc trong bộ nhớ.
- **Dùng lại, đừng viết lại:** điều kiện/lịch tiêm → `ILichTiemRuleEngine`; mũi tiêm được trong đợt TCMR → `IDieuKienTcmrService`; tạo thông báo (+ email + realtime) → `IThongBaoService`; gửi email → **xếp hàng** bằng `IHangDoiEmailService.Them(...)` rồi `SaveChangesAsync` cùng dữ liệu nghiệp vụ và `DanhThuc()` (không gọi `IEmailSender` trực tiếp); quyền trên hồ sơ → `IHoSoService.KiemTraQuyenAsync`; đẩy realtime → `IRealtimeNotifier` + `NhomRealtime`.
- Comment tiếng Việt, giải thích **vì sao**; XML `<summary>` cho service và quy tắc nghiệp vụ. Xóa code chết, không để code bị comment.

## 4. Hợp đồng API với frontend (không phá vỡ khi không báo)

- **Thành công:** `ApiResponse<T>` `{ statusCode, success, message, data }`; controller trả `ApiResponse<T>.Ok(data, "câu tiếng Việt")`. Không có dữ liệu thì `ApiResponse<bool>.Ok(true, "...")`.
- **Lỗi:** `ApiErrorResponse` `{ statusCode, success: false, message, traceId, errors? }` do `ExceptionMiddleware` sinh; lỗi validate model trả `errors` theo tên trường camelCase. Lỗi 500 luôn là câu chung, không lộ chi tiết. Không tự dựng body lỗi ở nơi khác.
- Frontend dựa vào **mã trạng thái**: 401 → tự làm mới token một lần rồi về trang đăng nhập; 409 có `errors.canhBao` → hộp xác nhận. Đừng đổi ý nghĩa mã trạng thái.
- **Route tiếng Việt không dấu, kebab-case**: `api/phieu-dang-ky`, `api/quan-tri/vaccine`, `api/moi-tiem/dot/{maDot}`. Khu quản trị có tiền tố `api/quan-tri/...`. Tên endpoint và tên trường DTO là hợp đồng: đổi thì sửa `types/` + `api/` của feature tương ứng ở frontend cùng lúc.
- Khóa chính là **chuỗi có ý nghĩa** (`PDK-DV-261113-003`), xuất hiện trên URL: luôn `encodeURIComponent` ở frontend (`toPath`).

## 5. Controller

- Mỏng: nhận DTO, gọi service, trả `ApiResponse`. Không viết nghiệp vụ, không dùng `DbContext` trong controller.
- `[ApiController]`, `[Route("api/...")]`, truyền `CancellationToken`.
- **Mặc định mọi endpoint phải đăng nhập** (`FallbackPolicy` trong `AddJwtAuthentication`); endpoint công khai phải ghi rõ `[AllowAnonymous]`. Mỗi controller (hoặc từng action) khai báo rõ `[Authorize(Roles = VaiTros.XXX)]` hoặc `[AllowAnonymous]`; test `PhanQuyenApiTests` báo lỗi nếu thiếu. Chú ý `[AllowAnonymous]` ở lớp sẽ thắng `[Authorize]` ở action, nên controller trộn công khai/cần đăng nhập thì gắn theo từng action (như `AuthController`). Lễ tân/bác sĩ/điều dưỡng chỉ thao tác dữ liệu **của cơ sở mình** (`ICurrentUser.CoSoBatBuoc`), kiểm tra trong service.

## 6. Xác thực

- JWT sống ngắn (`Jwt:AccessTokenPhut`, 15') + refresh token (`Jwt:RefreshTokenNgay`, 7 ngày), lưu hash; quá `Jwt:KhongHoatDongPhut` không thao tác thì phải đăng nhập lại. `Jwt:Secret` ≥ 32 ký tự, thiếu thì app không khởi động (cố ý).
- Mật khẩu BCrypt; không log mật khẩu/token/OTP ra ngoài kênh dev (khi chưa cấu hình SMTP, nội dung mail ghi ra log là cố ý cho môi trường dev).
- Đọc người dùng hiện tại qua `ICurrentUser` (`Id`, `VaiTro`, `MaCoSo`, `CoSoBatBuoc`), không tự parse token.

## 7. Cấu hình và bí mật

- Mẫu đầy đủ mọi khóa (có chú thích, giá trị an toàn): `backend/src/TiemChung.Api/appsettings.example.json`; frontend: `frontend/.env.example`. **Thêm/đổi/xóa khóa cấu hình thì cập nhật file example trong cùng commit**; code đọc khóa mà example thiếu là chưa xong việc.
- `appsettings.Development.json` **không nằm trong git** (`.gitignore`): mỗi máy chép từ file example rồi điền giá trị. File trên máy người dùng chứa mật khẩu Gmail, khóa VNPay sandbox, khóa Anthropic: **không đưa vào git, không in giá trị bí mật ra chat/log**. Bí mật ưu tiên `dotnet user-secrets` (UserSecretsId trong `TiemChung.Api.csproj`).
- Để trống SMTP / VNPay / Ai:ApiKey thì hệ thống tự chạy chế độ thay thế (ghi mail ra log, cổng thanh toán giả lập, AI ngoại tuyến). Đừng làm hỏng các chế độ này: test và máy chưa cấu hình dựa vào chúng.

## 8. Cơ sở dữ liệu, ERD và migration

- **Nguồn sự thật là ERD StarUML + file mô tả**. Đổi CSDL: sửa ERD (`tools/*.py` có mẫu sửa `.mdj` bằng script, sao lưu `.mdj` trước khi sửa) và `mo_ta_co_so_du_lieu.md` (cột "Bắt buộc" quyết định nullable) → `python tools/sinh_entity.py ../126_ERD_DangThanhMai_2123.mdj ../mo_ta_co_so_du_lieu.md backend` → migration.
- **Không sửa tay** `Domain/Entities/*.cs`, `*.Generated.cs`. Index unique, filter, ràng buộc thêm viết ở `AppDbContext.cs`.
- Giai đoạn phát triển hiện tại **tạo lại migration `KhoiTao`** khi đổi CSDL (xóa CSDL dev, seed lại) theo quyết định của người dùng; báo trước vì dữ liệu dev sẽ mất. Lệnh: `dotnet ef migrations add KhoiTao -p src/TiemChung.Infrastructure -s src/TiemChung.Api -o Data/Migrations` (chạy trong `backend/`).
- **Mã khóa chính có ý nghĩa, tự sinh khi `SaveChanges`** (`SinhMaKhoaChinhInterceptor` + `QuyTacMaKhoaChinh`): service không gán mã, chỉ `db.Add(...)` rồi đọc khóa sau khi lưu. Bảng mới: thêm 1 quy tắc + thêm vào `ThuTu` (bảng cha trước bảng con) + thêm vào bảng mã ở `docs/SERVICE_VA_API.md` mục 0. Mã tạm nằm trong ChangeTracker: đọc khóa ngoại chưa lưu qua `Entry(...).Property(...).CurrentValue`. Không cho sửa trường nằm trong mã.
- Dữ liệu mẫu ở `Infrastructure/Data/Seed` (chỉ chạy khi CSDL trống). Danh mục phường/xã Đà Nẵng: `DanhMucPhuongXa.cs`.

## 9. Test

- `Tests/TiemChung.Tests` chạy trên **PostgreSQL thật**: mỗi lớp test một CSDL riêng đã seed (`TestDatabase`), mỗi test một `DbContext` (`ServiceTestBase`). Test tự tạo dữ liệu mình sửa (`TaoNguoiDanMoiAsync`, `TaoDotAsync`, `GhiMuiDaTiemAsync`...), không sửa dữ liệu mẫu dùng chung.
- Service tạo bằng `new` với fake ở `Infrastructure/Fakes.cs` (`FakeCurrentUser`, `FakeEmailSender`, `FakeRealtimeNotifier`). Test API end-to-end dùng `ApiTestFactory` (môi trường `Testing`).
- Tên test: `HanhDong_DieuKien_KetQua` (ví dụ `Gui_HoSoDaDangKy_KhongMoi`); đường lỗi dùng `Assert.ThrowsAsync<...>` và kiểm `Errors` khi là lỗi theo trường.

## 10. Kiến trúc frontend: theo tính năng

```
frontend/src/
  main.tsx, styles.css
  app/          app.tsx (providers, router), routes/ (paths.ts PATHS + toPath, index.tsx bảng route lazy, rbac-guard), not-found/
  features/<tên>/   api/ (*-service.ts) · hooks/ · components/ · pages/<trang>/ (+ components/, hooks/ riêng của trang)
                    types/ · constants.ts · utils/ · index.ts (API công khai của feature)
  layouts/      public-layout (người dân), dashboard-layout (nhân viên/quản trị; menu ở menu-config.tsx), user-menu
  components/ui/    component dùng chung KHÔNG chứa nghiệp vụ: PageHeader, StatusTag, ListRow, LogoMark, NoiDungTinNhan
  lib/          http.ts (gọi API, tự gắn/làm mới token, ném ApiError), auth-session, query-client, realtime (SignalR)
  hooks/        hook dùng chung: use-base-mutation, use-realtime-event, use-xac-nhan-canh-bao
  types/        common.ts (ApiRes, phân trang), phien.ts (người đăng nhập, token)
  constants/    roles.ts, status.ts (nhãn + màu mọi trạng thái), ai.ts
  config/       theme.ts (antd, cssVar key `tc`)
  utils/        format.ts (tiền, ngày, tuổi, khongDau), error.ts, print.ts, upload.ts
```

**Feature khớp module backend** (`Services/<Module>`): `nguoi-dung` (đăng nhập/OTP, tài khoản, quản trị tài khoản) · `ho-so` (hồ sơ, sổ tiêm, lịch đề xuất, AI giải thích lịch, tra cứu) · `danh-muc` (quản trị vaccine, hãng/nhóm bệnh, cơ sở, khung giờ; dữ liệu danh mục, ô chọn phường/xã) · `kho` · `dat-lich` (danh mục vaccine công khai, giỏ, đặt lịch, phiếu của tôi, thanh toán, quản trị phiếu) · `tai-co-so` (tiếp nhận, khám, tiêm) · `tcmr` · `thong-bao` · `tro-chuyen` (chat, tư vấn, tài liệu/cấu hình AI) · `thong-ke` · `trang-chu`.

**Quy tắc phụ thuộc** (luật `no-restricted-imports` trong `.oxlintrc.json` chặn khi vi phạm):
- `app` → `features` / `layouts` → `components/ui`, `lib`, `hooks`, `types`, `constants`, `utils`, `config`. Thư mục dùng chung **không** import `features`.
- Ngoài feature chỉ import qua `@/features/<tên>` (`index.ts`); trong feature import đường dẫn đầy đủ `@/features/<tên>/...`, cùng thư mục dùng `./x`. Riêng trang được `app/routes` lazy-load theo đường dẫn `@/features/<tên>/pages/<trang>`.
- Phụ thuộc giữa feature **một chiều, không vòng** (`import/no-cycle`). Hiện tại: `dat-lich` → `ho-so`, `tai-co-so`, `danh-muc`, `nguoi-dung`; `tai-co-so` → `ho-so`, `danh-muc`; `tro-chuyen` → `ho-so`, `nguoi-dung`; `tcmr` → `danh-muc`, `nguoi-dung`; `trang-chu` → `tcmr`, `danh-muc`; các feature còn lại chỉ → `danh-muc`. Hai feature cần nhau thì chuyển phần dùng chung về feature "chủ" hoặc lên `components/ui`/`types` nếu không có nghiệp vụ.
- Thêm thứ cần dùng ở feature khác: export trong `index.ts` của feature đó (`export *` cho module, `export { default as xxxService }` cho service).

**Thêm trang:** `features/<tên>/pages/<trang>/index.tsx` (export default) → đường dẫn trong `app/routes/paths.ts` → một dòng trong `app/routes/index.tsx` (kèm vai trò) → menu `layouts/menu-config.tsx` nếu là trang dashboard. Mỗi trang bắt đầu bằng `<PageHeader />`.

**Cách viết:**
- Gọi API qua `features/<tên>/api/*-service.ts` → `http.get/post/put/del<T>()`; **không** gọi `fetch` trực tiếp. Kiểu khớp DTO backend (camelCase) ở `features/<tên>/types/`.
- Đọc dữ liệu: `useQuery`, query key là hằng `XXX_KEYS` trong hook của feature. Ghi dữ liệu: `useBaseMutation` (tự báo thành công/lỗi + làm mới query). Cảnh báo 409 cần xác nhận: `useXacNhanCanhBao`.
- Form: `Form` của antd; lỗi theo trường từ backend gắn bằng `applyFormErrors(form, error)`.
- Trạng thái hiển thị bằng `<StatusTag map={...} value={...} />`; tiền/ngày/tuổi bằng `utils/format.ts`; in giấy tờ bằng `utils/print.ts` (`inNoiDung`).
- TypeScript `strict`; `import type` cho kiểu (`consistent-type-imports`); so sánh `===` (`eqeqeq`); hook không gọi sau `return` sớm. Prettier: không `;`, nháy đơn, rộng 120, `trailingComma: all`.
- **Ant Design 6**: `Space orientation` (không `direction`), `destroyOnHidden`, `Card variant`, `Descriptions items`, `Alert/notification title` (không `message`), `Dropdown popupRender`, `Steps content`, `Statistic styles={{ content }}`, `Select showSearch={{ ... }}`. Ưu tiên `Flex`.
- Bảng có thể rộng: `scroll={{ x: 'max-content' }}`; giao diện phải dùng được ở màn hẹp.
- Test (Vitest) đặt cạnh code trong `__tests__/` (`*.test.ts`); hàm thuần có logic mới thì viết test.

## 11. Nội dung giao diện

- **Toàn bộ chữ tiếng Việt có dấu**, giọng hành chính – y tế, rõ ràng. Nút bắt đầu bằng động từ cụ thể ("Gửi lời mời", "Lưu kết quả"); xác nhận thao tác phá hủy nói rõ hậu quả.
- Lỗi nói chuyện gì xảy ra + cách khắc phục; trạng thái rỗng nói thiếu gì và cách bắt đầu.
- Thuật ngữ thống nhất: *phiếu đăng ký*, *hồ sơ*, *mũi tiêm*, *đợt tiêm*, *tiêm chủng mở rộng (TCMR)*, *phường/xã*, *lễ tân*.

## 12. Những điều đã cố ý (đừng "sửa" lại)

- Luồng phiếu: `DA_DAT_LICH → CHO_KHAM → CHO_TIEM/TAM_HOAN → HOAN_THANH`, nhánh `DA_HUY`, `QUA_HAN`; **không có bước duyệt**. Thu tiền tại quầy chỉ sau check-in. Lễ tân kiêm thu ngân.
- Khách vãng lai: hồ sơ không cần tài khoản (`HS-yyMMdd-STT`), liên kết vào tài khoản sau bằng số định danh hoặc mã liên kết.
- Kho vaccine tối giản "phục vụ tiêm chủng" (lô, đơn vị, số liều/đơn vị, cộng dồn, báo hủy liều); **không** làm sổ kho, nhà cung cấp, chuỗi lạnh, thu hồi lô.
- TCMR quản lý theo địa bàn phường/xã (2 cấp hành chính từ 1/7/2025, không còn quận); mỗi hồ sơ được mời 1 lần/đợt.
- Cảnh báo lệch độ tuổi chỉ **cảnh báo**, không chặn. Cho đặt lịch trong ngày với khung giờ chưa kết thúc.
- Không làm: vaccine sống (`laVaccineSong`), danh sách người đã tiêm theo số lô, sửa Rule Engine thay mũi theo bệnh (ví dụ 5in1 → Hexaxim) – **chỉ làm khi người dùng yêu cầu**.
- Test chạy trên PostgreSQL thật, không dùng EF InMemory (cần ràng buộc unique, filter index thật).
- **Hệ thống chạy một instance API.** Tác vụ nền (nhắc lịch, tự mời TCMR, đóng phiếu quá hạn, gửi email) chạy trong process API: là cố ý, không thêm khóa phân tán. Hàng đợi email lấy lô bằng EF thường, không `FOR UPDATE SKIP LOCKED` như LLV (LLV chạy nhiều instance).
- **Email gửi qua hàng đợi (mẫu outbox, bảng `NhatKyEmail`)**: xếp hàng cùng giao dịch với dữ liệu nghiệp vụ, `GuiEmailHostedService` gửi theo ưu tiên (OTP trước), thử lại tối đa 3 lần với khoảng chờ tăng dần, đưa lại hàng đợi email kẹt ở `DANG_GUI` quá 5 phút. Không có màn hình xem nhật ký email (người dùng không cần); tra cứu bằng truy vấn bảng.

## 13. Khoảng trống đã biết (đừng giả định đã có)

Chưa có: số thứ tự (STT) xếp hàng khi check-in; báo cho người đã được mời (chưa đăng ký) khi đợt bị hủy; gửi SMS; đồng bộ Hệ thống thông tin tiêm chủng quốc gia; test component/hook frontend (mới có test hàm thuần); CI/CD; ràng buộc CHECK trong CSDL. Danh mục phường/xã lấy từ nguồn tra cứu không chính thức, cần đối chiếu danh mục của Cục Thống kê.
