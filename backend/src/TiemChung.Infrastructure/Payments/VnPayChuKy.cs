using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Payments;

/// <summary>
/// Ký và kiểm tra chữ ký tham số theo đặc tả VNPay 2.1.0: lấy các tham số vnp_* khác rỗng (trừ chữ ký),
/// sắp theo tên, nối "key=value" đã URL-encode bằng "&amp;", rồi băm HMAC-SHA512 với HashSecret.
/// </summary>
internal static class VnPayChuKy
{
    public const string DinhDangThoiGian = "yyyyMMddHHmmss";
    private const string TruongChuKy = "vnp_SecureHash";
    private const string TruongLoaiChuKy = "vnp_SecureHashType";
    private const string MaThanhCong = "00";

    public static string TaoUrl(string urlGoc, IReadOnlyDictionary<string, string> thamSo, string khoa)
    {
        var duLieu = ChuoiDuLieu(thamSo);
        return $"{urlGoc}?{duLieu}&{TruongChuKy}={Ky(duLieu, khoa)}";
    }

    public static KetQuaCongThanhToan DocKetQua(IReadOnlyDictionary<string, string> thamSo, string khoa)
    {
        var chuKy = thamSo.GetValueOrDefault(TruongChuKy) ?? "";
        var dungChuKy = CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Ky(ChuoiDuLieu(thamSo), khoa)), Encoding.ASCII.GetBytes(chuKy.ToLowerInvariant()));
        if (!dungChuKy) return new KetQuaCongThanhToan(false, null, 0, false, null);

        // vnp_Amount tính bằng đơn vị nhỏ nhất (x100)
        var soTien = long.TryParse(thamSo.GetValueOrDefault("vnp_Amount"), CultureInfo.InvariantCulture, out var xu) ? xu / 100m : 0;
        var thanhCong = thamSo.GetValueOrDefault("vnp_ResponseCode") == MaThanhCong
                        && (thamSo.GetValueOrDefault("vnp_TransactionStatus") ?? MaThanhCong) == MaThanhCong;
        return new KetQuaCongThanhToan(
            true, thamSo.GetValueOrDefault("vnp_TxnRef"), soTien, thanhCong, thamSo.GetValueOrDefault("vnp_TransactionNo"));
    }

    public static string SoTien(decimal soTien) => ((long)(soTien * 100)).ToString(CultureInfo.InvariantCulture);

    private static string ChuoiDuLieu(IEnumerable<KeyValuePair<string, string>> thamSo) =>
        string.Join('&', thamSo
            .Where(p => p.Key.StartsWith("vnp_", StringComparison.Ordinal) && p.Key is not (TruongChuKy or TruongLoaiChuKy)
                        && !string.IsNullOrEmpty(p.Value))
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => $"{WebUtility.UrlEncode(p.Key)}={WebUtility.UrlEncode(p.Value)}"));

    private static string Ky(string duLieu, string khoa) =>
        Convert.ToHexStringLower(HMACSHA512.HashData(Encoding.UTF8.GetBytes(khoa), Encoding.UTF8.GetBytes(duLieu)));
}
