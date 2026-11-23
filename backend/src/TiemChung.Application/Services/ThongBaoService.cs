using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

/// <param name="email">Không bắt buộc: có thì các loại thông báo quan trọng được gửi thêm qua email (chạy nền).</param>
public class ThongBaoService(
    IAppDbContext db, ICurrentUser currentUser, IRealtimeNotifier realtime,
    IEmailSender? email = null, ILogger<ThongBaoService>? logger = null) : IThongBaoService
{
    public const string SuKienThongBaoMoi = "thongBaoMoi";

    /// <summary>Loại thông báo gửi thêm email (nhắc lịch, dặn dò sau tiêm, kết quả duyệt, mời tiêm TCMR).</summary>
    private static readonly string[] LoaiGuiEmail =
        [LoaiThongBao.NhacLichTiem, LoaiThongBao.DanDoSauTiem, LoaiThongBao.KetQuaDuyet, LoaiThongBao.MoiTiemTcmr];

    public async Task<string?> TaoAsync(TaoThongBaoRequest request, CancellationToken ct = default)
    {
        if (request.MaNguoiNhan is null) return null;
        var tb = ToEntity(request);
        db.ThongBao.Add(tb);
        await db.SaveChangesAsync(ct);
        await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        await GuiEmailAsync([tb], ct);
        return tb.MaThongBao;
    }

    public async Task<int> TaoNhieuAsync(IEnumerable<TaoThongBaoRequest> requests, CancellationToken ct = default)
    {
        var ds = requests.Where(r => r.MaNguoiNhan is not null).Select(ToEntity).ToList();
        db.ThongBao.AddRange(ds);
        await db.SaveChangesAsync(ct);
        foreach (var tb in ds) await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        await GuiEmailAsync(ds, ct);
        return ds.Count;
    }

    public async Task<int> GuiChoLeTanCoSoAsync(string maCoSo, string tieuDe, string noiDung, string loaiThongBao, string? maPhieu,
        CancellationToken ct = default)
    {
        var dsLeTan = await db.TaiKhoan
            .Where(t => t.MaCoSo == maCoSo && t.VaiTro.TenVaiTro == VaiTros.LeTanThuNgan && t.TrangThai == TrangThaiTaiKhoan.HoatDong)
            .Select(t => t.MaTaiKhoan).ToListAsync(ct);
        return dsLeTan.Count == 0 ? 0
            : await TaoNhieuAsync(dsLeTan.Select(ma => new TaoThongBaoRequest(ma, tieuDe, noiDung, loaiThongBao, maPhieu)), ct);
    }

    public Task<BasePaginationResponse<ThongBaoResponse>> LayCuaToiAsync(ThongBaoQuery query, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var q = db.ThongBao.Where(x => x.MaNguoiNhan == ma);
        if (query.ChiChuaDoc == true) q = q.Where(x => !x.DaDoc);
        return q.OrderByDescending(x => x.NgayTao)
            .Select(x => new ThongBaoResponse(x.MaThongBao, x.TieuDe, x.NoiDung, x.LoaiThongBao, x.DaDoc, x.NgayTao, x.MaPhieu, x.MaDot))
            .ToPageAsync(query, ct);
    }

    public Task<int> DemChuaDocAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        return db.ThongBao.CountAsync(x => x.MaNguoiNhan == ma && !x.DaDoc, ct);
    }

    public async Task DanhDauDaDocAsync(string maThongBao, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var tb = await db.ThongBao.FirstOrDefaultAsync(x => x.MaThongBao == maThongBao && x.MaNguoiNhan == ma, ct)
                 ?? throw new NotFoundException("Không tìm thấy thông báo.");
        tb.DaDoc = true;
        await db.SaveChangesAsync(ct);
    }

    public Task DanhDauTatCaDaDocAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        return db.ThongBao.Where(x => x.MaNguoiNhan == ma && !x.DaDoc)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.DaDoc, true), ct);
    }

    /// <summary>Gửi email chạy nền để request không phải chờ SMTP; lỗi gửi chỉ ghi log, không ảnh hưởng thông báo web.</summary>
    private async Task GuiEmailAsync(List<ThongBao> ds, CancellationToken ct)
    {
        var canGui = ds.Where(t => LoaiGuiEmail.Contains(t.LoaiThongBao)).ToList();
        if (email is null || canGui.Count == 0) return;

        var nguoiNhan = canGui.Select(t => t.MaNguoiNhan).Distinct().ToList();
        var dsEmail = await db.TaiKhoan.Where(t => nguoiNhan.Contains(t.MaTaiKhoan) && t.Email != null)
            .ToDictionaryAsync(t => t.MaTaiKhoan, t => t.Email!, ct);
        var thu = canGui.Where(t => dsEmail.ContainsKey(t.MaNguoiNhan))
            .Select(t => (Den: dsEmail[t.MaNguoiNhan], t.TieuDe, t.NoiDung)).ToList();

        _ = Task.Run(async () =>
        {
            foreach (var (den, tieuDe, noiDung) in thu)
            {
                try { await email.GuiAsync(den, tieuDe, noiDung); }
                catch (Exception ex) { logger?.LogWarning(ex, "Không gửi được email thông báo tới {Email}", den); }
            }
        }, CancellationToken.None);
    }

    private static ThongBao ToEntity(TaoThongBaoRequest r) => new()
    {
        MaNguoiNhan = r.MaNguoiNhan!, TieuDe = r.TieuDe, NoiDung = r.NoiDung, LoaiThongBao = r.LoaiThongBao,
        MaPhieu = r.MaPhieu, MaDot = r.MaDot, KenhGui = KenhGui.Web, DaDoc = false, NgayTao = DateTime.UtcNow,
    };

    private static ThongBaoResponse ToResponse(ThongBao x) =>
        new(x.MaThongBao, x.TieuDe, x.NoiDung, x.LoaiThongBao, x.DaDoc, x.NgayTao, x.MaPhieu, x.MaDot);
}
