namespace TiemChung.Application.Services.Interfaces;

/// <summary>Đóng lịch hẹn người dân không đến: DA_DAT_LICH → QUA_HAN, ghi nhận hoàn tiền nếu đã thanh toán trực tuyến.</summary>
public interface IPhieuQuaHanService
{
    /// <summary>
    /// Mặc định: mọi phiếu quá ngày hẹn (khung giờ đã qua, đợt TCMR đã kết thúc).
    /// Truyền <paramref name="maDot"/>: đóng toàn bộ phiếu chưa đến của đợt đó (khi quản trị kết thúc đợt).
    /// Trả về số phiếu đã đóng.
    /// </summary>
    Task<int> DongPhieuQuaHanAsync(string? maDot = null, CancellationToken ct = default);
}
