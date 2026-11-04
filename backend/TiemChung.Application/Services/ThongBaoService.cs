using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class ThongBaoService(IAppDbContext db, ICurrentUser currentUser, IRealtimeNotifier realtime) : IThongBaoService
{
    public const string SuKienThongBaoMoi = "thongBaoMoi";

    public async Task<Guid> TaoAsync(TaoThongBaoRequest request, CancellationToken ct = default)
    {
        var tb = ToEntity(request);
        db.ThongBao.Add(tb);
        await db.SaveChangesAsync(ct);
        await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        return tb.MaThongBao;
    }

    public async Task<int> TaoNhieuAsync(IEnumerable<TaoThongBaoRequest> requests, CancellationToken ct = default)
    {
        var ds = requests.Select(ToEntity).ToList();
        db.ThongBao.AddRange(ds);
        await db.SaveChangesAsync(ct);
        foreach (var tb in ds) await realtime.GuiChoTaiKhoanAsync(tb.MaNguoiNhan, SuKienThongBaoMoi, ToResponse(tb));
        return ds.Count;
    }

    public async Task<int> GuiChoLeTanCoSoAsync(Guid maCoSo, string tieuDe, string noiDung, string loaiThongBao, Guid? maPhieu,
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

    public async Task DanhDauDaDocAsync(Guid maThongBao, CancellationToken ct = default)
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

    private static ThongBao ToEntity(TaoThongBaoRequest r) => new()
    {
        MaNguoiNhan = r.MaNguoiNhan, TieuDe = r.TieuDe, NoiDung = r.NoiDung, LoaiThongBao = r.LoaiThongBao,
        MaPhieu = r.MaPhieu, MaDot = r.MaDot, KenhGui = KenhGui.Web, DaDoc = false, NgayTao = DateTime.UtcNow,
    };

    private static ThongBaoResponse ToResponse(ThongBao x) =>
        new(x.MaThongBao, x.TieuDe, x.NoiDung, x.LoaiThongBao, x.DaDoc, x.NgayTao, x.MaPhieu, x.MaDot);
}
