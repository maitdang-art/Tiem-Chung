using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using TiemChung.Infrastructure.Payments;

namespace TiemChung.Tests.Infrastructure;

/// <summary>
/// Công cụ test VNPay: ký tham số theo tài liệu tích hợp VNPay 2.1.0 (cài đặt độc lập với mã nguồn để đối chiếu)
/// và dựng tham số VNPay gửi về return URL / IPN.
/// </summary>
public static class VnPayThu
{
    public const string TmnCode = "TESTCODE";
    public const string HashSecret = "BIMATTHUNGHIEMVNPAY0123456789ABCDEF";

    public static VnPayGateway TaoGateway() =>
        new(Options.Create(new VnPayOptions { TmnCode = TmnCode, HashSecret = HashSecret }));

    public static string Ky(IReadOnlyDictionary<string, string> thamSo, string khoa = HashSecret)
    {
        var duLieu = string.Join("&", thamSo
            .Where(p => p.Key.StartsWith("vnp_") && p.Key != "vnp_SecureHash" && p.Key != "vnp_SecureHashType" && p.Value != "")
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => WebUtility.UrlEncode(p.Key) + "=" + WebUtility.UrlEncode(p.Value)));
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(khoa));
        return BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(duLieu))).Replace("-", "").ToLowerInvariant();
    }

    public static Dictionary<string, string> DocThamSo(string url) =>
        QueryHelpers.ParseQuery(new Uri(url).Query).ToDictionary(x => x.Key, x => x.Value.ToString());

    /// <summary>Tham số VNPay chuyển về sau khi khách thanh toán (mã phản hồi "00" = thành công, "24" = khách hủy).</summary>
    public static Dictionary<string, string> KetQua(string maThamChieu, decimal soTien, string maPhanHoi = "00", string khoa = HashSecret)
    {
        var thamSo = new Dictionary<string, string>
        {
            ["vnp_TmnCode"] = TmnCode,
            ["vnp_TxnRef"] = maThamChieu,
            ["vnp_Amount"] = ((long)(soTien * 100)).ToString(CultureInfo.InvariantCulture),
            ["vnp_BankCode"] = "NCB",
            ["vnp_OrderInfo"] = "Thanh toan phieu tiem chung",
            ["vnp_PayDate"] = "20261105103000",
            ["vnp_ResponseCode"] = maPhanHoi,
            ["vnp_TransactionStatus"] = maPhanHoi == "00" ? "00" : "02",
            ["vnp_TransactionNo"] = "14123456",
            ["vnp_SecureHashType"] = "HmacSHA512",
        };
        thamSo["vnp_SecureHash"] = Ky(thamSo, khoa);
        return thamSo;
    }
}
