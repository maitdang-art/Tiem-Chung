using TiemChung.Application.Dtos.NhacLich.Responses;

namespace TiemChung.Application.Services.ThongBaoNhacLich;

/// <summary>Nhắc lịch tự động (tác vụ nền gọi định kỳ; chạy lại nhiều lần không gửi trùng).</summary>
public interface INhacLichService
{
    /// <summary>
    /// Nhắc phiếu đã duyệt có lịch hẹn vào ngày mai (1 lần/phiếu) và mũi tiếp theo có ngày hẹn trong
    /// <see cref="Domain.Constants.TcmrConstants.SoNgayNhacTruocMuiTiep"/> ngày tới (1 lần/mũi đã tiêm).
    /// </summary>
    Task<KetQuaNhacLichResponse> ChayAsync(CancellationToken ct = default);
}
