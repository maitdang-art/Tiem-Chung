using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;

namespace TiemChung.Infrastructure.Payments;

/// <summary>
/// Cổng thanh toán giả lập – CHỈ DÙNG KHI PHÁT TRIỂN (chưa cấu hình VnPay:TmnCode/HashSecret).
/// Không gọi VNPay: trả thẳng về trang kết quả của frontend với giao dịch thành công, tham số cùng định dạng vnp_*
/// và được ký bằng khóa ngẫu nhiên sinh lúc khởi động, nên backend vẫn kiểm tra chữ ký như với VNPay thật.
/// </summary>
public class GiaLapPaymentGateway(IOptions<VnPayOptions> options, ILogger<GiaLapPaymentGateway> logger) : IPaymentGateway
{
    private readonly string _khoa = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private readonly VnPayOptions _opt = options.Value;

    public string TenCong => "Cổng thanh toán giả lập – chỉ dùng khi phát triển";

    public string TaoUrlThanhToan(YeuCauThanhToanOnline yeuCau)
    {
        logger.LogWarning("[THANH TOÁN GIẢ LẬP – chưa cấu hình VnPay] Giao dịch {MaThamChieu}: {SoTien} đ được coi là thành công",
            yeuCau.MaThamChieu, yeuCau.SoTien);
        var thamSo = new Dictionary<string, string>
        {
            ["vnp_TxnRef"] = yeuCau.MaThamChieu,
            ["vnp_Amount"] = VnPayChuKy.SoTien(yeuCau.SoTien),
            ["vnp_OrderInfo"] = yeuCau.NoiDung,
            ["vnp_BankCode"] = "GIA_LAP",
            ["vnp_ResponseCode"] = "00",
            ["vnp_TransactionStatus"] = "00",
            ["vnp_TransactionNo"] = $"GL{Random.Shared.Next(10_000_000, 99_999_999)}",
            ["vnp_PayDate"] = GioVietNam.Now.ToString(VnPayChuKy.DinhDangThoiGian),
        };
        return VnPayChuKy.TaoUrl(_opt.ReturnUrl, thamSo, _khoa);
    }

    public KetQuaCongThanhToan DocKetQua(IReadOnlyDictionary<string, string> thamSo) => VnPayChuKy.DocKetQua(thamSo, _khoa);
}
