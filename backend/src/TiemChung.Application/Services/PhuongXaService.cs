using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.PhuongXa;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class PhuongXaService(IAppDbContext db) : IPhuongXaService
{
    /// <summary>Phường trước, rồi xã, đặc khu; trong mỗi loại xếp theo tên.</summary>
    public Task<List<PhuongXaResponse>> LayDanhSachAsync(CancellationToken ct = default) =>
        db.PhuongXa.AsNoTracking()
            .OrderBy(p => p.Loai == LoaiPhuongXa.Phuong ? 0 : p.Loai == LoaiPhuongXa.Xa ? 1 : 2).ThenBy(p => p.TenPhuongXa)
            .Select(p => new PhuongXaResponse(p.MaPhuongXa, p.TenPhuongXa, p.Loai))
            .ToListAsync(ct);
}
