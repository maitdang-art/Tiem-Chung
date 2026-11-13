using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TaiKhoan.Requests;
using TiemChung.Application.Dtos.TaiKhoan.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class QuanLyTaiKhoanService(IAppDbContext db, ICurrentUser currentUser, IPasswordHasher hasher) : IQuanLyTaiKhoanService
{
    private static readonly string[] VaiTroCanCoSo = [VaiTros.LeTanThuNgan, VaiTros.BacSi, VaiTros.DieuDuong];

    public Task<BasePaginationResponse<TaiKhoanResponse>> LayDanhSachAsync(TaiKhoanQuery query, CancellationToken ct = default)
    {
        var q = db.TaiKhoan.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(x => x.HoTen.ToLower().Contains(tuKhoa) || x.SoDienThoai.Contains(tuKhoa)
                             || (x.Email != null && x.Email.Contains(tuKhoa)) || (x.Cccd != null && x.Cccd.Contains(tuKhoa)));
        }
        if (!string.IsNullOrEmpty(query.VaiTro)) q = q.Where(x => x.VaiTro.TenVaiTro == query.VaiTro);
        if (!string.IsNullOrEmpty(query.TrangThai)) q = q.Where(x => x.TrangThai == query.TrangThai);
        if (query.MaCoSo is { } maCoSo) q = q.Where(x => x.MaCoSo == maCoSo);
        return q.OrderByDescending(x => x.NgayTao).Select(ToResponse).ToPageAsync(query, ct);
    }

    public async Task<TaiKhoanResponse> LayAsync(string maTaiKhoan, CancellationToken ct = default) =>
        await db.TaiKhoan.Where(x => x.MaTaiKhoan == maTaiKhoan).Select(ToResponse).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Không tìm thấy tài khoản.");

    public async Task<string> TaoAsync(TaoTaiKhoanRequest request, CancellationToken ct = default)
    {
        var vaiTro = await TimVaiTroAsync(request.VaiTro, ct);
        var maCoSo = await KiemTraCoSoAsync(request.VaiTro, request.MaCoSo, null, ct);
        var tk = new TaiKhoan
        {
            MaVaiTro = vaiTro.MaVaiTro,
            MatKhau = hasher.Hash(request.MatKhau),
            TrangThai = TrangThaiTaiKhoan.HoatDong,
            NgayTao = DateTime.UtcNow,
        };
        await GanThongTinAsync(tk, request.HoTen, request.SoDienThoai, request.Email, request.Cccd, ct);
        tk.MaCoSo = maCoSo;
        db.TaiKhoan.Add(tk);
        await db.SaveChangesAsync(ct);
        return tk.MaTaiKhoan;
    }

    public async Task CapNhatAsync(string maTaiKhoan, CapNhatTaiKhoanRequest request, CancellationToken ct = default)
    {
        var tk = await db.TaiKhoan.Include(x => x.VaiTro).FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan, ct)
                 ?? throw new NotFoundException("Không tìm thấy tài khoản.");
        var vaiTroCu = tk.VaiTro.TenVaiTro;
        if ((vaiTroCu == VaiTros.NguoiDan) != (request.VaiTro == VaiTros.NguoiDan))
            throw new BadRequestException("Không thể chuyển đổi giữa tài khoản người dân và tài khoản nhân viên.");
        if (maTaiKhoan == currentUser.Id && request.VaiTro != VaiTros.QuanTriVien)
            throw new BadRequestException("Không thể tự bỏ quyền quản trị của chính mình.");

        var maCoSo = await KiemTraCoSoAsync(request.VaiTro, request.MaCoSo, tk.MaCoSo, ct);
        var doiQuyen = vaiTroCu != request.VaiTro || tk.MaCoSo != maCoSo;
        if (vaiTroCu != request.VaiTro) tk.MaVaiTro = (await TimVaiTroAsync(request.VaiTro, ct)).MaVaiTro;
        await GanThongTinAsync(tk, request.HoTen, request.SoDienThoai, request.Email, request.Cccd, ct);
        tk.MaCoSo = maCoSo;
        await db.SaveChangesAsync(ct);

        // Vai trò và cơ sở nằm trong JWT: buộc đăng nhập lại để nhận quyền mới
        if (doiQuyen) await DangXuatMoiThietBiAsync(maTaiKhoan, ct);
    }

    public async Task KhoaAsync(string maTaiKhoan, CancellationToken ct = default)
    {
        if (maTaiKhoan == currentUser.Id) throw new BadRequestException("Không thể tự khóa tài khoản của mình.");
        var tk = await TimAsync(maTaiKhoan, ct);
        if (tk.TrangThai == TrangThaiTaiKhoan.BiKhoa) throw new BadRequestException("Tài khoản đã bị khóa.");
        tk.TrangThai = TrangThaiTaiKhoan.BiKhoa;
        await db.SaveChangesAsync(ct);
        await DangXuatMoiThietBiAsync(maTaiKhoan, ct);
    }

    public async Task MoKhoaAsync(string maTaiKhoan, CancellationToken ct = default)
    {
        var tk = await TimAsync(maTaiKhoan, ct);
        if (tk.TrangThai != TrangThaiTaiKhoan.BiKhoa) throw new BadRequestException("Tài khoản không ở trạng thái bị khóa.");
        tk.TrangThai = TrangThaiTaiKhoan.HoatDong;
        await db.SaveChangesAsync(ct);
    }

    public async Task DatLaiMatKhauAsync(string maTaiKhoan, DatLaiMatKhauTaiKhoanRequest request, CancellationToken ct = default)
    {
        var tk = await TimAsync(maTaiKhoan, ct);
        tk.MatKhau = hasher.Hash(request.MatKhauMoi);
        await db.SaveChangesAsync(ct);
        await DangXuatMoiThietBiAsync(maTaiKhoan, ct);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<TaiKhoan> TimAsync(string maTaiKhoan, CancellationToken ct) =>
        await db.TaiKhoan.FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan, ct)
        ?? throw new NotFoundException("Không tìm thấy tài khoản.");

    private async Task<VaiTro> TimVaiTroAsync(string tenVaiTro, CancellationToken ct) =>
        await db.VaiTro.FirstOrDefaultAsync(x => x.TenVaiTro == tenVaiTro, ct)
        ?? throw new BadRequestException("Vai trò không hợp lệ.");

    /// <summary>
    /// Nhân viên bắt buộc gắn một cơ sở đang hoạt động (giữ nguyên cơ sở cũ thì không cần đang hoạt động);
    /// người dân và quản trị viên không gắn cơ sở. Trả về mã cơ sở sẽ lưu.
    /// </summary>
    private async Task<string?> KiemTraCoSoAsync(string vaiTro, string? maCoSo, string? maCoSoCu, CancellationToken ct)
    {
        if (!VaiTroCanCoSo.Contains(vaiTro)) return null;
        if (maCoSo is not { } ma) throw new BadRequestException("Nhân viên phải được gán cơ sở y tế.");
        var dangHoatDong = await db.CoSoYTe.Where(c => c.MaCoSo == ma).Select(c => (bool?)c.TrangThai).FirstOrDefaultAsync(ct)
                           ?? throw new BadRequestException("Cơ sở y tế không tồn tại.");
        if (!dangHoatDong && ma != maCoSoCu) throw new BadRequestException("Cơ sở y tế đang ngừng hoạt động.");
        return ma;
    }

    private async Task GanThongTinAsync(
        TaiKhoan tk, string hoTen, string soDienThoai, string? email, string? cccd, CancellationToken ct)
    {
        var emailMoi = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        var cccdMoi = string.IsNullOrWhiteSpace(cccd) ? null : cccd.Trim();
        var ma = tk.MaTaiKhoan;
        if (await db.TaiKhoan.AnyAsync(x => x.MaTaiKhoan != ma && x.SoDienThoai == soDienThoai, ct))
            throw new ConflictException("Số điện thoại đã được dùng cho tài khoản khác.");
        if (emailMoi != null && await db.TaiKhoan.AnyAsync(x => x.MaTaiKhoan != ma && x.Email == emailMoi, ct))
            throw new ConflictException("Email đã được dùng cho tài khoản khác.");
        if (cccdMoi != null && await db.TaiKhoan.AnyAsync(x => x.MaTaiKhoan != ma && x.Cccd == cccdMoi, ct))
            throw new ConflictException("CCCD đã được dùng cho tài khoản khác.");

        tk.HoTen = hoTen.Trim();
        tk.SoDienThoai = soDienThoai;
        tk.Email = emailMoi;
        tk.Cccd = cccdMoi;
    }

    private Task DangXuatMoiThietBiAsync(string maTaiKhoan, CancellationToken ct) =>
        db.RefreshToken.Where(x => x.MaTaiKhoan == maTaiKhoan).ExecuteDeleteAsync(ct);

    private static readonly Expression<Func<TaiKhoan, TaiKhoanResponse>> ToResponse = x => new TaiKhoanResponse(
        x.MaTaiKhoan, x.HoTen, x.SoDienThoai, x.Email, x.Cccd, x.VaiTro.TenVaiTro, x.MaCoSo,
        x.CoSo != null ? x.CoSo.TenCoSo : null, x.TrangThai, x.NgayTao);
}
