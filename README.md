# Website tiêm chủng thành phố Đà Nẵng (ứng dụng AI)

Đồ án tốt nghiệp: hệ thống đặt lịch tiêm chủng dịch vụ, quản lý tiêm chủng mở rộng (TCMR), quy trình tiêm tại cơ sở
(khám sàng lọc → tiêm → theo dõi sau tiêm) và trợ lý AI tư vấn (Rule Engine + giải thích bằng AI, RAG trên tài liệu tri thức).

| Thành phần | Công nghệ |
|---|---|
| Backend | ASP.NET Core (.NET 10), EF Core, RESTful API, JWT + refresh token, SignalR |
| Frontend | ReactJS 19 + TypeScript (Vite), Ant Design 6, TanStack Query |
| CSDL | PostgreSQL (Docker) |
| AI | Rule Engine lịch tiêm (C#) + LLM (Claude) giải thích, RAG trên tài liệu |
| Kiểm thử | xUnit trên PostgreSQL thật, kiểm thử API end-to-end |

## Chạy trên máy phát triển

Yêu cầu: .NET SDK 10, Node.js LTS, Docker Desktop.

```bash
# 1. CSDL (PostgreSQL ở cổng 5433)
docker compose up -d db

# 2. Cấu hình local (chỉ làm một lần): chép file mẫu rồi điền giá trị, file này không đưa lên git
cd backend/src/TiemChung.Api
cp appsettings.example.json appsettings.Development.json
dotnet user-secrets set "Jwt:Secret" "<chuỗi ngẫu nhiên tối thiểu 32 ký tự>"

# 3. Backend – tự migrate + nạp dữ liệu mẫu ở lần chạy đầu
dotnet run -lp http                 # http://localhost:5111 ; tài liệu API: http://localhost:5111/scalar

# 4. Frontend
cd ../../../frontend
npm install
npm run dev                         # http://localhost:5173

# 5. Kiểm thử backend (cần container db đang chạy)
cd ../backend && dotnet test
```

Quy ước kiến trúc và code (cho người và AI agent): [AGENTS.md](AGENTS.md). Danh sách service, API, bảng mã khóa chính: [docs/SERVICE_VA_API.md](docs/SERVICE_VA_API.md).

Tài khoản mẫu (mật khẩu chung là `Seed:MatKhauMacDinh` trong cấu hình dev):

| Số điện thoại | Vai trò | Cơ sở |
|---|---|---|
| 0900000001 | Quản trị viên | — |
| 0900000002 / 0900000012 | Lễ tân & Thu ngân | Trung tâm Hải Châu / Trạm Thanh Khê |
| 0900000003 / 0900000013 | Bác sĩ | Hải Châu / Thanh Khê |
| 0900000004 / 0900000014 | Điều dưỡng | Hải Châu / Thanh Khê |
| 0900000005 | Người dân (chị Lan: bản thân, bé An 2 tháng, bé Bình 4 tuổi) | — |

Kiểm tra trước khi commit: `cd backend && dotnet build TiemChung.slnx && dotnet test Tests/TiemChung.Tests` và `cd frontend && npm run check`.

### Cấu hình

Toàn bộ biến cấu hình kèm giải thích nằm trong [backend/src/TiemChung.Api/appsettings.example.json](backend/src/TiemChung.Api/appsettings.example.json)
(frontend: [frontend/.env.example](frontend/.env.example)). Giá trị bí mật đặt bằng `dotnet user-secrets`, không ghi vào file trong git.

| Mục | Bắt buộc | Để trống thì |
|---|---|---|
| `Jwt:Secret` | **Có** (≥ 32 ký tự) | Ứng dụng không khởi động |
| `ConnectionStrings:Default` | Có | Dùng giá trị trong `appsettings.Development.json` (khớp docker-compose) |
| `Smtp:*` – Gmail *(bên thứ 3)* | Không | Không gửi mail; nội dung mail (kể cả OTP) ghi ra log |
| `VnPay:*` *(bên thứ 3)* | Không | Dùng cổng thanh toán giả lập để chạy thử |
| `Ai:ApiKey` – Anthropic *(bên thứ 3)* | Không | Trợ lý AI chạy chế độ ngoại tuyến (tài liệu + Rule Engine) |

## Cấu trúc

```
source/
├── AGENTS.md       Quy ước kiến trúc, code, nghiệp vụ đã chốt (CLAUDE.md import file này)
├── backend/        TiemChung.slnx, Directory.Build.props, Directory.Packages.props, global.json
│   ├── src/        TiemChung.Domain | Application (Services/<Module>) | Infrastructure | Api
│   └── Tests/      TiemChung.Tests (xUnit trên PostgreSQL thật)
├── frontend/       React + Vite: src/app, src/features/<tên>, src/components/ui, src/lib…
├── tools/          sinh_entity.py (sinh entity + DbContext từ ERD StarUML), script sửa ERD
├── docs/           SERVICE_VA_API.md
└── docker-compose.yml
```

Entity và cấu hình EF Core được **sinh tự động từ ERD** (`126_ERD_DangThanhMai_2123.mdj`):

```bash
python tools/sinh_entity.py ../126_ERD_DangThanhMai_2123.mdj ../mo_ta_co_so_du_lieu.md backend
cd backend && dotnet ef migrations add <TenMigration> -p src/TiemChung.Infrastructure -s src/TiemChung.Api -o Data/Migrations
```
