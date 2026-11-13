using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.KhoVaccine.Requests;
using TiemChung.Application.Dtos.KhoVaccine.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class QuanLyKhoService(IAppDbContext db) : IQuanLyKhoService
{
    public Task<BasePaginationResponse<LoVaccineResponse>> LayDanhSachAsync(KhoVaccineQuery query, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var q = TheoCoSo(query.MaCoSo);
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(l => l.SoLo.ToLower().Contains(tuKhoa) || l.Vaccine.TenVaccine.ToLower().Contains(tuKhoa));
        }
        if (query.MaVaccine is { } maVaccine) q = q.Where(l => l.MaVaccine == maVaccine);
        if (query.SapHetHan == true) q = q.Where(SapHetHan(homNay));
        if (query.HetHang == true) q = q.Where(l => l.SoLuongTon == 0);

        return q.OrderBy(l => l.HanSuDung).ThenBy(l => l.Vaccine.TenVaccine)
            .Select(ToResponse(homNay))
            .ToPageAsync(query, ct);
    }

    public async Task<string> NhapLoAsync(NhapLoRequest request, CancellationToken ct = default)
    {
        if (!await db.Vaccine.AnyAsync(v => v.MaVaccine == request.MaVaccine, ct))
            throw new BadRequestException("Vaccine không tồn tại.");
        if (!await db.CoSoYTe.AnyAsync(c => c.MaCoSo == request.MaCoSo, ct))
            throw new BadRequestException("Cơ sở y tế không tồn tại.");
        if (request.HanSuDung <= GioVietNam.Today) throw new BadRequestException("Lô vaccine đã hết hạn sử dụng.");
        var ngayNhap = request.NgayNhap ?? GioVietNam.Today;
        if (ngayNhap > GioVietNam.Today) throw new BadRequestException("Ngày nhập không được ở tương lai.");
        KiemTraNgaySanXuat(request.NgaySanXuat, request.HanSuDung);
        var soLo = request.SoLo.Trim();
        await KiemTraTrungSoLoAsync(null, request.MaVaccine, request.MaCoSo, soLo, ct);

        var lo = new LoVaccine
        {
            MaVaccine = request.MaVaccine, MaCoSo = request.MaCoSo, SoLo = soLo, NgaySanXuat = request.NgaySanXuat,
            HanSuDung = request.HanSuDung, NgayNhap = ngayNhap, NguonCap = request.NguonCap, SoLuongNhap = request.SoLuongNhap,
            SoLuongTon = request.SoLuongNhap, QuyCachDongGoi = request.QuyCachDongGoi?.Trim(), SoLieuMoiLo = request.SoLieuMoiLo,
        };
        db.LoVaccine.Add(lo);
        await db.SaveChangesAsync(ct);
        return lo.MaLo;
    }

    public async Task CapNhatAsync(string maLo, CapNhatLoRequest request, CancellationToken ct = default)
    {
        var lo = await TimAsync(maLo, ct);
        if (request.SoLuongTon > request.SoLuongNhap)
            throw new BadRequestException("Số lượng tồn không được lớn hơn số lượng nhập.");
        KiemTraNgaySanXuat(request.NgaySanXuat, request.HanSuDung);
        var soLo = request.SoLo.Trim();
        await KiemTraTrungSoLoAsync(maLo, lo.MaVaccine, lo.MaCoSo, soLo, ct);

        lo.SoLo = soLo;
        lo.NgaySanXuat = request.NgaySanXuat;
        lo.HanSuDung = request.HanSuDung;
        lo.NguonCap = request.NguonCap;
        lo.SoLuongNhap = request.SoLuongNhap;
        lo.SoLuongTon = request.SoLuongTon;
        lo.QuyCachDongGoi = request.QuyCachDongGoi?.Trim();
        lo.SoLieuMoiLo = request.SoLieuMoiLo;
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maLo, CancellationToken ct = default)
    {
        var lo = await TimAsync(maLo, ct);
        if (lo.SoLuongTon != lo.SoLuongNhap || await db.LichSuTiem.AnyAsync(l => l.MaLo == maLo, ct))
            throw new ConflictException("Lô đã xuất dùng nên không thể xóa. Hãy điều chỉnh số lượng tồn.");
        db.LoVaccine.Remove(lo);
        await db.SaveChangesAsync(ct);
    }

    public async Task<CanhBaoKhoResponse> LayCanhBaoAsync(string? maCoSo, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var lo = TheoCoSo(maCoSo);
        var soLoSapHetHan = await lo.CountAsync(SapHetHan(homNay), ct);
        var soLoDaHetHan = await lo.CountAsync(l => l.SoLuongTon > 0 && l.HanSuDung < homNay, ct);
        var soLoHetHang = await lo.CountAsync(l => l.SoLuongTon == 0, ct);

        // Tồn thấp: cộng tồn các lô còn hạn của từng vaccine (đang cung cấp) tại từng cơ sở
        var dsTonThap = await lo.Where(l => l.Vaccine.TrangThai)
            .GroupBy(l => new { l.MaVaccine, l.Vaccine.TenVaccine, l.MaCoSo, l.CoSo.TenCoSo })
            .Select(g => new { g.Key, SoLuongTon = g.Sum(l => l.HanSuDung >= homNay ? l.SoLuongTon : 0) })
            .Where(x => x.SoLuongTon <= CanhBaoKho.TonThap)
            .OrderBy(x => x.SoLuongTon).ThenBy(x => x.Key.TenVaccine)
            .Select(x => new TonKhoThapResponse(x.Key.MaVaccine, x.Key.TenVaccine, x.Key.MaCoSo, x.Key.TenCoSo, x.SoLuongTon))
            .ToListAsync(ct);

        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        var dsLoCanXuLy = await lo.Where(l => l.SoLuongTon > 0 && l.HanSuDung <= nguong)
            .OrderBy(l => l.HanSuDung)
            .Select(ToResponse(homNay))
            .ToListAsync(ct);

        return new CanhBaoKhoResponse(soLoSapHetHan, soLoDaHetHan, soLoHetHang, dsTonThap, dsLoCanXuLy);
    }

    // ---------------- Hỗ trợ ----------------

    private IQueryable<LoVaccine> TheoCoSo(string? maCoSo) =>
        maCoSo is { } ma ? db.LoVaccine.Where(l => l.MaCoSo == ma) : db.LoVaccine;

    private async Task<LoVaccine> TimAsync(string maLo, CancellationToken ct) =>
        await db.LoVaccine.FirstOrDefaultAsync(l => l.MaLo == maLo, ct)
        ?? throw new NotFoundException("Không tìm thấy lô vaccine.");

    private async Task KiemTraTrungSoLoAsync(string? maLo, string maVaccine, string maCoSo, string soLo, CancellationToken ct)
    {
        if (await db.LoVaccine.AnyAsync(l => l.MaLo != maLo && l.MaVaccine == maVaccine && l.MaCoSo == maCoSo && l.SoLo == soLo, ct))
            throw new ConflictException("Số lô này đã được nhập cho vaccine tại cơ sở.");
    }

    private static void KiemTraNgaySanXuat(DateOnly? ngaySanXuat, DateOnly hanSuDung)
    {
        if (ngaySanXuat > GioVietNam.Today) throw new BadRequestException("Ngày sản xuất không được ở tương lai.");
        if (ngaySanXuat >= hanSuDung) throw new BadRequestException("Hạn sử dụng phải sau ngày sản xuất.");
    }

    /// <summary>Lô còn hàng, chưa hết hạn nhưng sẽ hết hạn trong số ngày cảnh báo.</summary>
    private static Expression<Func<LoVaccine, bool>> SapHetHan(DateOnly homNay)
    {
        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        return l => l.SoLuongTon > 0 && l.HanSuDung >= homNay && l.HanSuDung <= nguong;
    }

    private static Expression<Func<LoVaccine, LoVaccineResponse>> ToResponse(DateOnly homNay)
    {
        var nguong = homNay.AddDays(CanhBaoKho.SoNgaySapHetHan);
        return l => new LoVaccineResponse(
            l.MaLo, l.MaVaccine, l.Vaccine.TenVaccine, l.MaCoSo, l.CoSo.TenCoSo, l.SoLo, l.NgaySanXuat, l.HanSuDung, l.NgayNhap,
            l.NguonCap, l.SoLuongNhap, l.SoLuongTon, l.QuyCachDongGoi, l.SoLieuMoiLo,
            l.HanSuDung < homNay, l.HanSuDung >= homNay && l.HanSuDung <= nguong, l.DsLichSuTiem.Any());
    }
}
