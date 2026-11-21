using TiemChung.Application.Dtos.PhuongXa;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Danh mục phường/xã (dữ liệu nạp sẵn, chỉ đọc).</summary>
public interface IPhuongXaService
{
    Task<List<PhuongXaResponse>> LayDanhSachAsync(CancellationToken ct = default);
}
