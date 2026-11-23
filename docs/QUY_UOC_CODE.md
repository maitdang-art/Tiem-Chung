# Quy ước code – Website tiêm chủng Đà Nẵng

Tài liệu này là "luật chơi" chung cho cả backend và frontend. Cấu trúc theo cùng phong cách dự án LLV
(Services + Interfaces, Dtos theo Requests/Responses, ApiResponse, exception theo mã HTTP; frontend chia services / hooks / pages).

## 1. Chạy dự án

```bash
docker compose up -d db                      # PostgreSQL ở cổng 5433
cd backend/src/TiemChung.Api && dotnet run -lp http   # API: http://localhost:5111, tài liệu API: /scalar
cd frontend && npm install && npm run dev        # http://localhost:5173 (proxy /api, /hubs, /uploads sang backend)
cd backend && dotnet test                         # cần container db đang chạy
```

Lần chạy đầu backend tự migrate + seed dữ liệu mẫu (xem `Infrastructure/Data/Seed`). Mật khẩu mọi tài khoản mẫu nằm ở
`appsettings.Development.json` → `Seed:MatKhauMacDinh`.

| Tài khoản mẫu (SĐT) | Vai trò | Cơ sở |
|---|---|---|
| 0900000001 | Quản trị viên | — |
| 0900000002 / 0900000012 | Lễ tân & Thu ngân | Trung tâm Hải Châu / Trạm Thanh Khê |
| 0900000003 / 0900000013 | Bác sĩ | Hải Châu / Thanh Khê |
| 0900000004 / 0900000014 | Điều dưỡng | Hải Châu / Thanh Khê |
| 0900000005 | Người dân (chị Lan, có 3 hồ sơ: bản thân, bé An 2 tháng, bé Bình 4 tuổi) | — |

## 2. Backend (.NET 10)

```
backend/
├── TiemChung.Domain/          Entities (SINH TỰ ĐỘNG từ ERD – không sửa tay), Constants/HangSo.cs (giá trị trạng thái)
├── TiemChung.Application/     Nghiệp vụ – không phụ thuộc Infrastructure
│   ├── Common/Interfaces/     IAppDbContext (sinh từ ERD), ICurrentUser, IEmailSender, IRealtimeNotifier, IFileStorage…
│   ├── Common/Models/         ApiResponse<T>, ApiErrorResponse, BaseQuery, BasePaginationResponse<T>, ToPageAsync()
│   ├── Common/Exceptions/     BadRequest(400) Unauthorized(401) Forbidden(403) NotFound(404) Conflict(409) TooManyRequests(429)
│   ├── Common/Utilities/      GioVietNam (giờ VN, tuổi theo tháng)
│   ├── Dtos/<Domain>/Requests|Responses/   namespace khớp thư mục
│   ├── Services/              <Ten>Service.cs  +  Services/Interfaces/I<Ten>Service.cs
│   └── Options/
├── TiemChung.Infrastructure/  AppDbContext + Migrations + Seed; cài đặt dịch vụ ngoài (email, file, JWT, BCrypt, VNPay, AI…)
├── TiemChung.Api/             Controllers/Api (mỏng), Hubs/AppHub (SignalR), Common/Middlewares, Program.cs
└── Tests/TiemChung.Tests/     xUnit; test Service chạy trên PostgreSQL thật (mỗi lớp test 1 CSDL riêng đã seed)
```

**Quy tắc**

- **Service**: `public class XxxService(IAppDbContext db, ICurrentUser currentUser, …) : IXxxService`. Được đăng ký DI **tự động**
  theo tên (DependencyInjection.cs) – không cần sửa Program.cs.
- **Controller** chỉ nhận request → gọi service → trả `ApiResponse<T>.Ok(data, "message tiếng Việt")`. Không có logic.
  Route tiếng Việt không dấu, kebab-case: `api/phieu-dang-ky`, `api/quan-tri/vaccine`. Phân quyền bằng
  `[Authorize(Roles = VaiTros.QuanTriVien)]` (hằng trong `Domain/Constants/HangSo.cs`).
- **Lỗi nghiệp vụ** ném exception ở `Common/Exceptions` với message tiếng Việt hiển thị thẳng cho người dùng. Không trả null/false để báo lỗi.
- **Validate đầu vào** bằng DataAnnotations trên record Request (message tiếng Việt). Ràng buộc nghiệp vụ (tuổi, khoảng cách mũi,
  hết chỗ…) kiểm tra trong service.
