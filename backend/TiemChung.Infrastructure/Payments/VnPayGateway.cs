using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;

namespace TiemChung.Infrastructure.Payments;

/// <summary>Cổng thanh toán VNPay (sandbox/production tùy PaymentUrl), giao thức 2.1.0.</summary>
public class VnPayGateway(IOptions<VnPayOptions> options) : IPaymentGateway
{
    private readonly VnPayOptions _opt = options.Value;

    public string TenCong => "VNPay";

    public string TaoUrlThanhToan(YeuCauThanhToanOnline yeuCau)
    {
        var bayGio = GioVietNam.Now; // VNPay yêu cầu giờ GMT+7
        var thamSo = new Dictionary<string, string>
        {
            ["vnp_Version"] = "2.1.0",
            ["vnp_Command"] = "pay",
            ["vnp_TmnCode"] = _opt.TmnCode,
            ["vnp_Amount"] = VnPayChuKy.SoTien(yeuCau.SoTien),
            ["vnp_CurrCode"] = "VND",
            ["vnp_TxnRef"] = yeuCau.MaThamChieu,
            ["vnp_OrderInfo"] = yeuCau.NoiDung,
            ["vnp_OrderType"] = "other",
            ["vnp_Locale"] = "vn",
            ["vnp_ReturnUrl"] = _opt.ReturnUrl,
            ["vnp_IpAddr"] = yeuCau.DiaChiIp,
            ["vnp_CreateDate"] = bayGio.ToString(VnPayChuKy.DinhDangThoiGian),
            ["vnp_ExpireDate"] = bayGio.AddMinutes(_opt.SoPhutHetHan).ToString(VnPayChuKy.DinhDangThoiGian),
        };
        return VnPayChuKy.TaoUrl(_opt.PaymentUrl, thamSo, _opt.HashSecret);
    }

    public KetQuaCongThanhToan DocKetQua(IReadOnlyDictionary<string, string> thamSo) =>
        VnPayChuKy.DocKetQua(thamSo, _opt.HashSecret);
}
