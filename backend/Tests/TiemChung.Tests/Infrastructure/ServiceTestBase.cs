using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Infrastructure.Data;
using Xunit;

namespace TiemChung.Tests.Infrastructure;

/// <summary>
/// Lớp cha cho test tầng Service: mỗi lớp test dùng chung 1 CSDL đã seed (TestDatabase),
/// mỗi test có DbContext + người dùng giả riêng. Test nên tự tạo dữ liệu mình sửa để không phụ thuộc thứ tự chạy.
/// </summary>
public abstract class ServiceTestBase : IClassFixture<TestDatabase>, IDisposable
{
    protected readonly AppDbContext Db;
    protected readonly FakeCurrentUser CurrentUser = new();
    protected readonly FakeRealtimeNotifier Realtime = new();
    protected readonly FakeEmailSender Email = new();
    protected readonly FakeTinHieuGuiEmail TinHieuEmail = new();

    /// <summary>Hàng đợi email thật trên CSDL test, gửi qua <see cref="Email"/> giả.</summary>
    protected HangDoiEmailService TaoHangDoiEmail() =>
        new(Db, Email, TinHieuEmail, Microsoft.Extensions.Logging.Abstractions.NullLogger<HangDoiEmailService>.Instance);

    /// <summary>Email mới nhất xếp hàng cho địa chỉ này (đọc mã OTP trong test).</summary>
    protected Task<NhatKyEmail> EmailMoiNhatAsync(string nguoiNhan) =>
        Db.NhatKyEmail.AsNoTracking().Where(e => e.NguoiNhan == nguoiNhan).OrderByDescending(e => e.NgayTao).FirstAsync();

    protected ServiceTestBase(TestDatabase database)
    {
        Db = database.CreateContext();
    }

    public void Dispose()
    {
        Db.Dispose();
        GC.SuppressFinalize(this);
    }

    // ---------- Tra cứu dữ liệu mẫu (xem DataSeeder) ----------

    protected TaiKhoan TimTaiKhoan(string soDienThoai) =>
        Db.TaiKhoan.Include(x => x.VaiTro).AsNoTracking().First(x => x.SoDienThoai == soDienThoai);

    protected TaiKhoan NguoiDanMau => TimTaiKhoan("0900000005");
    protected TaiKhoan QuanTriMau => TimTaiKhoan("0900000001");
    protected TaiKhoan LeTanMau => TimTaiKhoan("0900000002");
    protected TaiKhoan BacSiMau => TimTaiKhoan("0900000003");
    protected TaiKhoan DieuDuongMau => TimTaiKhoan("0900000004");

    protected Vaccine TimVaccine(string tenBatDau) => Db.Vaccine.AsNoTracking().First(x => x.TenVaccine.StartsWith(tenBatDau));

    protected HoSoBenhNhan TimHoSo(string hoTen) => Db.HoSoBenhNhan.AsNoTracking().First(x => x.HoTen == hoTen);

    protected void DangNhapNguoiDan() => DangNhap(NguoiDanMau);

    protected void DangNhap(TaiKhoan tk) => CurrentUser.DangNhap(tk.MaTaiKhoan, tk.VaiTro.TenVaiTro, tk.MaCoSo);

    /// <summary>
    /// Ghi nhanh một mũi đã tiêm (tạo kèm phiếu dịch vụ + chi tiết vì lichSuTiem bắt buộc trỏ tới chi tiết phiếu).
    /// </summary>
    protected async Task<LichSuTiem> GhiMuiDaTiemAsync(HoSoBenhNhan hoSo, Vaccine vaccine, DateOnly ngayTiem, int muiThu = 1)
    {
        var coSo = await Db.CoSoYTe.FirstAsync();
        var khungGio = await Db.KhungGio.FirstAsync();
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = hoSo.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = coSo.MaCoSo, MaKhungGio = khungGio.MaKhungGio,
            TongTien = vaccine.Gia, TrangThai = TrangThaiPhieu.HoanThanh,
            TrangThaiThanhToan = TrangThaiThanhToanPhieu.DaThanhToan, NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
        };
        var chiTiet = new ChiTietPhieuDangKy
        {
            Phieu = phieu, MaVaccine = vaccine.MaVaccine, MuiThu = muiThu, DonGia = vaccine.Gia, TrangThai = TrangThaiChiTiet.DaTiem,
        };
        var lichSu = new LichSuTiem
        {
            MaHoSo = hoSo.MaHoSo, ChiTiet = chiTiet, MaVaccine = vaccine.MaVaccine, MaCoSo = coSo.MaCoSo, MuiThu = muiThu,
            NgayTiem = DateTime.SpecifyKind(ngayTiem.ToDateTime(new TimeOnly(9, 0)), DateTimeKind.Utc), TrangThai = TrangThaiLichSu.HoanTat,
        };
        Db.AddRange(phieu, chiTiet, lichSu);
        await Db.SaveChangesAsync();
        return lichSu;
    }

    /// <summary>Tạo nhanh một tài khoản người dân mới (có 1 hồ sơ bản thân) để test không đụng dữ liệu mẫu.</summary>
    /// <summary>Phường Thanh Khê – cùng phường với trạm y tế mẫu tổ chức đợt TCMR trong test.</summary>
    protected const string PhuongThanhKhe = "20209";
    protected const string PhuongHaiChau = "20242";

    protected async Task<(TaiKhoan TaiKhoan, HoSoBenhNhan HoSo)> TaoNguoiDanMoiAsync(
        DateOnly? ngaySinhHoSo = null, string? maPhuongXa = PhuongThanhKhe)
    {
        var vaiTro = await Db.VaiTro.FirstAsync(x => x.TenVaiTro == VaiTros.NguoiDan);
        var sdt = "09" + Random.Shared.Next(10_000_000, 99_999_999);
        var tk = new TaiKhoan
        {
            MaVaiTro = vaiTro.MaVaiTro, VaiTro = vaiTro, HoTen = "Người dân test", SoDienThoai = sdt, Email = $"{sdt}@test.local",
            MatKhau = BCrypt.Net.BCrypt.HashPassword(TestDatabase.MatKhauMau), TrangThai = TrangThaiTaiKhoan.HoatDong,
            NgayTao = DateTime.UtcNow,
        };
        var hoSo = new HoSoBenhNhan
        {
            TaiKhoan = tk, HoTen = "Hồ sơ test", NgaySinh = ngaySinhHoSo ?? new DateOnly(2000, 1, 1),
            GioiTinh = GioiTinh.Nu, QuanHe = QuanHe.BanThan, MaPhuongXa = maPhuongXa, NgayTao = DateTime.UtcNow,
        };
        Db.AddRange(tk, hoSo);
        await Db.SaveChangesAsync();
        return (tk, hoSo);
    }
}