- **Trạng thái / loại** luôn dùng hằng trong `HangSo.cs`, không gõ chuỗi. Thiếu hằng thì thêm vào đúng class.
- **Thời gian**: cột TIMESTAMP lưu `DateTime.UtcNow`. Ngày/giờ địa phương (khung giờ, lịch tiêm, tuổi) dùng `GioVietNam.Today/Now`.
- **Truy vấn**: chiếu thẳng sang DTO bằng `.Select(...)`, phân trang bằng `.ToPageAsync(query)`. Không trả entity ra API.
- **Dùng lại**: lịch tiêm/kiểm tra điều kiện tiêm → `ILichTiemRuleEngine`; tạo thông báo → `IThongBaoService`;
  kiểm tra quyền hồ sơ → `IHoSoService.KiemTraQuyenAsync`; đẩy realtime → `IRealtimeNotifier` (+ `NhomRealtime`).
- **Khóa chính** là chuỗi có ý nghĩa (`DV-6T1-SAN-01`, `PDK-DV-261113-003`…), **tự sinh khi SaveChanges** – service
  không gán mã, chỉ cần `db.Add(...)` rồi đọc lại khóa sau khi lưu. Quy tắc từng bảng nằm duy nhất ở
  `Infrastructure/Data/MaKhoa/QuyTacMaKhoaChinh.cs`; thêm bảng mới thì thêm 1 dòng quy tắc + thêm vào `ThuTu` (bảng cha trước).
  Không cho sửa trường nằm trong mã (báo `BadRequestException` hướng dẫn tạo bản ghi mới). Bảng mã: `docs/SERVICE_VA_API.md` mục 0.
- **Đổi CSDL**: sửa ERD `.mdj` → `python tools/sinh_entity.py <erd.mdj> <mo_ta.md> backend` → tạo migration mới.
  Không sửa file `*.Generated.cs` và thư mục `Entities/` bằng tay. Index/ràng buộc thêm viết ở `AppDbContext.cs`.
- **Test**: mỗi Service có lớp `XxxServiceTests : ServiceTestBase` (tạo service bằng `new`, dùng `Db`, `CurrentUser`,
  `Realtime`, `Email`; tra dữ liệu mẫu bằng `TimTaiKhoan/TimVaccine/TimHoSo`; tạo dữ liệu riêng bằng `TaoNguoiDanMoiAsync`,
  `GhiMuiDaTiemAsync`). Tên test: `HanhDong_DieuKien_KetQua`. Test API end-to-end dùng `ApiTestFactory`.

## 3. Frontend (React 19 + Vite + TypeScript + Ant Design 6)

```
frontend/src/
├── lib/          http.ts (gọi API, tự gắn/làm mới token, ném ApiError), auth-session, query-client, realtime (SignalR)
├── contexts/     AuthProvider        hooks/  use-auth, use-base-mutation, use-realtime-event, use-ho-so…
├── types/        <domain>.ts – kiểu dữ liệu khớp DTO backend (camelCase)
├── services/     <domain>-service.ts – object các hàm gọi API, export default
├── constants/    roles.ts, status.ts (nhãn + màu mọi trạng thái)
├── routes/       paths.ts (PATHS – mọi đường dẫn), index.tsx (bảng route), rbac-guard.tsx
├── layouts/      public-layout (người dân), dashboard-layout (nhân viên/quản trị, menu ở menu-config.tsx)
├── components/   commons/ (PageHeader, StatusTag…), và component dùng chung giữa các trang
├── pages/<trang>/index.tsx  (+ components/, hooks/ riêng của trang)
└── utils/        format.ts (tiền, ngày, tuổi), error.ts (getApiErrorMessage, applyFormErrors)
```

**Quy tắc**

- Gọi API qua `services/*-service.ts` → `http.get/post/put/del<T>()` (trả `ApiRes<T>`, lấy `.data`). Không gọi `fetch` trực tiếp.
- Đọc dữ liệu: `useQuery` với query key đặt trong hằng `XXX_KEYS`. Ghi dữ liệu: `useBaseMutation` (tự báo thành công/lỗi + làm mới query).
- Form: `Form` của antd; lỗi theo trường từ backend gắn bằng `applyFormErrors(form, error)`.
- Trạng thái hiển thị bằng `<StatusTag map={TRANG_THAI_PHIEU} value={...} />`; tiền/ngày/tuổi bằng `utils/format.ts`.
- Đường dẫn dùng `PATHS` + `toPath()`. Mỗi trang bắt đầu bằng `<PageHeader title=… />`.
- **Ant Design 6**: `Space orientation` (không `direction`), `destroyOnHidden` (không `destroyOnClose`), `Card variant`,
  `Descriptions items={[]}`, `Alert/notification title` (không `message`), `Dropdown popupRender`, `Steps content`.
  Ưu tiên `Flex` cho bố cục.
- Toàn bộ chữ trên giao diện bằng tiếng Việt có dấu. Kiểm tra trước khi xong việc: `npx tsc -b` và `npm run lint` sạch.
