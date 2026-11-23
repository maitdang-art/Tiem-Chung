using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Dtos.TroChuyen.Requests;
using TiemChung.Application.Dtos.TroChuyen.Responses;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TroChuyen;

public partial class TroChuyenService(
    IAppDbContext db, ICurrentUser currentUser, ITroLyAiService troLyAi, IRealtimeNotifier realtime, IThongBaoService thongBaoService)
    : ITroChuyenService
{
    public async Task<CuocTroChuyenResponse> TaoAsync(TaoCuocTroChuyenRequest request, string? maPhienKhach, CancellationToken ct = default)
    {
        var phien = PhienKhach(maPhienKhach);
        if (request.MaHoSo is { } maHoSo) await KiemTraHoSoAsync(maHoSo, ct);

        var motGioTruoc = DateTime.UtcNow.AddHours(-1);
        if (await CuaToi(phien).CountAsync(c => c.NgayTao > motGioTruoc, ct) >= GioiHanChat.SoCuocTroChuyenMoiGio)
            throw new TooManyRequestsException("Bạn đã mở quá nhiều cuộc trò chuyện. Vui lòng thử lại sau ít phút.");

        var bayGio = DateTime.UtcNow;
        var c = new CuocTroChuyen
        {
            MaTaiKhoan = currentUser.MaTaiKhoan, MaPhienKhach = phien, MaHoSo = request.MaHoSo,
            CheDo = CheDoChat.Ai, TrangThai = TrangThaiChat.DangChatAi, NgayTao = bayGio, NgayCapNhat = bayGio,
        };
        db.CuocTroChuyen.Add(c);
        await db.SaveChangesAsync(ct);
        return await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, false, ct);
    }

    public Task<List<CuocTroChuyenResponse>> LayCuaToiAsync(string? maPhienKhach, CancellationToken ct = default) =>
        CuaToi(PhienKhach(maPhienKhach))
            .OrderByDescending(c => c.NgayCapNhat).Take(20)
            .Select(TroChuyenChung.ChieuCuocTroChuyen(false))
            .ToListAsync(ct);

    public async Task<ChiTietCuocTroChuyenResponse> LayAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, maPhienKhach, ct);
        return new ChiTietCuocTroChuyenResponse(
            await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, false, ct),
            await TroChuyenChung.LayTinNhanAsync(db, c.MaCuocTroChuyen, ct));
    }

    public async Task<GuiTinNhanResponse> GuiTinNhanAsync(
        string maCuocTroChuyen, GuiTinNhanRequest request, string? maPhienKhach, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, maPhienKhach, ct);
        if (c.TrangThai == TrangThaiChat.DaDong)
            throw new ConflictException("Cuộc trò chuyện đã kết thúc. Vui lòng bắt đầu cuộc trò chuyện mới.");
        await KiemTraTanSuatAsync(PhienKhach(maPhienKhach), ct);

        var tin = TroChuyenChung.ThemTinNhan(db, c, LoaiNguoiGui.NguoiDung, currentUser.MaTaiKhoan, request.NoiDung);
        await db.SaveChangesAsync(ct);
        TinNhan? traLoi = null;

        if (c.CheDo == CheDoChat.NhanVien)
        {
            // Đã chuyển cho nhân viên: AI im lặng, chỉ chuyển tin tới bàn tư vấn
            await realtime.GuiChoNhomAsync(NhomRealtime.CuocTroChuyen(c.MaCuocTroChuyen), SuKienChat.TinNhanMoi,
                await TroChuyenChung.LayMotTinNhanAsync(db, tin, ct));
            await TroChuyenChung.DayCapNhatAsync(db, realtime, c.MaCuocTroChuyen, ct);
        }
        else if (VanBanTiengViet.LaYeuCauGapNhanVien(request.NoiDung))
        {
            if (currentUser.MaTaiKhoan is null)
                traLoi = await LuuTraLoiAiAsync(c, NoiDungAi.CanDangNhapDeGapNhanVien, ct);
            else
                await ChuyenNhanVienAsync(c, ct);
        }
        else
        {
            var hoiThoai = await HoiThoaiGanDayAsync(c.MaCuocTroChuyen, ct);
            traLoi = await LuuTraLoiAiAsync(c, await troLyAi.TraLoiAsync(c.MaHoSo, hoiThoai, ct), ct);
        }

        return new GuiTinNhanResponse(
            await TroChuyenChung.LayMotTinNhanAsync(db, tin, ct),
            traLoi is null ? null : await TroChuyenChung.LayMotTinNhanAsync(db, traLoi, ct),
            await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, false, ct));
    }

    public async Task<CuocTroChuyenResponse> GapNhanVienAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default)
    {
        if (currentUser.MaTaiKhoan is null) throw new UnauthorizedException("Vui lòng đăng nhập để gặp nhân viên tư vấn.");
        var c = await TimAsync(maCuocTroChuyen, maPhienKhach, ct);
        if (c.TrangThai == TrangThaiChat.DaDong)
            throw new ConflictException("Cuộc trò chuyện đã kết thúc. Vui lòng bắt đầu cuộc trò chuyện mới.");
        if (c.CheDo != CheDoChat.NhanVien) await ChuyenNhanVienAsync(c, ct);
        return await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, false, ct);
    }

    public async Task<CuocTroChuyenResponse> DoiHoSoAsync(
        string maCuocTroChuyen, DoiHoSoTroChuyenRequest request, string? maPhienKhach, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, maPhienKhach, ct);
        if (request.MaHoSo is { } maHoSo) await KiemTraHoSoAsync(maHoSo, ct);
        c.MaHoSo = request.MaHoSo;
        c.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, false, ct);
    }

    public async Task DanhDauDaDocAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct = default)
    {
        var c = await TimAsync(maCuocTroChuyen, maPhienKhach, ct);
        await db.TinNhan
            .Where(t => t.MaCuocTroChuyen == c.MaCuocTroChuyen && t.LoaiNguoiGui != LoaiNguoiGui.NguoiDung && !t.DaDoc)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.DaDoc, true), ct);
    }

    // ---------------- Hỗ trợ ----------------

    [GeneratedRegex("^[A-Za-z0-9_-]{16,100}$")]
    private static partial Regex MauPhienKhach();

    /// <summary>Mã phiên khách hợp lệ khi chưa đăng nhập; null khi đã đăng nhập (dùng tài khoản).</summary>
    private string? PhienKhach(string? maPhienKhach)
    {
        if (currentUser.MaTaiKhoan is not null) return null;
        if (string.IsNullOrEmpty(maPhienKhach) || !MauPhienKhach().IsMatch(maPhienKhach))
            throw new BadRequestException("Phiên trò chuyện không hợp lệ. Vui lòng tải lại trang.");
        return maPhienKhach;
    }

    private IQueryable<CuocTroChuyen> CuaToi(string? phienKhach) =>
        currentUser.MaTaiKhoan is { } ma
            ? db.CuocTroChuyen.Where(c => c.MaTaiKhoan == ma)
            : db.CuocTroChuyen.Where(c => c.MaTaiKhoan == null && c.MaPhienKhach == phienKhach);

    private async Task<CuocTroChuyen> TimAsync(string maCuocTroChuyen, string? maPhienKhach, CancellationToken ct)
    {
        var c = await CuaToi(PhienKhach(maPhienKhach)).FirstOrDefaultAsync(x => x.MaCuocTroChuyen == maCuocTroChuyen, ct);

        // Khách vừa đăng nhập: nhận lại cuộc trò chuyện đã bắt đầu từ cùng trình duyệt khi chưa đăng nhập
        if (c is null && currentUser.MaTaiKhoan is { } ma && !string.IsNullOrEmpty(maPhienKhach) && MauPhienKhach().IsMatch(maPhienKhach))
        {
            c = await db.CuocTroChuyen.FirstOrDefaultAsync(
                x => x.MaCuocTroChuyen == maCuocTroChuyen && x.MaTaiKhoan == null && x.MaPhienKhach == maPhienKhach, ct);
            if (c is not null)
            {
                c.MaTaiKhoan = ma;
                await db.SaveChangesAsync(ct);
            }
        }
        return c ?? throw new NotFoundException("Không tìm thấy cuộc trò chuyện.");
    }

    private async Task KiemTraHoSoAsync(string maHoSo, CancellationToken ct)
    {
        var ma = currentUser.MaTaiKhoan ?? throw new UnauthorizedException("Vui lòng đăng nhập để chọn hồ sơ người tiêm.");
        if (!await db.HoSoBenhNhan.AnyAsync(h => h.MaHoSo == maHoSo && h.MaTaiKhoan == ma, ct))
            throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");
    }

    private async Task KiemTraTanSuatAsync(string? phienKhach, CancellationToken ct)
    {
        var motPhutTruoc = DateTime.UtcNow.AddMinutes(-1);
        var soTin = await CuaToi(phienKhach).SelectMany(c => c.DsTinNhan)
            .CountAsync(t => t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung && t.ThoiGianGui > motPhutTruoc, ct);
        if (soTin >= GioiHanChat.SoTinNhanMoiPhut)
            throw new TooManyRequestsException("Bạn gửi tin nhắn quá nhanh. Vui lòng chờ một chút rồi thử lại.");
    }

    private async Task<TinNhan> LuuTraLoiAiAsync(CuocTroChuyen c, string noiDung, CancellationToken ct)
    {
        var tin = TroChuyenChung.ThemTinNhan(db, c, LoaiNguoiGui.Ai, null, noiDung);
        await db.SaveChangesAsync(ct);
        return tin;
    }

    /// <summary>Các tin gần nhất giữa người dùng và AI, xen kẽ đúng thứ tự (gộp tin liền nhau cùng một bên).</summary>
    private async Task<List<AiTinNhan>> HoiThoaiGanDayAsync(string maCuocTroChuyen, CancellationToken ct)
    {
        var ganDay = await db.TinNhan
            .Where(t => t.MaCuocTroChuyen == maCuocTroChuyen
                        && (t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung || t.LoaiNguoiGui == LoaiNguoiGui.Ai))
            .OrderByDescending(t => t.ThoiGianGui).ThenByDescending(t => t.MaTinNhan)
            .Take(GioiHanChat.SoTinNhanNguCanh)
            .Select(t => new { t.LoaiNguoiGui, t.NoiDung })
            .ToListAsync(ct);
        ganDay.Reverse();

        var hoiThoai = new List<AiTinNhan>();
        foreach (var t in ganDay)
        {
            var vaiTro = t.LoaiNguoiGui == LoaiNguoiGui.NguoiDung ? AiTinNhan.NguoiDung : AiTinNhan.TroLy;
            if (hoiThoai.Count == 0 && vaiTro == AiTinNhan.TroLy) continue; // hội thoại phải bắt đầu bằng người dùng
            if (hoiThoai.Count > 0 && hoiThoai[^1].VaiTro == vaiTro)
                hoiThoai[^1] = hoiThoai[^1] with { NoiDung = $"{hoiThoai[^1].NoiDung}\n\n{t.NoiDung}" };
            else
                hoiThoai.Add(new AiTinNhan(vaiTro, t.NoiDung));
        }
        return hoiThoai;
    }

    private async Task ChuyenNhanVienAsync(CuocTroChuyen c, CancellationToken ct)
    {
        c.CheDo = CheDoChat.NhanVien;
        c.TrangThai = TrangThaiChat.ChoNhanVien;
        c.ThoiGianChuyenNhanVien = DateTime.UtcNow;
        c.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        var thongTin = await TroChuyenChung.LayCuocTroChuyenAsync(db, c.MaCuocTroChuyen, true, ct);
        await realtime.GuiChoNhomAsync(NhomRealtime.NhanVienTuVan, SuKienChat.YeuCauHoTro, thongTin);

        // Thông báo lưu lại cho lễ tân đang không mở trang tư vấn
        var leTan = await db.TaiKhoan
            .Where(t => t.VaiTro.TenVaiTro == VaiTros.LeTanThuNgan && t.TrangThai == TrangThaiTaiKhoan.HoatDong)
            .Select(t => t.MaTaiKhoan).ToListAsync(ct);
        var noiDung = $"{thongTin.TenNguoiDung ?? "Người dân"} cần gặp nhân viên tư vấn. Mở trang Tư vấn trực tuyến để tiếp nhận.";
        await thongBaoService.TaoNhieuAsync(
            leTan.Select(ma => new TaoThongBaoRequest(ma, "Yêu cầu tư vấn mới", noiDung, LoaiThongBao.YeuCauHoTroChat)), ct);
    }
}
