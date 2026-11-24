using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.Auth.Requests;
using TiemChung.Application.Dtos.Auth.Responses;
using TiemChung.Application.Options;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.NguoiDung;

public class AuthService(
    IAppDbContext db, IPasswordHasher hasher, ITokenService tokens, IHangDoiEmailService hangDoiEmail, IOptions<JwtOptions> options)
    : IAuthService
{
    private static readonly TimeSpan HanOtp = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan GiuaHaiLanGuiOtp = TimeSpan.FromSeconds(60);
    private readonly JwtOptions _opt = options.Value;

    // ---------------- Đăng nhập / phiên ----------------

    public async Task<TokenResponse> DangNhapAsync(DangNhapRequest request, CancellationToken ct = default)
    {
        var ten = request.TenDangNhap.Trim().ToLowerInvariant();
        var tk = await TaiKhoanDayDu().FirstOrDefaultAsync(x => x.SoDienThoai == ten || x.Email == ten || x.Cccd == ten, ct);

        if (tk is null || !hasher.Verify(request.MatKhau, tk.MatKhau))
            throw new UnauthorizedException("Sai tên đăng nhập hoặc mật khẩu.");
        KiemTraDuocDangNhap(tk);
        return await CapTokenAsync(tk, ct);
    }

    public async Task<TokenResponse> LamMoiTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var bam = Bam(refreshToken);
        var rt = await db.RefreshToken.FirstOrDefaultAsync(x => x.Token == bam, ct);
        var now = DateTime.UtcNow;
        if (rt is null || rt.NgayHetHan <= now || rt.HetHanKhongHoatDong <= now)
            throw new UnauthorizedException("Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.");

        var tk = await TaiKhoanDayDu().FirstAsync(x => x.MaTaiKhoan == rt.MaTaiKhoan, ct);
        KiemTraDuocDangNhap(tk);

        // Xoay vòng: token cũ bị hủy, cấp token mới
        db.RefreshToken.Remove(rt);
        return await CapTokenAsync(tk, ct);
    }

    public Task DangXuatAsync(string refreshToken, CancellationToken ct = default)
    {
        var bam = Bam(refreshToken);
        return db.RefreshToken.Where(x => x.Token == bam).ExecuteDeleteAsync(ct);
    }

    public async Task<NguoiDungResponse> LayThongTinAsync(string maTaiKhoan, CancellationToken ct = default) =>
        ToResponse(await TaiKhoanDayDu().FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan, ct)
                   ?? throw new NotFoundException("Không tìm thấy tài khoản."));

    // ---------------- Đăng ký + OTP ----------------

    public async Task DangKyAsync(DangKyRequest request, CancellationToken ct = default)
    {
        var emailMoi = request.Email.Trim().ToLowerInvariant();
        if (await db.TaiKhoan.AnyAsync(x => x.SoDienThoai == request.SoDienThoai, ct))
            throw new ConflictException("Số điện thoại đã được đăng ký.");
        if (await db.TaiKhoan.AnyAsync(x => x.Email == emailMoi, ct))
            throw new ConflictException("Email đã được đăng ký.");

        var vaiTro = await db.VaiTro.FirstAsync(x => x.TenVaiTro == VaiTros.NguoiDan, ct);
        var tk = new TaiKhoan
        {
            MaVaiTro = vaiTro.MaVaiTro,
            HoTen = request.HoTen.Trim(),
            SoDienThoai = request.SoDienThoai,
            Email = emailMoi,
            MatKhau = hasher.Hash(request.MatKhau),
            TrangThai = TrangThaiTaiKhoan.ChuaKichHoat,
            NgayTao = DateTime.UtcNow,
        };
        db.TaiKhoan.Add(tk);
        await db.SaveChangesAsync(ct);
        await GuiOtpAsync(tk, LoaiOtp.KichHoat, ct);
    }

    public async Task GuiLaiOtpKichHoatAsync(string emailNhan, CancellationToken ct = default)
    {
        var tk = await TimTheoEmailAsync(emailNhan, ct);
        if (tk.TrangThai != TrangThaiTaiKhoan.ChuaKichHoat) throw new BadRequestException("Tài khoản đã được kích hoạt.");
        await GuiOtpAsync(tk, LoaiOtp.KichHoat, ct);
    }

    public async Task<TokenResponse> XacThucOtpAsync(XacThucOtpRequest request, CancellationToken ct = default)
    {
        var tk = await TimTheoEmailAsync(request.Email, ct);
        await DungOtpAsync(tk, LoaiOtp.KichHoat, request.MaOtp, ct);
        tk.TrangThai = TrangThaiTaiKhoan.HoatDong;
        await db.SaveChangesAsync(ct);
        return await CapTokenAsync(await TaiKhoanDayDu().FirstAsync(x => x.MaTaiKhoan == tk.MaTaiKhoan, ct), ct);
    }

    public async Task QuenMatKhauAsync(string emailNhan, CancellationToken ct = default) =>
        await GuiOtpAsync(await TimTheoEmailAsync(emailNhan, ct), LoaiOtp.QuenMatKhau, ct);

    public async Task DatLaiMatKhauAsync(DatLaiMatKhauRequest request, CancellationToken ct = default)
    {
        var tk = await TimTheoEmailAsync(request.Email, ct);
        await DungOtpAsync(tk, LoaiOtp.QuenMatKhau, request.MaOtp, ct);
        tk.MatKhau = hasher.Hash(request.MatKhauMoi);
        await db.SaveChangesAsync(ct);
        await DangXuatMoiThietBiAsync(tk.MaTaiKhoan, ct);
    }

    // ---------------- Tài khoản của tôi ----------------

    public async Task DoiMatKhauAsync(string maTaiKhoan, DoiMatKhauRequest request, CancellationToken ct = default)
    {
        var tk = await db.TaiKhoan.FirstAsync(x => x.MaTaiKhoan == maTaiKhoan, ct);
        if (!hasher.Verify(request.MatKhauCu, tk.MatKhau)) throw new BadRequestException("Mật khẩu hiện tại không đúng.");
        tk.MatKhau = hasher.Hash(request.MatKhauMoi);
        await db.SaveChangesAsync(ct);
        await DangXuatMoiThietBiAsync(maTaiKhoan, ct);
    }

    public async Task<NguoiDungResponse> CapNhatThongTinAsync(
        string maTaiKhoan, CapNhatThongTinRequest request, CancellationToken ct = default)
    {
        var tk = await db.TaiKhoan.FirstAsync(x => x.MaTaiKhoan == maTaiKhoan, ct);
        var emailMoi = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
        if (emailMoi != null && emailMoi != tk.Email && await db.TaiKhoan.AnyAsync(x => x.Email == emailMoi, ct))
            throw new ConflictException("Email đã được dùng cho tài khoản khác.");

        tk.HoTen = request.HoTen.Trim();
        tk.Email = emailMoi;
        tk.Cccd = string.IsNullOrWhiteSpace(request.Cccd) ? null : request.Cccd.Trim();
        await db.SaveChangesAsync(ct);
        return await LayThongTinAsync(maTaiKhoan, ct);
    }

    // ---------------- Hỗ trợ ----------------

    private IQueryable<TaiKhoan> TaiKhoanDayDu() => db.TaiKhoan.Include(x => x.VaiTro).Include(x => x.CoSo);

    private static void KiemTraDuocDangNhap(TaiKhoan tk)
    {
        if (tk.TrangThai == TrangThaiTaiKhoan.BiKhoa) throw new ForbiddenException("Tài khoản đã bị khóa.");
        if (tk.TrangThai == TrangThaiTaiKhoan.ChuaKichHoat)
            throw new ForbiddenException("Tài khoản chưa được kích hoạt. Vui lòng nhập mã OTP đã gửi qua email.");
    }

    private async Task<TaiKhoan> TimTheoEmailAsync(string emailNhan, CancellationToken ct)
    {
        var e = emailNhan.Trim().ToLowerInvariant();
        return await db.TaiKhoan.FirstOrDefaultAsync(x => x.Email == e, ct)
               ?? throw new NotFoundException("Không tìm thấy tài khoản với email này.");
    }

    private async Task GuiOtpAsync(TaiKhoan tk, int loai, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var ganNhat = await db.XacThucOtp.Where(x => x.MaTaiKhoan == tk.MaTaiKhoan && x.LoaiOtp == loai)
            .OrderByDescending(x => x.NgayTao).Select(x => (DateTime?)x.NgayTao).FirstOrDefaultAsync(ct);
        if (ganNhat > now - GiuaHaiLanGuiOtp)
            throw new TooManyRequestsException("Vui lòng chờ 60 giây trước khi yêu cầu mã mới.");

        var ma = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        db.XacThucOtp.Add(new XacThucOtp
        {
            MaTaiKhoan = tk.MaTaiKhoan, MaCode = ma, LoaiOtp = loai, DaSuDung = false, NgayTao = now, NgayHetHan = now + HanOtp,
        });
        // Mã OTP và email chứa mã lưu cùng một lần; tác vụ nền gửi ngay khi được đánh thức
        var mucDich = loai == LoaiOtp.KichHoat ? "kích hoạt tài khoản" : "đặt lại mật khẩu";
        hangDoiEmail.Them(tk.Email!, $"Mã OTP {mucDich}",
            $"Xin chào {tk.HoTen},\n\nMã OTP để {mucDich} của bạn là: {ma}\nMã có hiệu lực trong 5 phút.", LoaiEmail.Otp);
        await db.SaveChangesAsync(ct);
        hangDoiEmail.DanhThuc();
    }

    private async Task DungOtpAsync(TaiKhoan tk, int loai, string ma, CancellationToken ct)
    {
        var otp = await db.XacThucOtp
            .Where(x => x.MaTaiKhoan == tk.MaTaiKhoan && x.LoaiOtp == loai && !x.DaSuDung && x.MaCode == ma)
            .OrderByDescending(x => x.NgayTao).FirstOrDefaultAsync(ct);
        if (otp is null || otp.NgayHetHan <= DateTime.UtcNow) throw new BadRequestException("Mã OTP không đúng hoặc đã hết hạn.");
        otp.DaSuDung = true;
    }

    private Task DangXuatMoiThietBiAsync(string maTaiKhoan, CancellationToken ct) =>
        db.RefreshToken.Where(x => x.MaTaiKhoan == maTaiKhoan).ExecuteDeleteAsync(ct);

    private async Task<TokenResponse> CapTokenAsync(TaiKhoan tk, CancellationToken ct)
    {
        var access = tokens.TaoAccessToken(tk.MaTaiKhoan, tk.HoTen, tk.VaiTro.TenVaiTro, tk.MaCoSo);

        // Chỉ lưu bản băm của refresh token: lộ CSDL cũng không dùng được token
        var refresh = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var now = DateTime.UtcNow;
        db.RefreshToken.Add(new RefreshToken
        {
            MaTaiKhoan = tk.MaTaiKhoan,
            Token = Bam(refresh),
            NgayTao = now,
            NgayHetHan = now.AddDays(_opt.RefreshTokenNgay),
            HetHanKhongHoatDong = now.AddMinutes(_opt.KhongHoatDongPhut),
        });
        await db.SaveChangesAsync(ct);
        return new TokenResponse(access.Token, access.HetHan, refresh, ToResponse(tk));
    }

    private static string Bam(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static NguoiDungResponse ToResponse(TaiKhoan tk) =>
        new(tk.MaTaiKhoan, tk.HoTen, tk.SoDienThoai, tk.Email, tk.Cccd, tk.VaiTro.TenVaiTro, tk.MaCoSo, tk.CoSo?.TenCoSo);
}
