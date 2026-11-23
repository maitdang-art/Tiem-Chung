using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class HoTroTuVanService(IAppDbContext db, ICurrentUser currentUser, IRealtimeNotifier realtime) : IHoTroTuVanService
{
    public Task<BasePaginationResponse<CuocTroChuyenResponse>> LayDanhSachAsync(CuocTroChuyenQuery query, CancellationToken ct = default)
    {
        // Nhân viên chỉ thấy các cuộc trò chuyện người dân đã yêu cầu gặp nhân viên
        var q = db.CuocTroChuyen.Where(c => c.CheDo == CheDoChat.NhanVien);
        q = query.TrangThai is { } trangThai
            ? q.Where(c => c.TrangThai == trangThai)
            : q.Where(c => c.TrangThai == TrangThaiChat.ChoNhanVien || c.TrangThai == TrangThaiChat.DangHoTro);
        if (query.CuaToi == true)
        {
            var ma = currentUser.Id;
            q = q.Where(c => c.MaNhanVien == ma);
        }
        if (!string.IsNullOrWhiteSpace(query.Filter))
        {
            var tuKhoa = query.Filter.Trim().ToLower();
            q = q.Where(c => c.TaiKhoan != null
                             && (c.TaiKhoan.HoTen.ToLower().Contains(tuKhoa) || c.TaiKhoan.SoDienThoai.Contains(tuKhoa)));
        }

        // Đang chờ lên đầu (chờ lâu nhất trước), sau đó các cuộc vừa có hoạt động
        return q.OrderBy(c => c.TrangThai == TrangThaiChat.ChoNhanVien ? 0 : 1)
            .ThenBy(c => c.TrangThai == TrangThaiChat.ChoNhanVien ? c.ThoiGianChuyenNhanVien : null)
            .ThenByDescending(c => c.NgayCapNhat)
            .Select(TroChuyenChung.ChieuCuocTroChuyen(true))
            .ToPageAsync(query, ct);
    }

    public async Task<ChiTietCuocTroChuyenResponse> LayAsync(string maCuocTroChuyen, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, ct);
        return new ChiTietCuocTroChuyenResponse(
            await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, true, ct),
            await TroChuyenChung.LayTinNhanAsync(db, c.MaCuocTroChuyen, ct));
    }

    public async Task<CuocTroChuyenResponse> TiepNhanAsync(string maCuocTroChuyen, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        if (!await db.CuocTroChuyen.AnyAsync(c => c.MaCuocTroChuyen == maCuocTroChuyen && c.CheDo == CheDoChat.NhanVien, ct))
            throw new NotFoundException("Không tìm thấy yêu cầu tư vấn.");
        // Cập nhật có điều kiện để hai nhân viên bấm cùng lúc thì chỉ một người nhận được
        var soDong = await db.CuocTroChuyen
            .Where(c => c.MaCuocTroChuyen == maCuocTroChuyen && c.TrangThai == TrangThaiChat.ChoNhanVien)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.MaNhanVien, ma)
                .SetProperty(c => c.TrangThai, TrangThaiChat.DangHoTro)
                .SetProperty(c => c.NgayCapNhat, DateTime.UtcNow), ct);
        if (soDong == 0) throw new ConflictException("Yêu cầu này đã được nhân viên khác tiếp nhận hoặc đã đóng.");

        await TroChuyenChung.DayCapNhatAsync(db, realtime, maCuocTroChuyen, ct);
        return await TroChuyenChung.LayCuocTroChuyenAsync(db, maCuocTroChuyen, true, ct);
    }

    public async Task<TinNhanResponse> GuiTinNhanAsync(string maCuocTroChuyen, GuiTinNhanRequest request, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, ct);
        if (c.TrangThai != TrangThaiChat.DangHoTro)
            throw new ConflictException("Hãy tiếp nhận cuộc trò chuyện trước khi trả lời.");
        if (c.MaNhanVien != currentUser.Id) throw new ForbiddenException("Cuộc trò chuyện này do nhân viên khác phụ trách.");

        var tin = TroChuyenChung.ThemTinNhan(db, c, LoaiNguoiGui.NhanVien, currentUser.Id, request.NoiDung);
        await db.SaveChangesAsync(ct);

        var phanHoi = await TroChuyenChung.LayMotTinNhanAsync(db, tin, ct);
        await realtime.GuiChoNhomAsync(NhomRealtime.CuocTroChuyen(c.MaCuocTroChuyen), SuKienChat.TinNhanMoi, phanHoi);
        if (c.MaTaiKhoan is { } nguoiDan) await realtime.GuiChoTaiKhoanAsync(nguoiDan, SuKienChat.TinNhanMoi, phanHoi);
        await TroChuyenChung.DayCapNhatAsync(db, realtime, c.MaCuocTroChuyen, ct);
        return phanHoi;
    }

    public async Task<CuocTroChuyenResponse> DongAsync(string maCuocTroChuyen, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, ct);
        if (c.TrangThai == TrangThaiChat.DaDong) throw new ConflictException("Cuộc trò chuyện đã được đóng.");
        // Đang có người phụ trách thì chỉ người đó (hoặc quản trị viên) được đóng
        if (c.TrangThai == TrangThaiChat.DangHoTro && c.MaNhanVien != currentUser.Id && currentUser.VaiTro != VaiTros.QuanTriVien)
            throw new ForbiddenException("Cuộc trò chuyện này do nhân viên khác phụ trách.");

        c.TrangThai = TrangThaiChat.DaDong;
        c.MaNhanVien ??= currentUser.Id;
        c.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        await TroChuyenChung.DayCapNhatAsync(db, realtime, c.MaCuocTroChuyen, ct);
        return await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, true, ct);
    }

    public async Task DanhDauDaDocAsync(string maCuocTroChuyen, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, ct);
        await db.TinNhan
            .Where(t => t.MaCuocTroChuyen == c.MaCuocTroChuyen && t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung && !t.DaDoc)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.DaDoc, true), ct);
    }

    private async Task<CuocTroChuyen> TimAsync(string maCuocTroChuyen, CancellationToken ct) =>
        await db.CuocTroChuyen.FirstOrDefaultAsync(c => c.MaCuocTroChuyen == maCuocTroChuyen && c.CheDo == CheDoChat.NhanVien, ct)
        ?? throw new NotFoundException("Không tìm thấy yêu cầu tư vấn.");
}
