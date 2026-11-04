using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Cấu hình mô hình AI (mã mô hình, prompt hệ thống, nhiệt độ). Luôn có đúng một cấu hình đang dùng.</summary>
public interface ICauHinhAiService
{
    Task<List<CauHinhAiResponse>> LayDanhSachAsync(CancellationToken ct = default);

    /// <summary>Tạo cấu hình mới; tự bật nếu hệ thống chưa có cấu hình nào đang dùng.</summary>
    Task<Guid> TaoAsync(LuuCauHinhAiRequest request, CancellationToken ct = default);

    Task CapNhatAsync(Guid maCauHinh, LuuCauHinhAiRequest request, CancellationToken ct = default);

    /// <summary>Bật cấu hình này và tắt mọi cấu hình khác.</summary>
    Task KichHoatAsync(Guid maCauHinh, CancellationToken ct = default);

    Task XoaAsync(Guid maCauHinh, CancellationToken ct = default);
}
