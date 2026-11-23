using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Đặt lịch tiêm dịch vụ: chọn cơ sở, khung giờ còn chỗ rồi tạo phiếu đăng ký từ giỏ.</summary>
public interface IDatLichService
{
    /// <summary>Cơ sở đang hoạt động còn khung giờ trống từ ngày mai.</summary>
    Task<List<CoSoDatLichResponse>> LayCoSoConChoAsync(CancellationToken ct = default);

    /// <summary>Khung giờ (kể cả đã đầy, ConLai = 0) của một cơ sở trong khoảng ngày, chỉ từ ngày mai trở đi.</summary>
    Task<List<KhungGioTrongResponse>> LayKhungGioAsync(string maCoSo, KhungGioTrongQuery query, CancellationToken ct = default);

    /// <summary>
    /// Tạo phiếu CHO_DUYET từ các vaccine trong giỏ của một hồ sơ: Rule Engine kiểm tra lại theo ngày hẹn, giữ chỗ khung giờ
    /// (không cho đặt quá số lượng), xóa các vaccine đã đặt khỏi giỏ – tất cả trong một giao dịch.
    /// </summary>
    Task<DatLichResponse> DatLichAsync(DatLichRequest request, CancellationToken ct = default);
}
