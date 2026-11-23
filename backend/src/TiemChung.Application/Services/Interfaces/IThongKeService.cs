using TiemChung.Application.Dtos.ThongKe;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Thống kê tiêm chủng cho quản trị viên.</summary>
public interface IThongKeService
{
    /// <summary>
    /// Số mũi đã tiêm, phiếu theo trạng thái, doanh thu (thu – hoàn), mũi tiêm theo ngày, top vaccine,
    /// tỷ lệ TCMR/dịch vụ, phản ứng sau tiêm trong khoảng ngày; kèm cảnh báo kho hiện tại.
    /// </summary>
    Task<ThongKeResponse> LayThongKeAsync(ThongKeQuery query, CancellationToken ct = default);
}
