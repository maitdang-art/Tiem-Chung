using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Options;
using TiemChung.Application.Services.NguoiDung;
using TiemChung.Domain.Constants;
using TiemChung.Infrastructure.Security;
using TiemChung.Tests.Infrastructure;
using Xunit;
using MsOptions = Microsoft.Extensions.Options.Options;

namespace TiemChung.Tests.Services.NguoiDung;

public class AuthServiceTests : ServiceTestBase
{
    private readonly AuthService _service;

    public AuthServiceTests(TestDatabase database) : base(database)
    {
        var opt = MsOptions.Create(new JwtOptions { Secret = new string('k', 48) });
        _service = new AuthService(Db, new BCryptPasswordHasher(), new JwtTokenService(opt), Email, opt);
    }

    [Theory]
    [InlineData("0900000005")]
    [InlineData("lan@tiemchung.local")]
    public async Task DangNhap_DungThongTin_TraVeTokenVaVaiTro(string tenDangNhap)
    {
        var res = await _service.DangNhapAsync(new DangNhapRequest(tenDangNhap, TestDatabase.MatKhauMau));

        Assert.False(string.IsNullOrEmpty(res.AccessToken));
        Assert.Equal(VaiTros.NguoiDan, res.NguoiDung.VaiTro);
        Assert.True(await Db.RefreshToken.AnyAsync(x => x.MaTaiKhoan == res.NguoiDung.MaTaiKhoan));
    }

    [Fact]
    public async Task DangNhap_SaiMatKhau_Bao401()
    {
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _service.DangNhapAsync(new DangNhapRequest("0900000005", "sai-mat-khau")));
    }

    [Fact]
    public async Task LamMoiToken_XoayVongToken_TokenCuKhongDungLaiDuoc()
    {
        var dau = await _service.DangNhapAsync(new DangNhapRequest("0900000002", TestDatabase.MatKhauMau));

        var moi = await _service.LamMoiTokenAsync(dau.RefreshToken);

        Assert.NotEqual(dau.RefreshToken, moi.RefreshToken);
        await Assert.ThrowsAsync<UnauthorizedException>(() => _service.LamMoiTokenAsync(dau.RefreshToken));
    }

    [Fact]
    public async Task DangKy_XacThucOtp_KichHoatTaiKhoan()
    {
        var email = $"moi{Guid.NewGuid():N}@test.local";
        await _service.DangKyAsync(new DangKyRequest("Người mới", "09" + Random.Shared.Next(10_000_000, 99_999_999), email, "123456"));

        // Chưa nhập OTP thì chưa đăng nhập được
        await Assert.ThrowsAsync<ForbiddenException>(() => _service.DangNhapAsync(new DangNhapRequest(email, "123456")));

        var otp = Email.DaGui.Single(x => x.Den == email).NoiDung.Split(": ")[1][..6];
        var res = await _service.XacThucOtpAsync(new XacThucOtpRequest(email, otp));

        Assert.Equal(VaiTros.NguoiDan, res.NguoiDung.VaiTro);
        Assert.Equal(TrangThaiTaiKhoan.HoatDong, (await Db.TaiKhoan.AsNoTracking().FirstAsync(x => x.Email == email)).TrangThai);
    }

    [Fact]
    public async Task DangKy_TrungSoDienThoai_BaoXungDot()
    {
        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.DangKyAsync(new DangKyRequest("Trùng", "0900000005", "khac@test.local", "123456")));
    }

    [Fact]
    public async Task XacThucOtp_SaiMa_BaoLoi()
    {
        var email = $"sai{Guid.NewGuid():N}@test.local";
        await _service.DangKyAsync(new DangKyRequest("Người mới", "09" + Random.Shared.Next(10_000_000, 99_999_999), email, "123456"));

        await Assert.ThrowsAsync<BadRequestException>(() => _service.XacThucOtpAsync(new XacThucOtpRequest(email, "000000")));
    }

    [Fact]
    public async Task QuenMatKhau_DatLai_DangNhapBangMatKhauMoi()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        await _service.QuenMatKhauAsync(tk.Email!);
        var otp = Email.DaGui.Single(x => x.Den == tk.Email).NoiDung.Split(": ")[1][..6];

        await _service.DatLaiMatKhauAsync(new DatLaiMatKhauRequest(tk.Email!, otp, "matkhaumoi"));

        var res = await _service.DangNhapAsync(new DangNhapRequest(tk.SoDienThoai, "matkhaumoi"));
        Assert.Equal(tk.MaTaiKhoan, res.NguoiDung.MaTaiKhoan);
    }

    [Fact]
    public async Task GuiOtpLienTuc_BaoQuaNhieuYeuCau()
    {
        var (tk, _) = await TaoNguoiDanMoiAsync();
        await _service.QuenMatKhauAsync(tk.Email!);

        await Assert.ThrowsAsync<TooManyRequestsException>(() => _service.QuenMatKhauAsync(tk.Email!));
    }
}
