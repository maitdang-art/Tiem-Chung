using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.DanhMuc.Requests;
using TiemChung.Application.Dtos.DanhMuc.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class CoSoService(IAppDbContext db) : ICoSoService
{
    public Task<List<CoSoResponse>> LayDangHoatDongAsync(CancellationToken ct = default) =>
        LayAsync(db.CoSoYTe.Where(c => c.TrangThai), ct);

    public Task<List<CoSoResponse>> LayTatCaAsync(CancellationToken ct = default) => LayAsync(db.CoSoYTe, ct);

    public async Task<string> TaoAsync(LuuCoSoRequest request, CancellationToken ct = default)
    {
        var coSo = new CoSoYTe { TrangThai = true };
        await GanDuLieuAsync(coSo, request, ct);
        db.CoSoYTe.Add(coSo);
        await db.SaveChangesAsync(ct);
        return coSo.MaCoSo;
    }

    public async Task CapNhatAsync(string maCoSo, LuuCoSoRequest request, CancellationToken ct = default)
    {
        await GanDuLieuAsync(await TimAsync(maCoSo, ct), request, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DoiTrangThaiAsync(string maCoSo, bool trangThai, CancellationToken ct = default)
    {
        var coSo = await TimAsync(maCoSo, ct);
        coSo.TrangThai = trangThai;
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maCoSo, CancellationToken ct = default)
    {
        var coSo = await TimAsync(maCoSo, ct);
        var dangDung = await db.TaiKhoan.AnyAsync(x => x.MaCoSo == maCoSo, ct)
                       || await db.KhungGio.AnyAsync(x => x.MaCoSo == maCoSo, ct)
                       || await db.LoVaccine.AnyAsync(x => x.MaCoSo == maCoSo, ct)
                       || await db.PhieuDangKy.AnyAsync(x => x.MaCoSo == maCoSo, ct)
                       || await db.DotTiemChung.AnyAsync(x => x.MaCoSo == maCoSo, ct)
                       || await db.LichSuTiem.AnyAsync(x => x.MaCoSo == maCoSo, ct);
        if (dangDung)
            throw new ConflictException("Cơ sở đã có nhân viên, khung giờ, kho hoặc phiếu đăng ký nên không thể xóa. Hãy ngừng hoạt động cơ sở.");
        db.CoSoYTe.Remove(coSo);
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private static Task<List<CoSoResponse>> LayAsync(IQueryable<CoSoYTe> q, CancellationToken ct) =>
        q.OrderBy(c => c.TenCoSo)
            .Select(c => new CoSoResponse(c.MaCoSo, c.TenCoSo, c.DiaChi, c.MaPhuongXa, c.PhuongXa.TenPhuongXa, c.SoDienThoai, c.GioLamViec, c.TrangThai))
            .ToListAsync(ct);

    private async Task<CoSoYTe> TimAsync(string maCoSo, CancellationToken ct) =>
        await db.CoSoYTe.FirstOrDefaultAsync(c => c.MaCoSo == maCoSo, ct)
        ?? throw new NotFoundException("Không tìm thấy cơ sở y tế.");

    private async Task GanDuLieuAsync(CoSoYTe coSo, LuuCoSoRequest r, CancellationToken ct)
    {
        var ten = r.TenCoSo.Trim();
        if (await db.CoSoYTe.AnyAsync(c => c.MaCoSo != coSo.MaCoSo && c.TenCoSo.ToLower() == ten.ToLower(), ct))
            throw new ConflictException("Đã có cơ sở y tế cùng tên.");
        coSo.TenCoSo = ten;
        coSo.DiaChi = r.DiaChi.Trim();
        if (!await db.PhuongXa.AnyAsync(p => p.MaPhuongXa == r.MaPhuongXa, ct))
            throw BadRequestException.Truong("maPhuongXa", "Phường/xã không hợp lệ.");
        coSo.MaPhuongXa = r.MaPhuongXa;
        coSo.SoDienThoai = string.IsNullOrWhiteSpace(r.SoDienThoai) ? null : r.SoDienThoai.Trim();
        coSo.GioLamViec = string.IsNullOrWhiteSpace(r.GioLamViec) ? null : r.GioLamViec.Trim();
    }
}
