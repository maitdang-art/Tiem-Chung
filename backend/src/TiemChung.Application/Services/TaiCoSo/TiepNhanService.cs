using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Models;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.HoSo.Responses;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.HoSo;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.Tcmr;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TaiCoSo;

/// <summary>
/// Bước 1 của quy trình tiêm tại cơ sở – đăng ký tại quầy lễ tân:
/// check-in lịch hẹn đã đặt online, hoặc đăng ký mới cho khách đến trực tiếp (vãng lai).
/// Không có bước duyệt: đặt online xong là có lịch hẹn.
/// </summary>
public class TiepNhanService(
    IAppDbContext db, ICurrentUser currentUser, IThongBaoService thongBaoService, ILichTiemRuleEngine ruleEngine,
    IDangKyTcmrService dangKyTcmr) : ITiepNhanService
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

    public async Task CheckInAsync(string maPhieu, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy.Include(p => p.KhungGio).Include(p => p.Dot)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (phieu.TrangThai != TrangThaiPhieu.DaDatLich)
            throw new ConflictException("Phiếu không ở trạng thái chờ check-in.");
        if (phieu.Dot is { } dot && dot.TrangThai is not (TrangThaiDot.SapDienRa or TrangThaiDot.DangDienRa))
            throw new ConflictException("Đợt tiêm đang tạm dừng hoặc đã kết thúc nên không thể check-in.");

        var (tu, den) = PhieuTaiCoSo.NgayHen(phieu);
        var homNay = GioVietNam.Today;
        if (homNay < tu || homNay > den)
            throw new ConflictException(tu == den
                ? $"Chỉ check-in được vào ngày hẹn {tu:dd/MM/yyyy}."
                : $"Chỉ check-in được trong thời gian đợt tiêm ({tu:dd/MM/yyyy} – {den:dd/MM/yyyy}).");

        phieu.TrangThai = TrangThaiPhieu.ChoKham;
        phieu.MaNguoiTiepNhan = currentUser.Id;
        phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task HuyAsync(string maPhieu, HuyPhieuTaiCoSoRequest request, CancellationToken ct = default)
    {
        var phieu = await db.PhieuDangKy
            .Include(p => p.HoSo).Include(p => p.DsChiTietPhieuDangKy).Include(p => p.DsThanhToan)
            .TimTaiCoSoAsync(maPhieu, currentUser.CoSoBatBuoc, ct);
        if (!QuyDinhDatLich.PhieuDuocHuy.Contains(phieu.TrangThai))
            throw new ConflictException("Chỉ hủy được lịch hẹn khách chưa đến cơ sở.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        phieu.TrangThai = TrangThaiPhieu.DaHuy;
        phieu.LyDo = request.LyDo.Trim();
        phieu.NgayCapNhat = DateTime.UtcNow;
        foreach (var c in phieu.DsChiTietPhieuDangKy) c.TrangThai = TrangThaiChiTiet.DaHuy;
        var soTienHoan = PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
        if (phieu.MaKhungGio is { } maKhungGio)
            await db.KhungGio.Where(k => k.MaKhungGio == maKhungGio && k.SoLuongDaDat > 0)
                .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat - 1), ct);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, "Lịch hẹn tiêm đã bị hủy",
            $"Phiếu {phieu.SoDon} tiêm cho {phieu.HoSo.HoTen} đã được cơ sở hủy. Lý do: {phieu.LyDo.TrimEnd('.')}."
            + PhieuTaiCoSo.CauHoanTien(soTienHoan),
            LoaiThongBao.KetQuaDuyet, phieu.MaPhieu), ct);
    }

    // ---------------- Đăng ký tại quầy (khách đến trực tiếp) ----------------

    public async Task<HoSoResponse> TaoHoSoTaiQuayAsync(TaoHoSoTaiQuayRequest request, CancellationToken ct = default)
    {
        _ = currentUser.CoSoBatBuoc;
        HoSoService.KiemTraNgaySinh(request.NgaySinh);
        await HoSoService.KiemTraSoDinhDanhAsync(db, request.SoDinhDanh, null, ct);
        await HoSoService.KiemTraPhuongXaAsync(db, request.MaPhuongXa, ct);

        var hoSo = new HoSoBenhNhan
        {
            MaTaiKhoan = null, HoTen = request.HoTen.Trim(), NgaySinh = request.NgaySinh, GioiTinh = request.GioiTinh,
            SoDinhDanh = string.IsNullOrWhiteSpace(request.SoDinhDanh) ? null : request.SoDinhDanh.Trim(),
            HoTenNguoiLienHe = request.HoTenNguoiLienHe.Trim(), SdtNguoiLienHe = request.SdtNguoiLienHe.Trim(),
            // Quan hệ với chủ tài khoản chưa biết – người dân chọn lại khi liên kết hồ sơ
            QuanHe = QuanHe.Khac,
            MaPhuongXa = string.IsNullOrWhiteSpace(request.MaPhuongXa) ? null : request.MaPhuongXa,
            DiaChi = request.DiaChi?.Trim(), TienSuBenh = request.TienSuBenh?.Trim(), DiUng = request.DiUng?.Trim(),
            MaLienKet = TaoMaLienKet(), NgayTao = DateTime.UtcNow,
        };
        db.HoSoBenhNhan.Add(hoSo);
        await db.SaveChangesAsync(ct);
        return HoSoService.ToResponse(hoSo);
    }

    public async Task<List<KhungGioHomNayResponse>> KhungGioHomNayAsync(CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var homNay = GioVietNam.Today;
        return await db.KhungGio.Where(k => k.MaCoSo == coSo && k.Ngay == homNay)
            .OrderBy(k => k.GioBatDau)
            .Select(k => new KhungGioHomNayResponse(
                k.MaKhungGio, k.GioBatDau, k.GioKetThuc, k.SoLuongDaDat < k.SoLuongToiDa ? k.SoLuongToiDa - k.SoLuongDaDat : 0))
            .ToListAsync(ct);
    }

    public async Task<DangKyTaiQuayResponse> DangKyTaiQuayAsync(DangKyTaiQuayRequest request, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var hoSo = await db.HoSoBenhNhan.FirstOrDefaultAsync(h => h.MaHoSo == request.MaHoSo, ct)
                   ?? throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");
        var dsMaVaccine = request.DsMaVaccine.Distinct().ToList();
        var vaccine = await db.Vaccine.Where(v => dsMaVaccine.Contains(v.MaVaccine) && v.TrangThai)
            .Select(v => new { v.MaVaccine, v.Gia, v.ChuongTrinh.LoaiChuongTrinh })
            .ToListAsync(ct);
        if (vaccine.Count != dsMaVaccine.Count) throw new BadRequestException("Có vaccine không tồn tại hoặc đã ngừng cung cấp.");
        var loai = vaccine.Select(v => v.LoaiChuongTrinh).Distinct().ToList();
        if (loai.Count > 1)
            throw new BadRequestException("Không đăng ký chung vaccine tiêm chủng mở rộng với vaccine dịch vụ trong một phiếu.");

        string maPhieu;
        if (loai[0] == LoaiChuongTrinh.Tcmr)
        {
            var homNay = GioVietNam.Today;
            var maDot = await db.DotTiemChung
                            .Where(d => d.MaCoSo == coSo && TcmrConstants.TrangThaiDotMo.Contains(d.TrangThai)
                                        && d.NgayBatDau <= homNay && d.NgayKetThuc >= homNay)
                            .Select(d => d.MaDot).FirstOrDefaultAsync(ct)
                        ?? throw new ConflictException("Hôm nay cơ sở không có đợt tiêm chủng mở rộng nào đang diễn ra.");
            maPhieu = (await dangKyTcmr.TaoPhieuAsync(maDot, hoSo.MaHoSo, dsMaVaccine, currentUser.Id, ct)).MaPhieu;
        }
        else
        {
            maPhieu = await DangKyDichVuTaiQuayAsync(coSo, hoSo, dsMaVaccine, vaccine.ToDictionary(v => v.MaVaccine, v => v.Gia),
                request.MaKhungGio, ct);
        }

        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu).Select(p => new { p.SoDon, p.TongTien }).FirstAsync(ct);
        return new DangKyTaiQuayResponse(maPhieu, phieu.SoDon, phieu.TongTien, hoSo.MaTaiKhoan is null ? hoSo.MaLienKet : null);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<string> DangKyDichVuTaiQuayAsync(
        string coSo, HoSoBenhNhan hoSo, List<string> dsMaVaccine, Dictionary<string, decimal> gia, string? maKhungGio,
        CancellationToken ct)
    {
        var homNay = GioVietNam.Today;
        // Rule Engine: tuổi, mũi thứ mấy, khoảng cách với mũi trước – tính theo hôm nay
        var dsChiTiet = new List<ChiTietPhieuDangKy>();
        var lyDo = new List<string>();
        foreach (var ma in dsMaVaccine)
        {
            var kiemTra = await ruleEngine.KiemTraAsync(hoSo.MaHoSo, ma, homNay, ct);
            if (!kiemTra.DuocTiem) lyDo.AddRange(kiemTra.LyDo);
            dsChiTiet.Add(new ChiTietPhieuDangKy { MaVaccine = ma, MuiThu = kiemTra.MuiThu, DonGia = gia[ma], TrangThai = TrangThaiChiTiet.ChoTiem });
        }
        if (lyDo.Count > 0) throw new BadRequestException(string.Join(" ", lyDo));
        await db.KiemTraTrungPhieuDangMoAsync(hoSo.MaHoSo, await db.LayVaccineVaBenhAsync(dsMaVaccine, ct), ct);

        // Khách vãng lai cũng chiếm một chỗ trong khung giờ hôm nay (để cơ sở cân đối sức chứa)
        var bayGio = TimeOnly.FromDateTime(GioVietNam.Now);
        maKhungGio ??= await db.KhungGio
            .Where(k => k.MaCoSo == coSo && k.Ngay == homNay && k.GioKetThuc > bayGio && k.SoLuongDaDat < k.SoLuongToiDa)
            .OrderBy(k => k.GioBatDau).Select(k => k.MaKhungGio).FirstOrDefaultAsync(ct)
            ?? throw new ConflictException("Hôm nay cơ sở không còn khung giờ trống. Quản trị viên cần mở thêm khung giờ.");
        if (!await db.KhungGio.AnyAsync(k => k.MaKhungGio == maKhungGio && k.MaCoSo == coSo && k.Ngay == homNay, ct))
            throw new BadRequestException("Khung giờ phải là khung giờ hôm nay của cơ sở.");

        var thoiDiem = DateTime.UtcNow;
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = hoSo.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = coSo, MaKhungGio = maKhungGio,
            MaNguoiTiepNhan = currentUser.Id, TongTien = dsChiTiet.Sum(c => c.DonGia),
            TrangThai = TrangThaiPhieu.ChoKham, TrangThaiThanhToan = TrangThaiThanhToanPhieu.ChuaThanhToan,
            NgayTao = thoiDiem, NgayCapNhat = thoiDiem, DsChiTietPhieuDangKy = dsChiTiet,
        };

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var giuCho = await db.KhungGio
            .Where(k => k.MaKhungGio == maKhungGio && k.SoLuongDaDat < k.SoLuongToiDa)
            .ExecuteUpdateAsync(s => s.SetProperty(k => k.SoLuongDaDat, k => k.SoLuongDaDat + 1), ct);
        if (giuCho == 0) throw new ConflictException("Khung giờ đã đủ chỗ, vui lòng chọn khung giờ khác.");
        db.PhieuDangKy.Add(phieu);
        await db.SaveChangesAsync(ct);
        // Vaccine vừa đăng ký không còn nằm trong danh sách tiêm (giỏ) của hồ sơ
        await db.DanhSachDangKy.Where(x => x.MaHoSo == hoSo.MaHoSo && dsMaVaccine.Contains(x.MaVaccine)).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);
        return phieu.MaPhieu;
    }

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

    /// <summary>8 ký tự, bỏ các ký tự dễ nhầm (0/O, 1/I/L) để khách gõ lại không sai.</summary>
    private static string TaoMaLienKet()
    {
        const string kyTu = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        return string.Create(8, 0, (span, _) =>
        {
            for (var i = 0; i < span.Length; i++) span[i] = kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)];
        });
    }
}
