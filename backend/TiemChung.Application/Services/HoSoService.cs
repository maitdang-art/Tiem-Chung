using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class HoSoService(IAppDbContext db, ICurrentUser currentUser, ILichTiemRuleEngine ruleEngine) : IHoSoService
{
    public async Task<List<HoSoResponse>> LayCuaToiAsync(CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var ds = await db.HoSoBenhNhan.Where(h => h.MaTaiKhoan == ma)
            .OrderBy(h => h.QuanHe != QuanHe.BanThan).ThenBy(h => h.NgaySinh)
            .ToListAsync(ct);
        return ds.Select(ToResponse).ToList();
    }

    public async Task<HoSoResponse> LayAsync(string maHoSo, CancellationToken ct = default) =>
        ToResponse(await TimCoQuyenAsync(maHoSo, ct));

    public async Task<string> TaoAsync(LuuHoSoRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        KiemTraNgaySinh(request.NgaySinh);
        if (request.QuanHe == QuanHe.BanThan &&
            await db.HoSoBenhNhan.AnyAsync(h => h.MaTaiKhoan == ma && h.QuanHe == QuanHe.BanThan, ct))
            throw new ConflictException("Tài khoản đã có hồ sơ của bản thân.");

        var hoSo = new HoSoBenhNhan { MaTaiKhoan = ma, NgayTao = DateTime.UtcNow };
        GanDuLieu(hoSo, request);
        db.HoSoBenhNhan.Add(hoSo);
        await db.SaveChangesAsync(ct);
        return hoSo.MaHoSo;
    }

    public async Task CapNhatAsync(string maHoSo, LuuHoSoRequest request, CancellationToken ct = default)
    {
        var hoSo = await TimCoQuyenAsync(maHoSo, ct);
        KiemTraNgaySinh(request.NgaySinh);
        GanDuLieu(hoSo, request);
        await db.SaveChangesAsync(ct);
    }

    public async Task XoaAsync(string maHoSo, CancellationToken ct = default)
    {
        var hoSo = await TimCoQuyenAsync(maHoSo, ct);
        if (await db.PhieuDangKy.AnyAsync(p => p.MaHoSo == maHoSo, ct) || await db.LichSuTiem.AnyAsync(l => l.MaHoSo == maHoSo, ct))
            throw new ConflictException("Hồ sơ đã có phiếu đăng ký hoặc lịch sử tiêm nên không thể xóa.");

        await db.DanhSachDangKy.Where(x => x.MaHoSo == maHoSo).ExecuteDeleteAsync(ct);
        db.HoSoBenhNhan.Remove(hoSo);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<MuiDaTiemResponse>> SoTiemAsync(string maHoSo, CancellationToken ct = default)
    {
        await KiemTraQuyenAsync(maHoSo, ct);
        return await db.LichSuTiem.Where(l => l.MaHoSo == maHoSo)
            .OrderByDescending(l => l.NgayTiem)
            .Select(l => new MuiDaTiemResponse(
                l.MaLichSu, l.MaVaccine, l.Vaccine.TenVaccine, l.MuiThu, l.NgayTiem,
                l.Lo != null ? l.Lo.SoLo : null, l.CoSo != null ? l.CoSo.TenCoSo : null,
                l.ViTriTiem, l.NgayHenMuiTiep, l.TrangThai))
            .ToListAsync(ct);
    }

    public async Task<List<MuiTiemDeXuatResponse>> LichDeXuatAsync(string maHoSo, CancellationToken ct = default)
    {
        await KiemTraQuyenAsync(maHoSo, ct);
        var tcmr = await ruleEngine.LichTcmrAsync(maHoSo, ct: ct);
        var dichVu = await ruleEngine.MuiTiepTheoDichVuAsync(maHoSo, ct: ct);
        return [.. tcmr, .. dichVu];
    }

    public async Task KiemTraQuyenAsync(string maHoSo, CancellationToken ct = default) => await TimCoQuyenAsync(maHoSo, ct);

    // ---------------- Hỗ trợ ----------------

    private async Task<HoSoBenhNhan> TimCoQuyenAsync(string maHoSo, CancellationToken ct)
    {
        var hoSo = await db.HoSoBenhNhan.FirstOrDefaultAsync(h => h.MaHoSo == maHoSo, ct);
        var laChuHoSo = hoSo?.MaTaiKhoan == currentUser.Id;
        // Người dân chỉ thấy hồ sơ của mình; trả 404 thay vì 403 để không lộ hồ sơ tồn tại
        if (hoSo is null || (!laChuHoSo && currentUser.VaiTro == VaiTros.NguoiDan))
            throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");
        return hoSo;
    }

    private static void KiemTraNgaySinh(DateOnly ngaySinh)
    {
        if (ngaySinh > GioVietNam.Today) throw new BadRequestException("Ngày sinh không được ở tương lai.");
        if (ngaySinh < GioVietNam.Today.AddYears(-120)) throw new BadRequestException("Ngày sinh không hợp lệ.");
    }

    private static void GanDuLieu(HoSoBenhNhan h, LuuHoSoRequest r)
    {
        h.HoTen = r.HoTen.Trim();
        h.NgaySinh = r.NgaySinh;
        h.GioiTinh = r.GioiTinh;
        h.QuanHe = r.QuanHe;
        h.Cccd = string.IsNullOrWhiteSpace(r.Cccd) ? null : r.Cccd.Trim();
        h.DiaChi = r.DiaChi?.Trim();
        h.TienSuBenh = r.TienSuBenh?.Trim();
        h.DiUng = r.DiUng?.Trim();
    }

    private static HoSoResponse ToResponse(HoSoBenhNhan h) => new(
        h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, GioVietNam.Today), h.GioiTinh, h.QuanHe,
        h.Cccd, h.DiaChi, h.TienSuBenh, h.DiUng, h.NgayTao);
}
