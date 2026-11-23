using TiemChung.Application.Dtos.TrangChu;

namespace TiemChung.Application.Services.ThongKe;

/// <summary>Dữ liệu công khai cho trang chủ (không cần đăng nhập).</summary>
public interface ITrangChuService
{
    Task<TrangChuResponse> LayTongQuanAsync(CancellationToken ct = default);
}
