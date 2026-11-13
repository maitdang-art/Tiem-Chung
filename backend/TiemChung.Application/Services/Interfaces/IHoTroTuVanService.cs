using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Bàn tư vấn của nhân viên (lễ tân): nhận yêu cầu "Gặp nhân viên", trả lời và đóng cuộc trò chuyện.</summary>
public interface IHoTroTuVanService
{
    Task<BasePaginationResponse<CuocTroChuyenResponse>> LayDanhSachAsync(CuocTroChuyenQuery query, CancellationToken ct = default);

    /// <summary>Toàn bộ lịch sử, gồm cả phần người dân đã chat với AI.</summary>
    Task<ChiTietCuocTroChuyenResponse> LayAsync(string maCuocTroChuyen, CancellationToken ct = default);

    Task<CuocTroChuyenResponse> TiepNhanAsync(string maCuocTroChuyen, CancellationToken ct = default);
    Task<TinNhanResponse> GuiTinNhanAsync(string maCuocTroChuyen, GuiTinNhanRequest request, CancellationToken ct = default);
    Task<CuocTroChuyenResponse> DongAsync(string maCuocTroChuyen, CancellationToken ct = default);

    /// <summary>Đánh dấu đã đọc các tin của người dân.</summary>
    Task DanhDauDaDocAsync(string maCuocTroChuyen, CancellationToken ct = default);
}
