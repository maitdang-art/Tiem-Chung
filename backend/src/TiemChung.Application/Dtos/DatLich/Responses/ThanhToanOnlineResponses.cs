using System.Text.Json.Serialization;

namespace TiemChung.Application.Dtos.DatLich.Responses;

/// <summary>Giao dịch vừa tạo + URL chuyển người dùng sang cổng thanh toán.</summary>
public record TaoThanhToanResponse(string MaThanhToan, string UrlThanhToan, string TenCong);

public record KetQuaThanhToanResponse(
    string MaThanhToan, string MaPhieu, string SoDon, string TrangThai, decimal SoTien, string? MaGiaoDich, DateTime NgayThanhToan);

/// <summary>Phản hồi IPN theo đúng định dạng VNPay yêu cầu: {"RspCode":"00","Message":"Confirm Success"}.</summary>
public record VnPayIpnResponse(
    [property: JsonPropertyName("RspCode")] string RspCode,
    [property: JsonPropertyName("Message")] string Message)
{
    public static readonly VnPayIpnResponse ThanhCong = new("00", "Confirm Success");
    public static readonly VnPayIpnResponse KhongTimThay = new("01", "Order not found");
    public static readonly VnPayIpnResponse DaXacNhan = new("02", "Order already confirmed");
    public static readonly VnPayIpnResponse SaiSoTien = new("04", "Invalid amount");
    public static readonly VnPayIpnResponse SaiChuKy = new("97", "Invalid signature");
    public static readonly VnPayIpnResponse LoiKhac = new("99", "Unknown error");
}
