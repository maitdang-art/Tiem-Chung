using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Services.Interfaces;

namespace TiemChung.Application.Services;

public class TraCuuHoSoService(IAppDbContext db) : ITraCuuHoSoService
{
    public async Task<BasePaginationResponse<HoSoTraCuuResponse>> TimKiemAsync(BaseQuery query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query.Filter))
            return BasePaginationResponse<HoSoTraCuuResponse>.Create([], 0, query.CurrentPage, query.PerPage);

        var k = query.Filter.Trim().ToLower();
        return await db.HoSoBenhNhan
            .Where(h => h.HoTen.ToLower().Contains(k) || h.TaiKhoan.SoDienThoai.Contains(k)
                        || (h.Cccd != null && h.Cccd.Contains(k)) || (h.TaiKhoan.Cccd != null && h.TaiKhoan.Cccd.Contains(k)))
            .OrderBy(h => h.HoTen).ThenBy(h => h.NgaySinh)
            .Select(h => new HoSoTraCuuResponse(
                h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, GioVietNam.Today), h.GioiTinh, h.QuanHe, h.Cccd,
                h.TaiKhoan.HoTen, h.TaiKhoan.SoDienThoai))
            .ToPageAsync(query, ct);
    }
}
