using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class ChuongTrinhService(IAppDbContext db) : IChuongTrinhService
{
    public Task<List<ChuongTrinhResponse>> LayDanhSachAsync(CancellationToken ct = default) =>
        db.ChuongTrinhTiemChung
            .OrderBy(c => c.LoaiChuongTrinh != LoaiChuongTrinh.Tcmr).ThenBy(c => c.TenChuongTrinh)
            .Select(c => new ChuongTrinhResponse(
                c.MaChuongTrinh, c.TenChuongTrinh, c.LoaiChuongTrinh, c.MienPhi, c.DoTuoiTuThang, c.DoTuoiDenThang,
                c.CoQuanBanHanh, c.MoTa, c.TrangThai, c.DsVaccine.Count, c.DsLichTiemChuongTrinh.Count))
            .ToListAsync(ct);

    public async Task CapNhatAsync(string maChuongTrinh, CapNhatChuongTrinhRequest request, CancellationToken ct = default)
    {
        var chuongTrinh = await db.ChuongTrinhTiemChung.FirstOrDefaultAsync(c => c.MaChuongTrinh == maChuongTrinh, ct)
                          ?? throw new NotFoundException("Không tìm thấy chương trình tiêm chủng.");
        if (request.DoTuoiTuThang > request.DoTuoiDenThang)
            throw new BadRequestException("Độ tuổi bắt đầu không được lớn hơn độ tuổi kết thúc.");

        chuongTrinh.TenChuongTrinh = request.TenChuongTrinh.Trim();
        chuongTrinh.MienPhi = request.MienPhi;
        chuongTrinh.DoTuoiTuThang = request.DoTuoiTuThang;
        chuongTrinh.DoTuoiDenThang = request.DoTuoiDenThang;
        chuongTrinh.CoQuanBanHanh = request.CoQuanBanHanh?.Trim();
        chuongTrinh.MoTa = request.MoTa?.Trim();
        chuongTrinh.TrangThai = request.TrangThai;
        await db.SaveChangesAsync(ct);
    }

    public Task<List<VaccineTcmrResponse>> LayVaccineTcmrAsync(CancellationToken ct = default) =>
        db.Vaccine.Where(v => v.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr)
            .OrderBy(v => v.DoTuoiTu).ThenBy(v => v.TenVaccine)
            .Select(v => new VaccineTcmrResponse(v.MaVaccine, v.TenVaccine, v.DoTuoiTu, v.DoTuoiDen, v.SoMui, v.TrangThai))
            .ToListAsync(ct);
}
