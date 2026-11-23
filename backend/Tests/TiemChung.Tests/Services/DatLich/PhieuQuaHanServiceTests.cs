using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Services.DatLich;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class PhieuQuaHanServiceTests : TaiCoSoTestBase
{
    private readonly PhieuQuaHanService _service;

    public PhieuQuaHanServiceTests(TestDatabase database) : base(database)
    {
        _service = new PhieuQuaHanService(Db, TaoThongBaoService());
    }

    [Fact]
    public async Task Dong_PhieuQuaNgayHenDaThanhToan_QuaHanVaGhiHoanTien()
    {
        var v = await TaoVaccineAsync(gia: 400_000);
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.DaDatLich, daThanhToan: true, ngay: GioVietNam.Today.AddDays(-1));

        var soPhieu = await _service.DongPhieuQuaHanAsync();

        Assert.True(soPhieu >= 1);
        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.QuaHan, sau.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, sau.TrangThaiThanhToan);
        Assert.Equal(400_000, Assert.Single(sau.DsThanhToan).SoTienHoan);
        Assert.All(sau.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.MaNguoiNhan == phieu.MaTaiKhoan));
    }

    [Fact]
    public async Task Dong_PhieuHomNayHoacDaCheckIn_KhongDong()
    {
        var v = await TaoVaccineAsync();
        var homNay = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.DaDatLich);
        var daCheckIn = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.ChoKham, ngay: GioVietNam.Today.AddDays(-1));

        await _service.DongPhieuQuaHanAsync();

        Assert.Equal(TrangThaiPhieu.DaDatLich, (await DocPhieuAsync(homNay.MaPhieu)).TrangThai);
        Assert.Equal(TrangThaiPhieu.ChoKham, (await DocPhieuAsync(daCheckIn.MaPhieu)).TrangThai);
    }

    [Fact]
    public async Task Dong_PhieuQuaHan_KhongConChanDatLaiVaccine()
    {
        var v = await TaoVaccineAsync();
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.DaDatLich, ngay: GioVietNam.Today.AddDays(-2));
        var maHoSo = phieu.MaHoSo;

        await _service.DongPhieuQuaHanAsync();

        // Vaccine của phiếu quá hạn không còn được tính là "đang chờ tiêm"
        Assert.False(await Db.ChiTietPhieuDangKy.AnyAsync(c => c.Phieu.MaHoSo == maHoSo
                                                               && QuyDinhDatLich.PhieuDangMo.Contains(c.Phieu.TrangThai)));
    }
}
