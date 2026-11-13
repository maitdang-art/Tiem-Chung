using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class TiepNhanService(IAppDbContext db, ICurrentUser currentUser, IThongBaoService thongBaoService) : ITiepNhanService
{
    public Task<BasePaginationResponse<PhieuTaiCoSoResponse>> DanhSachAsync(PhieuTaiCoSoQuery query, CancellationToken ct = default)
    {
        var q = Loc(query.Ngay, query.Filter);
        if (!string.IsNullOrWhiteSpace(query.TrangThai)) q = q.Where(p => p.TrangThai == query.TrangThai);
        return q.OrderBy(p => p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau)
            .ThenBy(p => p.KhungGio != null ? p.KhungGio.GioBatDau : p.Dot!.GioBatDau)
            .ThenBy(p => p.NgayTao)
            .Select(PhieuTaiCoSo.ToResponse(db))
            .ToPageAsync(query, ct);
    }

    public Task<Dictionary<string, int>> DemTheoTrangThaiAsync(DateOnly? ngay, string? tuKhoa, CancellationToken ct = default) =>
        Loc(ngay, tuKhoa).GroupBy(p => p.TrangThai).ToDictionaryAsync(g => g.Key, g => g.Count(), ct);

    public async Task<PhieuTaiCoSoResponse> LayAsync(string maPhieu, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        return await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu && p.MaCoSo == coSo)
                   .Select(PhieuTaiCoSo.ToResponse(db)).FirstOrDefaultAsync(ct)
               ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký tại cơ sở của bạn.");
    }

    public async Task DuyetAsync(string maPhieu, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.HoSo).TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai != TrangThaiPhieu.ChoDuyet) throw new ConflictException("Chỉ duyệt được phiếu đang chờ duyệt.");

        Duyet(phieu);
        await db.SaveChangesAsync(ct);
        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, "Phiếu đăng ký đã được duyệt",
            $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} đã được duyệt. "
            + "Vui lòng đến đúng ngày hẹn, mang theo giấy tờ tùy thân và sổ tiêm chủng (nếu có).",
            LoaiThongBao.KetQuaDuyet, phieu.MaPhieu), ct);
    }

    public async Task TuChoiAsync(string maPhieu, TuChoiPhieuRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy
            .Include(p => p.HoSo).Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai is not (TrangThaiPhieu.ChoDuyet or TrangThaiPhieu.YeuCauBoSung or TrangThaiPhieu.DaDuyet))
            throw new ConflictException("Chỉ từ chối được phiếu chờ duyệt hoặc đã duyệt nhưng chưa check-in.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        phieu.TrangThai = TrangThaiPhieu.TuChoi;
        phieu.LyDo = request.LyDo.Trim();
        phieu.MaNguoiDuyet = currentUser.Id;
        phieu.NgayCapNhat = DateTime.UtcNow;
        foreach (var c in phieu.DsChiTietPhieuDangKy) c.TrangThai = TrangThaiChiTiet.DaHuy;
        var soTienHoan = PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
        // Trả lại chỗ trong khung giờ đã đặt
        if (phieu.MaKhungGio is { } maKhungGio)
            await db.KhungGio.Where(k => k.MaKhungGio == maKhungGio && k.SoLuongDaDat > 0)
                .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat - 1), ct);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, "Phiếu đăng ký bị từ chối",
            $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} không được duyệt. Lý do: {phieu.LyDo.TrimEnd('.')}."
            + PhieuTaiCoSo.CauHoanTien(soTienHoan),
            LoaiThongBao.KetQuaDuyet, phieu.MaPhieu), ct);
    }

    public async Task YeuCauBoSungAsync(string maPhieu, TuChoiPhieuRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.HoSo).TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai != TrangThaiPhieu.ChoDuyet || phieu.MaKhungGio is null)
            throw new ConflictException("Chỉ yêu cầu bổ sung được với phiếu tiêm dịch vụ đang chờ duyệt.");

        phieu.TrangThai = TrangThaiPhieu.YeuCauBoSung;
        phieu.LyDo = request.LyDo.Trim();
        phieu.MaNguoiDuyet = currentUser.Id;
        phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, "Phiếu đăng ký cần bổ sung thông tin",
            $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} cần bổ sung: {phieu.LyDo.TrimEnd('.')}. "
            + "Vui lòng vào chi tiết phiếu để đổi lịch hẹn hoặc cập nhật hồ sơ.",
            LoaiThongBao.KetQuaDuyet, phieu.MaPhieu), ct);
    }

    public async Task CheckInAsync(string maPhieu, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.KhungGio).Include(p => p.Dot)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai is not (TrangThaiPhieu.ChoDuyet or TrangThaiPhieu.DaDuyet))
            throw new ConflictException("Phiếu không ở trạng thái chờ check-in.");

        var (tu, den) = PhieuTaiCoSo.NgayHen(phieu);
        var homNay = GioVietNam.Today;
        if (homNay < tu || homNay > den)
            throw new ConflictException(tu == den
                ? $"Chỉ check-in được vào ngày hẹn {tu:dd/MM/yyyy}."
                : $"Chỉ check-in được trong thời gian đợt tiêm ({tu:dd/MM/yyyy} – {den:dd/MM/yyyy}).");

        if (phieu.TrangThai == TrangThaiPhieu.ChoDuyet) Duyet(phieu);
        phieu.TrangThai = TrangThaiPhieu.ChoKham;
        phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private IQueryable<PhieuDangKy> Loc(DateOnly? ngay, string? tuKhoa)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var q = db.PhieuDangKy.Where(p => p.MaCoSo == coSo).LocTuKhoa(tuKhoa);
        if (ngay is { } d)
            q = q.Where(p => p.KhungGio != null
                ? p.KhungGio.Ngay == d
                : p.Dot!.NgayBatDau <= d && p.Dot.NgayKetThuc >= d);
        return q;
    }

    private void Duyet(PhieuDangKy phieu)
    {
        phieu.TrangThai = TrangThaiPhieu.DaDuyet;
        phieu.MaNguoiDuyet = currentUser.Id;
        phieu.NgayCapNhat = DateTime.UtcNow;
    }
}
