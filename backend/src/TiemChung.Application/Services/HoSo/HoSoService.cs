using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.HoSo.Requests;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.HoSo;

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
        await KiemTraSoDinhDanhAsync(db, request.SoDinhDanh, null, ct);
        await KiemTraPhuongXaAsync(db, request.MaPhuongXa, ct);
        GanDuLieu(hoSo, request);
        db.HoSoBenhNhan.Add(hoSo);
        await db.SaveChangesAsync(ct);
        return hoSo.MaHoSo;
    }

    public async Task CapNhatAsync(string maHoSo, LuuHoSoRequest request, CancellationToken ct = default)
    {
        var hoSo = await TimCoQuyenAsync(maHoSo, ct);
        KiemTraNgaySinh(request.NgaySinh);
        if (request.NgaySinh != hoSo.NgaySinh && await db.LichSuTiem.AnyAsync(l => l.MaHoSo == maHoSo, ct))
            throw new ConflictException("Hồ sơ đã có lịch sử tiêm nên không thể đổi ngày sinh. Vui lòng liên hệ cơ sở y tế.");
        await KiemTraSoDinhDanhAsync(db, request.SoDinhDanh, maHoSo, ct);
        await KiemTraPhuongXaAsync(db, request.MaPhuongXa, ct);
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

    public async Task<string> LienKetAsync(LienKetHoSoRequest request, CancellationToken ct = default)
    {
        var soDinhDanh = string.IsNullOrWhiteSpace(request.SoDinhDanh) ? null : request.SoDinhDanh.Trim();
        var maLienKet = string.IsNullOrWhiteSpace(request.MaLienKet) ? null : request.MaLienKet.Trim().ToUpperInvariant();
        if (soDinhDanh is null && maLienKet is null)
            throw new BadRequestException("Nhập số định danh hoặc mã liên kết in trên phiếu đăng ký tại quầy.");

        var khongKhop = new NotFoundException("Không tìm thấy hồ sơ phù hợp. Vui lòng kiểm tra lại thông tin hoặc liên hệ cơ sở y tế.");
        var hoSo = await db.HoSoBenhNhan.FirstOrDefaultAsync(h => h.MaTaiKhoan == null
                       && (soDinhDanh != null ? h.SoDinhDanh == soDinhDanh : h.MaLienKet == maLienKet), ct)
                   ?? throw khongKhop;
        // Dữ liệu sức khỏe: phải khớp ngày sinh và (mã liên kết hoặc SĐT người liên hệ) mới được nhận hồ sơ
        if (hoSo.NgaySinh != request.NgaySinh) throw khongKhop;
        var ma = currentUser.Id;
        var sdtTaiKhoan = await db.TaiKhoan.Where(t => t.MaTaiKhoan == ma).Select(t => t.SoDienThoai).FirstAsync(ct);
        var dungMaLienKet = maLienKet is not null && hoSo.MaLienKet == maLienKet;
        if (!dungMaLienKet && hoSo.SdtNguoiLienHe != sdtTaiKhoan)
            throw new ForbiddenException(
                "Số điện thoại tài khoản khác số điện thoại liên hệ đã đăng ký tại cơ sở. Vui lòng nhập mã liên kết in trên phiếu.");
        if (request.QuanHe == QuanHe.BanThan &&
            await db.HoSoBenhNhan.AnyAsync(h => h.MaTaiKhoan == ma && h.QuanHe == QuanHe.BanThan, ct))
            throw new ConflictException("Tài khoản đã có hồ sơ của bản thân.");

        hoSo.MaTaiKhoan = ma;
        hoSo.QuanHe = request.QuanHe;
        hoSo.MaLienKet = null;
        // Phiếu đăng ký tại quầy của hồ sơ này chuyển về tài khoản để người dân xem lại
        await db.PhieuDangKy.Where(p => p.MaHoSo == hoSo.MaHoSo && p.MaTaiKhoan == null)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.MaTaiKhoan, ma), ct);
        await db.SaveChangesAsync(ct);
        return hoSo.MaHoSo;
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

    /// <summary>Số định danh không trùng giữa các hồ sơ; trùng hồ sơ tạo tại quầy thì hướng dẫn liên kết.</summary>
    internal static async Task KiemTraSoDinhDanhAsync(IAppDbContext db, string? soDinhDanh, string? boQuaMaHoSo, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(soDinhDanh)) return;
        var trung = await db.HoSoBenhNhan.Where(h => h.SoDinhDanh == soDinhDanh.Trim() && h.MaHoSo != boQuaMaHoSo)
            .Select(h => new { h.MaTaiKhoan }).FirstOrDefaultAsync(ct);
        if (trung is null) return;
        throw new ConflictException(trung.MaTaiKhoan is null
            ? "Đã có hồ sơ tiêm chủng với số định danh này (đăng ký tại cơ sở y tế). Hãy dùng chức năng \"Liên kết hồ sơ\" để nhận sổ tiêm."
            : "Số định danh này đã được dùng cho một hồ sơ khác.");
    }

    internal static async Task KiemTraPhuongXaAsync(IAppDbContext db, string? maPhuongXa, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(maPhuongXa) && !await db.PhuongXa.AnyAsync(p => p.MaPhuongXa == maPhuongXa, ct))
            throw BadRequestException.Truong("maPhuongXa", "Phường/xã không hợp lệ.");
    }

    internal static void KiemTraNgaySinh(DateOnly ngaySinh)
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
        h.SoDinhDanh = string.IsNullOrWhiteSpace(r.SoDinhDanh) ? null : r.SoDinhDanh.Trim();
        h.MaPhuongXa = string.IsNullOrWhiteSpace(r.MaPhuongXa) ? null : r.MaPhuongXa;
        h.DiaChi = r.DiaChi?.Trim();
        h.TienSuBenh = r.TienSuBenh?.Trim();
        h.DiUng = r.DiUng?.Trim();
    }

    internal static HoSoResponse ToResponse(HoSoBenhNhan h) => new(
        h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, GioVietNam.Today), h.GioiTinh, h.QuanHe,
        h.SoDinhDanh, h.DiaChi, h.TienSuBenh, h.DiUng, h.NgayTao, h.HoTenNguoiLienHe, h.SdtNguoiLienHe, h.MaPhuongXa);
}
