using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.QuanLyPhieu;
using TiemChung.Application.Services.DatLich;
using TiemChung.Domain.Constants;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.DatLich;

public class QuanLyPhieuServiceTests : TaiCoSoTestBase
{
    private readonly QuanLyPhieuService _service;

    public QuanLyPhieuServiceTests(TestDatabase database) : base(database)
    {
        _service = new QuanLyPhieuService(Db, TaoThongBaoService());
    }

    [Fact]
    public async Task LayDanhSach_LocTheoCoSoVaLoaiPhieu()
    {
        var v = await TaoVaccineAsync();
        var dichVu = await TaoPhieuDichVuAsync([v]);
        var coSoKhac = await TaoPhieuDichVuAsync([v], maCoSo: LeTanThanhKhe.MaCoSo);

        var ds = await _service.LayDanhSachAsync(new QuanLyPhieuQuery { MaCoSo = CoSoHaiChau, LoaiPhieu = LoaiChuongTrinh.DichVu, PerPage = 100 });

        Assert.Contains(ds.Data, p => p.MaPhieu == dichVu.MaPhieu);
        Assert.DoesNotContain(ds.Data, p => p.MaPhieu == coSoKhac.MaPhieu);
        Assert.All(ds.Data, p => Assert.Equal(LoaiChuongTrinh.DichVu, p.LoaiPhieu));
    }

    [Fact]
    public async Task Huy_PhieuDaThanhToan_HuyMuiTraChoGhiNhanHoanTien()
    {
        var v = await TaoVaccineAsync(gia: 400_000);
        var phieu = await TaoPhieuDichVuAsync([v], TrangThaiPhieu.DaDatLich, daThanhToan: true);

        await _service.HuyAsync(phieu.MaPhieu, new HuyPhieuQuanTriRequest("Cơ sở tạm ngừng tiêm"));

        var sau = await DocPhieuAsync(phieu.MaPhieu);
        Assert.Equal(TrangThaiPhieu.DaHuy, sau.TrangThai);
        Assert.Equal(TrangThaiThanhToanPhieu.HoanTien, sau.TrangThaiThanhToan);
        Assert.All(sau.DsChiTietPhieuDangKy, c => Assert.Equal(TrangThaiChiTiet.DaHuy, c.TrangThai));
        Assert.Equal(0, (await Db.KhungGio.AsNoTracking().FirstAsync(k => k.MaKhungGio == phieu.MaKhungGio)).SoLuongDaDat);
        Assert.True(await Db.ThongBao.AnyAsync(t => t.MaPhieu == phieu.MaPhieu && t.MaNguoiNhan == phieu.MaTaiKhoan));
    }

    [Fact]
    public async Task Huy_PhieuDaHoanThanh_BaoXungDot()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], TrangThaiPhieu.HoanThanh, TrangThaiChiTiet.DaTiem);

        await Assert.ThrowsAsync<ConflictException>(() => _service.HuyAsync(phieu.MaPhieu, new HuyPhieuQuanTriRequest("x")));
    }

    [Fact]
    public async Task LayChiTiet_CoTenCoSoVaThanhToan()
    {
        var phieu = await TaoPhieuDichVuAsync([await TaoVaccineAsync()], daThanhToan: true);

        var ct = await _service.LayChiTietAsync(phieu.MaPhieu);

        Assert.Equal(phieu.SoDon, ct.Phieu.SoDon);
        Assert.False(string.IsNullOrEmpty(ct.TenCoSo));
    }
}
