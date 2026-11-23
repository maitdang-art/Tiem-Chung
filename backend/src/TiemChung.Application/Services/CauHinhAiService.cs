using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.QuanTriAi.Requests;
using TiemChung.Application.Dtos.QuanTriAi.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class CauHinhAiService(IAppDbContext db, ICurrentUser currentUser) : ICauHinhAiService
{
    public Task<List<CauHinhAiResponse>> LayDanhSachAsync(CancellationToken ct = default) =>
        db.CauHinhAi.OrderByDescending(c => c.DangSuDung).ThenByDescending(c => c.NgayCapNhat)
            .Select(c => new CauHinhAiResponse(
                c.MaCauHinh, c.TenCauHinh, c.MoHinhAi, c.PromptHeThong, c.NhietDo, c.DangSuDung, c.NgayCapNhat, c.NguoiCapNhat.HoTen))
            .ToListAsync(ct);

    public async Task<string> TaoAsync(LuuCauHinhAiRequest request, CancellationToken ct = default)
    {
        var cauHinh = new CauHinhAi { DangSuDung = !await db.CauHinhAi.AnyAsync(c => c.DangSuDung, ct) };
        GanDuLieu(cauHinh, request);
        db.CauHinhAi.Add(cauHinh);
        await db.SaveChangesAsync(ct);
        return cauHinh.MaCauHinh;
    }

    public async Task CapNhatAsync(string maCauHinh, LuuCauHinhAiRequest request, CancellationToken ct = default)
    {
        var cauHinh = await TimAsync(maCauHinh, ct);
        GanDuLieu(cauHinh, request);
        await db.SaveChangesAsync(ct);
    }

    public async Task KichHoatAsync(string maCauHinh, CancellationToken ct = default)
    {
        var cauHinh = await TimAsync(maCauHinh, ct);
        // Một lần SaveChanges = một giao dịch: tắt cấu hình cũ và bật cấu hình mới cùng lúc
        foreach (var c in await db.CauHinhAi.Where(c => c.DangSuDung && c.MaCauHinh != maCauHinh).ToListAsync(ct))
            c.DangSuDung = false;
        cauHinh.DangSuDung = true;
        cauHinh.MaNguoiCapNhat = currentUser.Id;
        cauHinh.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maCauHinh, CancellationToken ct = default)
    {
        var cauHinh = await TimAsync(maCauHinh, ct);
        if (cauHinh.DangSuDung) throw new ConflictException("Không thể xóa cấu hình đang sử dụng. Hãy bật cấu hình khác trước.");
        db.CauHinhAi.Remove(cauHinh);
        await db.SaveChangesAsync(ct);
    }

    private void GanDuLieu(CauHinhAi c, LuuCauHinhAiRequest r)
    {
        c.TenCauHinh = r.TenCauHinh.Trim();
        c.MoHinhAi = r.MoHinhAi.Trim();
        c.PromptHeThong = r.PromptHeThong.Trim();
        c.NhietDo = r.NhietDo;
        c.MaNguoiCapNhat = currentUser.Id;
        c.NgayCapNhat = DateTime.UtcNow;
    }

    private async Task<CauHinhAi> TimAsync(string maCauHinh, CancellationToken ct) =>
        await db.CauHinhAi.FirstOrDefaultAsync(c => c.MaCauHinh == maCauHinh, ct)
        ?? throw new NotFoundException("Không tìm thấy cấu hình AI.");
}
