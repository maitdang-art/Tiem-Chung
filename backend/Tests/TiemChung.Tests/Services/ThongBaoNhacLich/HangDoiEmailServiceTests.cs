using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;
using TiemChung.Tests.Infrastructure;
using Xunit;

namespace TiemChung.Tests.Services.ThongBaoNhacLich;

public class HangDoiEmailServiceTests(TestDatabase database) : ServiceTestBase(database)
{
    private static string DiaChi() => $"em{Guid.NewGuid():N}@test.local";

    private async Task<string> XepHangAsync(HangDoiEmailService hangDoi, string den, string loai = LoaiThongBao.NhacLichTiem)
    {
        hangDoi.Them(den, "Tiêu đề", "Nội dung", loai);
        await Db.SaveChangesAsync();
        return (await EmailMoiNhatAsync(den)).MaEmail;
    }

    private Task<NhatKyEmail> DocAsync(string maEmail) => Db.NhatKyEmail.AsNoTracking().FirstAsync(e => e.MaEmail == maEmail);

    /// <summary>
    /// Bỏ qua khoảng chờ thử lại: lùi thời điểm thử gần nhất về quá khứ. Xóa bộ nhớ theo dõi của context để lần gửi sau
    /// đọc lại từ CSDL như tác vụ nền thật (mỗi lô một scope mới).
    /// </summary>
    private async Task LuiLanThuAsync(string maEmail)
    {
        await Db.NhatKyEmail.Where(e => e.MaEmail == maEmail)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.LanThuCuoi, DateTime.UtcNow.AddHours(-1)));
        Db.ChangeTracker.Clear();
    }

    [Fact]
    public async Task Them_SinhMaVaUuTien_ChuaGui()
    {
        var den = DiaChi();
        var ma = await XepHangAsync(TaoHangDoiEmail(), den, LoaiEmail.Otp);

        var e = await DocAsync(ma);
        Assert.StartsWith("EM-", ma);
        Assert.Equal(TrangThaiEmail.ChoGui, e.TrangThai);
        Assert.Equal(100, e.UuTien);
        Assert.DoesNotContain(Email.DaGui, x => x.Den == den);
    }

    [Fact]
    public async Task GuiLo_ThanhCong_GhiDaGuiVaThoiDiem()
    {
        var hangDoi = TaoHangDoiEmail();
        var den = DiaChi();
        var ma = await XepHangAsync(hangDoi, den);

        await hangDoi.GuiLoAsync();

        var e = await DocAsync(ma);
        Assert.Equal(TrangThaiEmail.DaGui, e.TrangThai);
        Assert.NotNull(e.NgayGui);
        Assert.Contains(Email.DaGui, x => x.Den == den);
    }

    [Fact]
    public async Task GuiLo_OtpGuiTruocEmailUuTienThap()
    {
        var hangDoi = TaoHangDoiEmail();
        var thuong = DiaChi();
        var otp = DiaChi();
        await XepHangAsync(hangDoi, thuong, LoaiThongBao.MoiTiemTcmr);
        await XepHangAsync(hangDoi, otp, LoaiEmail.Otp);

        await hangDoi.GuiLoAsync();

        var thuTu = Email.DaGui.Select(x => x.Den).ToList();
        Assert.True(thuTu.IndexOf(otp) < thuTu.IndexOf(thuong));
    }

    [Fact]
    public async Task GuiLo_SmtpLoi_ThuLaiCoGianCach_QuaBaLanThiThatBai()
    {
        var hangDoi = TaoHangDoiEmail();
        var ma = await XepHangAsync(hangDoi, DiaChi());
        Email.LoiKhiGui = new InvalidOperationException("Không kết nối được SMTP", new IOException("5.7.8 Sai mật khẩu ứng dụng"));

        await hangDoi.GuiLoAsync();
        var lan1 = await DocAsync(ma);
        Assert.Equal(TrangThaiEmail.ChoGui, lan1.TrangThai);
        Assert.Equal(1, lan1.SoLanThu);
        Assert.Contains("Sai mật khẩu ứng dụng", lan1.LoiGanNhat); // giữ cả lỗi bên trong

        // Chưa hết khoảng chờ thì chưa thử lại
        await hangDoi.GuiLoAsync();
        Assert.Equal(1, (await DocAsync(ma)).SoLanThu);

        for (var i = 0; i < 2; i++)
        {
            await LuiLanThuAsync(ma);
            await hangDoi.GuiLoAsync();
        }
        var cuoi = await DocAsync(ma);
        Assert.Equal(TrangThaiEmail.ThatBai, cuoi.TrangThai);
        Assert.Equal(HangDoiEmailService.SoLanThuToiDa, cuoi.SoLanThu);
    }

    [Fact]
    public async Task GuiLo_EmailKetDangGui_DuaLaiHangDoiRoiGui()
    {
        var hangDoi = TaoHangDoiEmail();
        var den = DiaChi();
        var ma = await XepHangAsync(hangDoi, den);
        // Giả lập máy chủ tắt khi email đang gửi dở 10 phút trước
        await Db.NhatKyEmail.Where(e => e.MaEmail == ma).ExecuteUpdateAsync(s => s
            .SetProperty(e => e.TrangThai, TrangThaiEmail.DangGui)
            .SetProperty(e => e.LanThuCuoi, DateTime.UtcNow.AddMinutes(-10)));
        Db.ChangeTracker.Clear();

        await hangDoi.GuiLoAsync();

        Assert.Equal(TrangThaiEmail.DaGui, (await DocAsync(ma)).TrangThai);
        Assert.Contains(Email.DaGui, x => x.Den == den);
    }

    [Fact]
    public async Task GuiLo_ChuaCauHinhSmtp_GhiTrangThaiRieng()
    {
        var hangDoi = TaoHangDoiEmail();
        var ma = await XepHangAsync(hangDoi, DiaChi());
        Email.DaCauHinh = false;

        await hangDoi.GuiLoAsync();

        Assert.Equal(TrangThaiEmail.ChuaCauHinh, (await DocAsync(ma)).TrangThai);
    }
}
