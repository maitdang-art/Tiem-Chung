@AGENTS.md

<!-- Toàn bộ quy ước (kiến trúc, phong cách code, hợp đồng API, CSDL, nghiệp vụ đã chốt) nằm trong AGENTS.md để các công cụ AI khác cũng dùng chung. Chỉ thêm ở đây những chỉ dẫn riêng cho Claude Code. -->

## Dành riêng cho Claude Code

- Dùng công cụ Read/Edit/Grep/Glob thay cho lệnh shell tương đương khi có thể. Trả lời người dùng bằng tiếng Việt.
- Máy Windows (Git Bash): tránh heredoc chứa nhiều dấu nháy lồng nhau và chuỗi `\u....` trong script Python/JS ghi file (dễ bị đổi thành ký tự thật); ghi script bằng công cụ Write vào scratchpad rồi chạy. Giữ nguyên kiểu xuống dòng (CRLF/LF) của file khi sửa bằng script (`open(..., newline='')`).
- **API đang chạy giữ khóa `TiemChung.Api.exe`**: dừng tiến trình API trước khi `dotnet test`/`dotnet build` cả solution, chạy lại sau đó (`dotnet run --project backend/src/TiemChung.Api -lp http`, chạy nền).
- Cần CSDL: `docker start tiemchung-db` (bật Docker Desktop trước nếu chưa chạy). Frontend xem bằng preview `frontend` trong `.claude/launch.json` của thư mục cha.
- Đăng nhập thử bằng tài khoản mẫu (README / `docs/QUY_UOC_CODE.md`), mật khẩu là `Seed:MatKhauMacDinh` của môi trường dev; không ghi mật khẩu ra chat.
- Đổi tên API hoặc trường DTO thì tìm và cập nhật luôn `frontend/src/types` + `frontend/src/services` + nơi dùng, vì hai bên dùng chung hợp đồng ở mục 4.
- Sửa ERD bằng script: sao lưu `.mdj` (hậu tố `_truoc_<viec>`) trước khi chạy.
- **Commit không thêm dòng `Co-Authored-By: Claude`** hay chữ ký AI nào trong message/PR (người dùng yêu cầu; quy định này ghi đè hướng dẫn attribution mặc định).
