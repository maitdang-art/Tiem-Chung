using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Lịch tiêm chủng mở rộng quốc gia (LichTiemChuongTrinh) – căn cứ để Rule Engine tính mũi đến hạn.</summary>
public interface ILichTcmrService
{
    /// <summary>Toàn bộ lịch, sắp theo tháng tuổi.</summary>
    Task<List<LichTcmrResponse>> LayDanhSachAsync(CancellationToken ct = default);
    Task<string> TaoAsync(LuuLichTcmrRequest request, CancellationToken ct = default);
    Task CapNhatAsync(string maLichCt, LuuLichTcmrRequest request, CancellationToken ct = default);
    Task XoaAsync(string maLichCt, CancellationToken ct = default);
}
