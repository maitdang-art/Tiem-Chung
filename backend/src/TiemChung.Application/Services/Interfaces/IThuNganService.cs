using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Thu ngân: thu tiền tại quầy cho phiếu dịch vụ chưa thanh toán và lập hóa đơn sau khi tiêm xong.</summary>
public interface IThuNganService
{
    /// <summary>Ghi nhận thanh toán tại quầy (tiền mặt / chuyển khoản / thẻ); trả về mã thanh toán.</summary>
    Task<string> ThuTienAsync(string maPhieu, ThuTienRequest request, CancellationToken ct = default);

    /// <summary>Lập hóa đơn (mỗi phiếu một lần) từ các mũi đã tiêm của phiếu dịch vụ đã hoàn thành.</summary>
    Task<HoaDonResponse> LapHoaDonAsync(string maPhieu, LapHoaDonRequest request, CancellationToken ct = default);

    Task<HoaDonResponse> LayHoaDonAsync(string maPhieu, CancellationToken ct = default);
}
