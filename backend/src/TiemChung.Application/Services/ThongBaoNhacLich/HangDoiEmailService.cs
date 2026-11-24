using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.ThongBaoNhacLich;

/// <summary>
/// Hệ thống chạy một instance API nên lấy lô bằng EF thường (đánh dấu DANG_GUI rồi lưu), không cần khóa dòng
/// (<c>FOR UPDATE SKIP LOCKED</c>) như khi nhiều instance cùng đọc một hàng đợi.
/// </summary>
public class HangDoiEmailService(
    IAppDbContext db, IEmailSender email, ITinHieuGuiEmail tinHieu, ILogger<HangDoiEmailService> logger) : IHangDoiEmailService
{
    public const int CoLo = 20;
    public const int SoLanThuToiDa = 3;
    /// <summary>Lần thử lại thứ n chờ n × khoảng này sau lần lỗi trước (SMTP lỗi tạm thời thường tự hết sau ít phút).</summary>
    public static readonly TimeSpan GianCachThuLai = TimeSpan.FromSeconds(30);
    /// <summary>Email ở DANG_GUI quá lâu nghĩa là máy chủ đã tắt giữa chừng: đưa lại hàng đợi.</summary>
    public static readonly TimeSpan HetHanDangGui = TimeSpan.FromMinutes(5);

    public void Them(string nguoiNhan, string tieuDe, string noiDung, string loaiEmail, ThongBao? thongBao = null) =>
        db.NhatKyEmail.Add(new NhatKyEmail
        {
            ThongBao = thongBao, NguoiNhan = nguoiNhan, TieuDe = tieuDe, NoiDung = noiDung, LoaiEmail = loaiEmail,
            UuTien = LoaiEmail.UuTien(loaiEmail), TrangThai = TrangThaiEmail.ChoGui, SoLanThu = 0, NgayTao = DateTime.UtcNow,
        });

    public void DanhThuc() => tinHieu.BaoCoEmailMoi();

    public async Task<int> GuiLoAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var ketHan = now - HetHanDangGui;
        await db.NhatKyEmail.Where(e => e.TrangThai == TrangThaiEmail.DangGui && e.LanThuCuoi < ketHan)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.TrangThai, TrangThaiEmail.ChoGui), ct);

        // Lấy dư rồi lọc khoảng chờ thử lại trong bộ nhớ (hàng đợi nhỏ, tránh tính khoảng thời gian theo cột trong SQL)
        var lo = (await db.NhatKyEmail.Where(e => e.TrangThai == TrangThaiEmail.ChoGui)
                .OrderByDescending(e => e.UuTien).ThenBy(e => e.NgayTao)
                .Take(CoLo * 5).ToListAsync(ct))
            .Where(e => e.LanThuCuoi is null || e.LanThuCuoi <= now - GianCachThuLai * e.SoLanThu)
            .Take(CoLo).ToList();
        if (lo.Count == 0) return 0;

        foreach (var e in lo)
        {
            e.TrangThai = TrangThaiEmail.DangGui;
            e.LanThuCuoi = now;
        }
        await db.SaveChangesAsync(ct);

        foreach (var e in lo)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await email.GuiAsync(e.NguoiNhan, e.TieuDe, e.NoiDung, ct);
                e.TrangThai = email.DaCauHinh ? TrangThaiEmail.DaGui : TrangThaiEmail.ChuaCauHinh;
                e.NgayGui = DateTime.UtcNow;
                e.LoiGanNhat = null;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                e.SoLanThu++;
                e.LoiGanNhat = MoTaLoi(ex);
                e.TrangThai = e.SoLanThu >= SoLanThuToiDa ? TrangThaiEmail.ThatBai : TrangThaiEmail.ChoGui;
                logger.LogWarning(ex, "Gửi email {MaEmail} tới {NguoiNhan} lỗi (lần {SoLan}): {Loi}",
                    e.MaEmail, e.NguoiNhan, e.SoLanThu, e.LoiGanNhat);
            }
            await db.SaveChangesAsync(ct);
        }
        return lo.Count;
    }

    /// <summary>
    /// Ghép thông điệp của cả chuỗi lỗi bên trong: lỗi SSL/xác thực của MailKit thường chỉ có câu chung ở ngoài,
    /// nguyên nhân thật (sai mật khẩu ứng dụng, chứng chỉ) nằm ở InnerException.
    /// </summary>
    private static string MoTaLoi(Exception ex, int toiDa = 2000)
    {
        var ds = new List<string>();
        for (var e = ex; e is not null; e = e.InnerException)
            if (!string.IsNullOrWhiteSpace(e.Message)) ds.Add(e.Message.Trim());
        var s = ds.Count == 0 ? ex.GetType().Name : string.Join(" | ", ds);
        return s.Length <= toiDa ? s : s[..toiDa];
    }
}
