using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Infrastructure.Payments;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Payments;

public class VnPayGatewayTests
{
    private readonly VnPayGateway _gateway = VnPayThu.TaoGateway();

    [Fact]
    public void TaoUrl_DungDacTaVnPay_ChuKyKhopTaiLieu()
    {
        var url = _gateway.TaoUrlThanhToan(new YeuCauThanhToanOnline("abc123", 1_098_000, "Thanh toan phieu TC1", "127.0.0.1"));

        Assert.StartsWith("https://sandbox.vnpayment.vn/paymentv2/vpcpay.html?", url);
        var thamSo = VnPayThu.DocThamSo(url);
        Assert.Equal("2.1.0", thamSo["vnp_Version"]);
        Assert.Equal("pay", thamSo["vnp_Command"]);
        Assert.Equal(VnPayThu.TmnCode, thamSo["vnp_TmnCode"]);
        Assert.Equal("109800000", thamSo["vnp_Amount"]);
        Assert.Equal("abc123", thamSo["vnp_TxnRef"]);
        Assert.Equal("Thanh toan phieu TC1", thamSo["vnp_OrderInfo"]);
        Assert.Equal("http://localhost:5173/thanh-toan/ket-qua", thamSo["vnp_ReturnUrl"]);
        Assert.Equal(VnPayThu.Ky(thamSo), thamSo["vnp_SecureHash"]);
    }

    [Fact]
    public void DocKetQua_ThamSoHopLe_ThanhCong()
    {
        var ketQua = _gateway.DocKetQua(VnPayThu.KetQua("abc123", 1_098_000));

        Assert.True(ketQua.ChuKyHopLe);
        Assert.True(ketQua.ThanhCong);
        Assert.Equal("abc123", ketQua.MaThamChieu);
        Assert.Equal(1_098_000, ketQua.SoTien);
        Assert.Equal("14123456", ketQua.MaGiaoDich);
    }

    [Fact]
    public void DocKetQua_ChuKyVietHoa_VanHopLe()
    {
        var thamSo = VnPayThu.KetQua("abc123", 1000);
        thamSo["vnp_SecureHash"] = thamSo["vnp_SecureHash"].ToUpperInvariant();

        Assert.True(_gateway.DocKetQua(thamSo).ChuKyHopLe);
    }

    [Fact]
    public void DocKetQua_SuaSoTien_ChuKyKhongHopLe()
    {
        var thamSo = VnPayThu.KetQua("abc123", 1_098_000);
        thamSo["vnp_Amount"] = "100";

        Assert.False(_gateway.DocKetQua(thamSo).ChuKyHopLe);
    }

    [Fact]
    public void DocKetQua_KyBangKhoaKhac_ChuKyKhongHopLe()
    {
        Assert.False(_gateway.DocKetQua(VnPayThu.KetQua("abc123", 1000, khoa: "KHOA_GIA_MAO")).ChuKyHopLe);
        Assert.False(_gateway.DocKetQua(new Dictionary<string, string> { ["vnp_TxnRef"] = "abc123" }).ChuKyHopLe);
    }

    [Fact]
    public void DocKetQua_KhachHuyGiaoDich_KhongThanhCong()
    {
        var ketQua = _gateway.DocKetQua(VnPayThu.KetQua("abc123", 1000, maPhanHoi: "24"));

        Assert.True(ketQua.ChuKyHopLe);
        Assert.False(ketQua.ThanhCong);
    }

    [Fact]
    public void GiaLap_TraVeTrangKetQua_ChuKyChiHopLeVoiChinhPhienDo()
    {
        var options = Options.Create(new VnPayOptions());
        var gateway = new GiaLapPaymentGateway(options, NullLogger<GiaLapPaymentGateway>.Instance);
        var phienKhac = new GiaLapPaymentGateway(options, NullLogger<GiaLapPaymentGateway>.Instance);

        var url = gateway.TaoUrlThanhToan(new YeuCauThanhToanOnline("abc123", 500_000, "Thanh toan", "127.0.0.1"));
        var thamSo = VnPayThu.DocThamSo(url);
        var ketQua = gateway.DocKetQua(thamSo);

        Assert.StartsWith("http://localhost:5173/thanh-toan/ket-qua?", url);
        Assert.True(ketQua.ChuKyHopLe);
        Assert.True(ketQua.ThanhCong);
        Assert.Equal(500_000, ketQua.SoTien);
        Assert.False(phienKhac.DocKetQua(thamSo).ChuKyHopLe);
    }
}
