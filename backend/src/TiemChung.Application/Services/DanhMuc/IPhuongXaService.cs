using TiemChung.Application.Dtos.PhuongXa;

namespace TiemChung.Application.Services.DanhMuc;

/// <summary>Danh mục phường/xã (dữ liệu nạp sẵn, chỉ đọc).</summary>
public interface IPhuongXaService
{
    Task<List<PhuongXaResponse>> LayDanhSachAsync(CancellationToken ct = default);
}
