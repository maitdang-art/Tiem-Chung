using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.TaiKhoan.Requests;
using TiemChung.Application.Services.NguoiDung;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Infrastructure.Security;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.NguoiDung;

public class QuanLyTaiKhoanServiceTests : ServiceTestBase
{
    private readonly BCryptPasswordHasher _hasher = new();
    private readonly QuanLyTaiKhoanService _service;

    public QuanLyTaiKhoanServiceTests(TestDatabase database) : base(database)
    {
        _service = new QuanLyTaiKhoanService(Db, CurrentUser, _hasher);
        DangNhap(QuanTriMau);
    }

    private static string SdtMoi() => "08" + Random.Shared.Next(10_000_000, 99_999_999);

    private TaoTaiKhoanRequest Request(string vaiTro = VaiTros.BacSi, string? maCoSo = null) =>
        new("Nhân viên test", SdtMoi(), null, null, vaiTro, maCoSo ?? LeTanMau.MaCoSo, "MatKhau@123");

    private async Task ThemPhienAsync(string maTaiKhoan)
    {
        Db.RefreshToken.Add(new RefreshToken
        {
            MaTaiKhoan = maTaiKhoan, Token = "KHONG-TON-TAI", NgayTao = DateTime.UtcNow,
            NgayHetHan = DateTime.UtcNow.AddDays(7), HetHanKhongHoatDong = DateTime.UtcNow.AddHours(1),
        });
        await Db.SaveChangesAsync();
    }

    [Fact]
    public async Task Tao_NhanVien_DaKichHoatVaBamMatKhau()
    {
        var ma = await _service.TaoAsync(Request());

        var tk = await Db.TaiKhoan.AsNoTracking().FirstAsync(x => x.MaTaiKhoan == ma);
        Assert.Equal(TrangThaiTaiKhoan.HoatDong, tk.TrangThai);
        Assert.NotEqual("MatKhau@123", tk.MatKhau);
        Assert.True(_hasher.Verify("MatKhau@123", tk.MatKhau));
        Assert.Equal(VaiTros.BacSi, (await _service.LayAsync(ma)).VaiTro);
    }

    [Fact]
    public async Task Tao_NhanVienKhongCoCoSo_BaoLoi()
    {
        var req = Request() with { MaCoSo = null };

        await Assert.ThrowsAsync<BadRequestException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Tao_QuanTriVien_KhongGanCoSo()
    {
        var ma = await _service.TaoAsync(Request(VaiTros.QuanTriVien));

        Assert.Null((await _service.LayAsync(ma)).MaCoSo);
    }

    [Fact]
    public async Task Tao_TrungSoDienThoai_BaoXungDot()
    {
        var req = Request() with { SoDienThoai = "0900000005" };

        await Assert.ThrowsAsync<ConflictException>(() => _service.TaoAsync(req));
    }

    [Fact]
    public async Task Khoa_DoiTrangThaiVaHuyMoiPhienDangNhap()
    {
        var ma = await _service.TaoAsync(Request());
        await ThemPhienAsync(ma);

        await _service.KhoaAsync(ma);

        Assert.Equal(TrangThaiTaiKhoan.BiKhoa, (await _service.LayAsync(ma)).TrangThai);
        Assert.False(await Db.RefreshToken.AnyAsync(x => x.MaTaiKhoan == ma));

        await _service.MoKhoaAsync(ma);
        Assert.Equal(TrangThaiTaiKhoan.HoatDong, (await _service.LayAsync(ma)).TrangThai);
    }

    [Fact]
    public async Task Khoa_ChinhMinh_BaoLoi()
    {
        await Assert.ThrowsAsync<BadRequestException>(() => _service.KhoaAsync(QuanTriMau.MaTaiKhoan));
    }

    [Fact]
    public async Task DatLaiMatKhau_MatKhauMoiDungDuoc_VaHuyPhien()
    {
        var ma = await _service.TaoAsync(Request());
        await ThemPhienAsync(ma);

        await _service.DatLaiMatKhauAsync(ma, new DatLaiMatKhauTaiKhoanRequest("MatKhauMoi@1"));

        var tk = await Db.TaiKhoan.AsNoTracking().FirstAsync(x => x.MaTaiKhoan == ma);
        Assert.True(_hasher.Verify("MatKhauMoi@1", tk.MatKhau));
        Assert.False(await Db.RefreshToken.AnyAsync(x => x.MaTaiKhoan == ma));
    }

    [Fact]
    public async Task CapNhat_DoiVaiTro_HuyPhienDeNhanQuyenMoi()
    {
        var req = Request();
        var ma = await _service.TaoAsync(req);
        await ThemPhienAsync(ma);

        await _service.CapNhatAsync(ma, new CapNhatTaiKhoanRequest(
            "Điều dưỡng mới", req.SoDienThoai, "dd.moi@test.local", null, VaiTros.DieuDuong, req.MaCoSo));

        var tk = await _service.LayAsync(ma);
        Assert.Equal(VaiTros.DieuDuong, tk.VaiTro);
        Assert.Equal("dd.moi@test.local", tk.Email);
        Assert.False(await Db.RefreshToken.AnyAsync(x => x.MaTaiKhoan == ma));
    }

    [Fact]
    public async Task CapNhat_NguoiDanThanhNhanVien_BaoLoi()
    {
        var (nguoiDan, _) = await TaoNguoiDanMoiAsync();

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(nguoiDan.MaTaiKhoan, new CapNhatTaiKhoanRequest(
            nguoiDan.HoTen, nguoiDan.SoDienThoai, nguoiDan.Email, null, VaiTros.BacSi, LeTanMau.MaCoSo)));
    }

    [Fact]
    public async Task CapNhat_TuBoQuyenQuanTri_BaoLoi()
    {
        var qt = QuanTriMau;

        await Assert.ThrowsAsync<BadRequestException>(() => _service.CapNhatAsync(qt.MaTaiKhoan, new CapNhatTaiKhoanRequest(
            qt.HoTen, qt.SoDienThoai, qt.Email, null, VaiTros.BacSi, LeTanMau.MaCoSo)));
    }

    [Fact]
    public async Task LayDanhSach_LocTheoVaiTroVaTuKhoa()
    {
        var bacSi = await _service.LayDanhSachAsync(new TaiKhoanQuery { VaiTro = VaiTros.BacSi, PerPage = 100 });
        var timSdt = await _service.LayDanhSachAsync(new TaiKhoanQuery { Filter = "0900000005" });

        Assert.All(bacSi.Data, x => Assert.Equal(VaiTros.BacSi, x.VaiTro));
        Assert.Contains(bacSi.Data, x => x.SoDienThoai == "0900000003");
        Assert.Equal("Nguyễn Thị Lan", Assert.Single(timSdt.Data).HoTen);
    }
}
