using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.ThongBaoNhacLich;

/// <param name="hangDoiEmail">Không bắt buộc: có thì các loại thông báo quan trọng được xếp email gửi kèm (lưu cùng thông báo).</param>
public class ThongBaoService(
    IAppDbContext db, ICurrentUser currentUser, IRealtimeNotifier realtime, IHangDoiEmailService? hangDoiEmail = null)
    : IThongBaoService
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
        var coEmail = await XepHangEmailAsync([tb], ct);
        await db.SaveChangesAsync(ct);
        await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        if (coEmail) hangDoiEmail?.DanhThuc();
        return tb.MaThongBao;
    }

    public async Task<int> TaoNhieuAsync(IEnumerable<TaoThongBaoRequest> requests, CancellationToken ct = default)
    {
        var ds = requests.Where(r => r.MaNguoiNhan is not null).Select(ToEntity).ToList();
        db.ThongBao.AddRange(ds);
        var coEmail = await XepHangEmailAsync(ds, ct);
        await db.SaveChangesAsync(ct);
        foreach (var tb in ds) await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        if (coEmail) hangDoiEmail?.DanhThuc();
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

    /// <summary>
    /// Xếp email gửi kèm các thông báo quan trọng vào hàng đợi; lưu cùng thông báo nên thông báo đã lưu thì chắc chắn
    /// có email chờ gửi. Trả true nếu có email được xếp.
    /// </summary>
    private async Task<bool> XepHangEmailAsync(List<ThongBao> ds, CancellationToken ct)
    {
        var canGui = ds.Where(t => LoaiGuiEmail.Contains(t.LoaiThongBao)).ToList();
        if (hangDoiEmail is null || canGui.Count == 0) return false;

        var nguoiNhan = canGui.Select(t => t.MaNguoiNhan).Distinct().ToList();
        var dsEmail = await db.TaiKhoan.Where(t => nguoiNhan.Contains(t.MaTaiKhoan) && t.Email != null)
            .ToDictionaryAsync(t => t.MaTaiKhoan, t => t.Email!, ct);
        var coEmail = false;
        foreach (var tb in canGui.Where(t => dsEmail.ContainsKey(t.MaNguoiNhan)))
        {
            hangDoiEmail.Them(dsEmail[tb.MaNguoiNhan], tb.TieuDe, tb.NoiDung, tb.LoaiThongBao, tb);
            coEmail = true;
        }
        return coEmail;
    }

    private static ThongBao ToEntity(TaoThongBaoRequest r) => new()
    {
        MaNguoiNhan = r.MaNguoiNhan!, TieuDe = r.TieuDe, NoiDung = r.NoiDung, LoaiThongBao = r.LoaiThongBao,
        MaPhieu = r.MaPhieu, MaDot = r.MaDot, KenhGui = KenhGui.Web, DaDoc = false, NgayTao = DateTime.UtcNow,
    };

    private static ThongBaoResponse ToResponse(ThongBao x) =>
        new(x.MaThongBao, x.TieuDe, x.NoiDung, x.LoaiThongBao, x.DaDoc, x.NgayTao, x.MaPhieu, x.MaDot);
}
