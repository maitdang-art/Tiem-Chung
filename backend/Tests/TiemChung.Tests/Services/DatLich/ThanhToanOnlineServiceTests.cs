using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.DatLich.Requests;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class ThanhToanOnlineServiceTests(TestDatabase database) : DatLichTestBase(database)
{
    private ThanhToanOnlineService Service =>
        new(Db, CurrentUser, VnPayThu.TaoGateway(), NullLogger<ThanhToanOnlineService>.Instance);

    /// <summary>Người dân mới có một phiếu dịch vụ chưa thanh toán và đã bấm "Thanh toán online".</summary>
    private async Task<(PhieuDangKy Phieu, TaoThanhToanResponse GiaoDich)> TaoGiaoDichAsync()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSo, await TaoKhungGioAsync(), Vaxigrip);
        DangNhap(tk);
        return (phieu, await Service.TaoAsync(phieu.MaPhieu, "127.0.0.1"));
    }

    private Task<ThanhToan> DocThanhToanAsync(string ma) => Db.ThanhToan.AsNoTracking().FirstAsync(t => t.MaThanhToan == ma);

    [Fact]
    public async Task Tao_PhieuChuaThanhToan_TaoGiaoDichDangXuLy_TraUrlVnPay()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();

        var thamSo = VnPayThu.DocThamSo(giaoDich.UrlThanhToan);
        Assert.Equal(giaoDich.MaThanhToan, thamSo["vnp_TxnRef"]);
        Assert.Equal(((long)(phieu.TongTien * 100)).ToString(), thamSo["vnp_Amount"]);
        var thanhToan = await DocThanhToanAsync(giaoDich.MaThanhToan);
        Assert.Equal(TrangThaiThanhToan.DangXuLy, thanhToan.TrangThai);
        Assert.Equal(PhuongThucThanhToan.VnPay, thanhToan.PhuongThuc);
        Assert.Equal(phieu.TongTien, thanhToan.SoTien);
    }

    [Fact]
    public async Task Tao_LanThuHai_GiaoDichBoDoTruocDoChuyenThatBai()
    {
        var (phieu, lan1) = await TaoGiaoDichAsync();

        var lan2 = await Service.TaoAsync(phieu.MaPhieu, "127.0.0.1");

        Assert.Equal(TrangThaiThanhToan.ThatBai, (await DocThanhToanAsync(lan1.MaThanhToan)).TrangThai);
        Assert.Equal(TrangThaiThanhToan.DangXuLy, (await DocThanhToanAsync(lan2.MaThanhToan)).TrangThai);
    }

    [Fact]
    public async Task Tao_PhieuDaThanhToanHoacTcmr_BaoXungDot()
    {
        var (tk, hoSo) = await TaoNguoiDanMoiAsync();
        var daThanhToan = await TaoPhieuDichVuAsync(
            hoSo, await TaoKhungGioAsync(), Vaxigrip, trangThaiThanhToan: TrangThaiThanhToanPhieu.DaThanhToan);
        var tcmr = await TaoPhieuTcmrAsync(hoSo);
        DangNhap(tk);

        await Assert.ThrowsAsync<ConflictException>(() => Service.TaoAsync(daThanhToan.MaPhieu, "127.0.0.1"));
        await Assert.ThrowsAsync<ConflictException>(() => Service.TaoAsync(tcmr.MaPhieu, "127.0.0.1"));
    }

    [Fact]
    public async Task Tao_PhieuCuaNguoiKhac_Bao404()
    {
        var (_, hoSoKhac) = await TaoNguoiDanMoiAsync();
        var phieu = await TaoPhieuDichVuAsync(hoSoKhac, await TaoKhungGioAsync(), Vaxigrip);
        DangNhapNguoiDan();

        await Assert.ThrowsAsync<NotFoundException>(() => Service.TaoAsync(phieu.MaPhieu, "127.0.0.1"));
    }

    [Fact]
    public async Task XacNhan_ThanhCong_PhieuDaThanhToan_TrangThaiDuyetGiuNguyen()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();

        var ketQua = await Service.XacNhanAsync(VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien));

        Assert.Equal(TrangThaiThanhToan.ThanhCong, ketQua.TrangThai);
        Assert.Equal("14123456", ketQua.MaGiaoDich);
        Assert.Equal(phieu.SoDon, ketQua.SoDon);
        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, sau.TrangThaiThanhToan);
        Assert.Equal(TrangThaiPhieu.DaDatLich, sau.TrangThai);
    }

    [Fact]
    public async Task XacNhan_GoiLaiRoiIpnVeSau_KhongGhiTrung()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();
        var thamSo = VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien);

        var lan1 = await Service.XacNhanAsync(thamSo);
        var lan2 = await Service.XacNhanAsync(thamSo);
        var ipn = await Service.XuLyIpnAsync(thamSo);

        Assert.Equal(lan1, lan2);
        Assert.Equal(VnPayIpnResponse.DaXacNhan, ipn);
        Assert.Equal(TrangThaiThanhToan.ThanhCong, Assert.Single((await DocPhieuAsync(phieu.MaPhieu)).DsThanhToan).TrangThai);
    }

    [Fact]
    public async Task XacNhan_KhachHuyGiaoDich_ThatBai_PhieuVanChuaThanhToan()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();

        var ketQua = await Service.XacNhanAsync(VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien, maPhanHoi: "24"));

        Assert.Equal(TrangThaiThanhToan.ThatBai, ketQua.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.ChuaThanhToan, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }

    [Fact]
    public async Task XacNhan_SaiChuKy_BaoLoi_KhongCapNhat()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();
        var thamSo = VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien, khoa: "KHOA_GIA_MAO");

        await Assert.ThrowsAsync<BadRequestException>(() => Service.XacNhanAsync(thamSo));
        Assert.Equal(TrangThaiThanhToan.DangXuLy, (await DocThanhToanAsync(giaoDich.MaThanhToan)).TrangThai);
    }

    [Fact]
    public async Task Ipn_TraMaPhanHoiTheoChuanVnPay()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();
        var ma = giaoDich.MaThanhToan;

        Assert.Equal(VnPayIpnResponse.SaiChuKy, await Service.XuLyIpnAsync(VnPayThu.KetQua(ma, phieu.TongTien, khoa: "SAI")));
        Assert.Equal(VnPayIpnResponse.KhongTimThay, await Service.XuLyIpnAsync(VnPayThu.KetQua("KHONG-TON-TAI", 1000)));
        Assert.Equal(VnPayIpnResponse.SaiSoTien, await Service.XuLyIpnAsync(VnPayThu.KetQua(ma, phieu.TongTien - 1000)));
        Assert.Equal(VnPayIpnResponse.ThanhCong, await Service.XuLyIpnAsync(VnPayThu.KetQua(ma, phieu.TongTien)));
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }

    [Fact]
    public async Task XacNhan_GiaoDichBoDoNhungVeSauThanhCong_VanGhiNhan()
    {
        var (phieu, lan1) = await TaoGiaoDichAsync();
        await Service.TaoAsync(phieu.MaPhieu, "127.0.0.1"); // lần 1 bị coi là bỏ dở

        var ketQua = await Service.XacNhanAsync(VnPayThu.KetQua(lan1.MaThanhToan, phieu.TongTien));

        Assert.Equal(TrangThaiThanhToan.ThanhCong, ketQua.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.DaThanhToan, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }

    [Fact]
    public async Task XacNhan_PhieuDaHuyTrongLucThanhToan_GhiNhanHoanTien()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();
        await new PhieuCuaToiService(Db, CurrentUser, new LichTiemRuleEngine(Db), new ThongBaoService(Db, CurrentUser, Realtime)).HuyAsync(phieu.MaPhieu, new HuyPhieuRequest("Đổi lịch"));

        var ketQua = await Service.XacNhanAsync(VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien));

        Assert.Equal(TrangThaiThanhToan.DaHoanTien, ketQua.TrangThai);
        Assert.Equal(phieu.TongTien, (await DocThanhToanAsync(giaoDich.MaThanhToan)).SoTienHoan);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }

    [Fact]
    public async Task XacNhan_PhieuDaQuaHanTrongLucThanhToan_GhiNhanHoanTien()
    {
        var (phieu, giaoDich) = await TaoGiaoDichAsync();
        await Db.PhieuDangKy.Where(p => p.MaPhieu == phieu.MaPhieu)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, TrangThaiPhieu.QuaHan));

        var ketQua = await Service.XacNhanAsync(VnPayThu.KetQua(giaoDich.MaThanhToan, phieu.TongTien));

        Assert.Equal(TrangThaiThanhToan.DaHoanTien, ketQua.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, (await DocPhieuAsync(phieu.MaPhieu)).TrangThaiThanhToan);
    }
}
