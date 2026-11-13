using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.DatLich.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class VaccineQuanTamService(IAppDbContext db, ICurrentUser currentUser) : IVaccineQuanTamService
{
    public Task<List<VaccineQuanTamResponse>> LayCuaToiAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        return db.VaccineQuanTam.Where(x => x.MaTaiKhoan == ma)
            .OrderByDescending(x => x.NgayThem)
            .Select(x => new VaccineQuanTamResponse(
                x.MaVaccine, x.Vaccine.TenVaccine, x.Vaccine.HinhAnh, x.Vaccine.Gia, x.Vaccine.ChuongTrinh.LoaiChuongTrinh, x.NgayThem))
            .ToListAsync(ct);
    }

    public async Task<bool> DoiTrangThaiAsync(string maVaccine, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var daCo = await db.VaccineQuanTam.FirstOrDefaultAsync(x => x.MaTaiKhoan == ma && x.MaVaccine == maVaccine, ct);
        if (daCo is not null)
        {
            db.VaccineQuanTam.Remove(daCo);
            await db.SaveChangesAsync(ct);
            return false;
        }

        if (!await db.Vaccine.AnyAsync(v => v.MaVaccine == maVaccine, ct)) throw new NotFoundException("Không tìm thấy vaccine.");
        db.VaccineQuanTam.Add(new VaccineQuanTam { MaTaiKhoan = ma, MaVaccine = maVaccine, NgayThem = DateTime.UtcNow });
        await db.SaveChangesAsync(ct);
        return true;
    }
}
