using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TroChuyen;

/// <summary>Phần dùng chung giữa chat phía người dân (TroChuyenService) và bàn tư vấn của nhân viên (HoTroTuVanService).</summary>
internal static class TroChuyenChung
{
    /// <param name="choNhanVien">true: đếm tin chưa đọc của người dân; false: đếm tin chưa đọc của AI/nhân viên.</param>
    public static Expression<Func<CuocTroChuyen, CuocTroChuyenResponse>> ChieuCuocTroChuyen(bool choNhanVien) => c =>
        new CuocTroChuyenResponse(
            c.MaCuocTroChuyen, c.CheDo, c.TrangThai, c.MaHoSo, c.HoSo != null ? c.HoSo.HoTen : null,
            c.TaiKhoan != null ? c.TaiKhoan.HoTen : null, c.MaNhanVien, c.NhanVien != null ? c.NhanVien.HoTen : null,
            c.ThoiGianChuyenNhanVien, c.NgayTao, c.NgayCapNhat,
            c.DsTinNhan.OrderByDescending(t => t.ThoiGianGui).Select(t => t.NoiDung).FirstOrDefault(),
            c.DsTinNhan.Count(t => !t.DaDoc && (choNhanVien
                ? t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung
                : t.LoaiNguoiGui != LoaiNguoiGui.NguoiDung)));

    private static readonly Expression<Func<TinNhan, TinNhanResponse>> ChieuTinNhan = t =>
        new TinNhanResponse(t.MaTinNhan, t.MaCuocTroChuyen, t.LoaiNguoiGui, t.NguoiGui != null ? t.NguoiGui.HoTen : null,
            t.NoiDung, t.DaDoc, t.ThoiGianGui);

    public static Task<CuocTroChuyenResponse> LayCuocTroChuyenAsync(IAppDbContext db, string ma, bool choNhanVien, CancellationToken ct) =>
        db.CuocTroChuyen.Where(c => c.MaCuocTroChuyen == ma).Select(ChieuCuocTroChuyen(choNhanVien)).FirstAsync(ct);

    public static Task<List<TinNhanResponse>> LayTinNhanAsync(IAppDbContext db, string maCuocTroChuyen, CancellationToken ct) =>
        db.TinNhan.Where(t => t.MaCuocTroChuyen == maCuocTroChuyen)
            .OrderBy(t => t.ThoiGianGui).ThenBy(t => t.MaTinNhan)
            .Select(ChieuTinNhan).ToListAsync(ct);

    public static Task<TinNhanResponse> LayMotTinNhanAsync(IAppDbContext db, TinNhan tinNhan, CancellationToken ct) =>
        db.TinNhan.Where(t => t.MaTinNhan == tinNhan.MaTinNhan).Select(ChieuTinNhan).FirstAsync(ct);

    /// <summary>Thêm tin nhắn vào cuộc trò chuyện (chưa lưu) và cập nhật thời điểm hoạt động.</summary>
    public static TinNhan ThemTinNhan(IAppDbContext db, CuocTroChuyen c, string loaiNguoiGui, string? maNguoiGui, string noiDung)
    {
        var bayGio = DateTime.UtcNow;
        var tin = new TinNhan
        {
            MaCuocTroChuyen = c.MaCuocTroChuyen, LoaiNguoiGui = loaiNguoiGui, MaNguoiGui = maNguoiGui,
            NoiDung = noiDung.Trim(), DaDoc = false, ThoiGianGui = bayGio,
        };
        db.TinNhan.Add(tin);
        c.NgayCapNhat = bayGio;
        return tin;
    }

    /// <summary>Báo cho bàn tư vấn và người dân biết cuộc trò chuyện vừa thay đổi (trạng thái, tin mới, số chưa đọc).</summary>
    public static async Task DayCapNhatAsync(IAppDbContext db, IRealtimeNotifier realtime, string ma, CancellationToken ct)
    {
        var choNhanVien = await LayCuocTroChuyenAsync(db, ma, true, ct);
        await realtime.GuiChoNhomAsync(NhomRealtime.NhanVienTuVan, SuKienChat.CapNhatCuocTroChuyen, choNhanVien);

        var maNguoiDan = await db.CuocTroChuyen.Where(c => c.MaCuocTroChuyen == ma).Select(c => c.MaTaiKhoan).FirstAsync(ct);
        if (maNguoiDan is { } tk)
            await realtime.GuiChoTaiKhoanAsync(tk, SuKienChat.CapNhatCuocTroChuyen, await LayCuocTroChuyenAsync(db, ma, false, ct));
    }
}
