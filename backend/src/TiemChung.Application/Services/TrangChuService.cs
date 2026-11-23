using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.TrangChu;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class TrangChuService(IAppDbContext db) : ITrangChuService
{
    public async Task<TrangChuResponse> LayTongQuanAsync(CancellationToken ct = default)
    {
        var dsCoSo = await db.CoSoYTe.AsNoTracking().Where(c => c.TrangThai)
            .OrderBy(c => c.MaCoSo)
            .Select(c => new CoSoCongKhaiResponse(c.MaCoSo, c.TenCoSo, c.DiaChi, c.MaPhuongXa, c.PhuongXa.TenPhuongXa, c.SoDienThoai, c.GioLamViec,
                c.MaCoSo.StartsWith("TYT-")))
            .ToListAsync(ct);

        return new TrangChuResponse(
            dsCoSo.Count,
            await db.Vaccine.CountAsync(v => v.TrangThai, ct),
            await db.NhomBenh.CountAsync(ct),
            await db.LichSuTiem.CountAsync(ct),
            await db.TaiKhoan.CountAsync(t => t.VaiTro.TenVaiTro == VaiTros.NguoiDan, ct),
            dsCoSo);
    }
}
