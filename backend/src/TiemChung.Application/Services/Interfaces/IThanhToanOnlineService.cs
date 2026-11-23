using TiemChung.Application.Dtos.DatLich.Responses;

namespace TiemChung.Application.Services.Interfaces;

/// <summary>Thanh toán trực tuyến phiếu dịch vụ qua cổng thanh toán (VNPay). Thu tiền tại quầy do module lễ tân xử lý.</summary>
public interface IThanhToanOnlineService
{
    /// <summary>Tạo giao dịch DANG_XU_LY cho phiếu chưa thanh toán của người dân và trả URL sang cổng thanh toán.</summary>
    Task<TaoThanhToanResponse> TaoAsync(string maPhieu, string diaChiIp, CancellationToken ct = default);

    /// <summary>
    /// Trang kết quả (return URL) gửi lại tham số cổng trả về: kiểm tra chữ ký rồi ghi kết quả.
    /// Gọi lại nhiều lần (hoặc sau IPN) không ghi trùng.
    /// </summary>
    Task<KetQuaThanhToanResponse> XacNhanAsync(IReadOnlyDictionary<string, string> thamSo, CancellationToken ct = default);

    /// <summary>VNPay gọi IPN (server tới server) báo kết quả; phản hồi theo mã RspCode của VNPay.</summary>
    Task<VnPayIpnResponse> XuLyIpnAsync(IReadOnlyDictionary<string, string> thamSo, CancellationToken ct = default);
}
