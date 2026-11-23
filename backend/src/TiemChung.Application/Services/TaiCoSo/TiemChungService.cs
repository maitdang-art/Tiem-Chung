using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Requests;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.LichTiem;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TaiCoSo;

public class TiemChungService(
    IAppDbContext db, ICurrentUser currentUser, ILichTiemRuleEngine ruleEngine, IThongBaoService thongBaoService) : ITiemChungService
{
    public Task<List<PhieuTaiCoSoResponse>> HangChoAsync(string? tuKhoa, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        return db.PhieuDangKy
            .Where(p => p.MaCoSo == coSo && p.TrangThai == TrangThaiPhieu.ChoTiem
                        && p.DsChiTietPhieuDangKy.Any(c => c.TrangThai == TrangThaiChiTiet.DuocChiDinh))
            .LocTuKhoa(tuKhoa)
            .OrderBy(p => p.NgayCapNhat)
            .Select(PhieuTaiCoSo.ToResponse(db))
            .ToListAsync(ct);
    }

    public async Task<PhieuTiemResponse> LayAsync(string maPhieu, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var phieu = await db.PhieuDangKy.Where(p => p.MaPhieu == maPhieu && p.MaCoSo == coSo)
                        .Select(PhieuTaiCoSo.ToResponse(db)).FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký tại cơ sở của bạn.");
        var hoSo = await db.HoSoBenhNhan.Where(h => h.MaHoSo == phieu.MaHoSo)
            .Select(h => new { h.TienSuBenh, h.DiUng }).FirstAsync(ct);
        var kham = await db.KhamSangLoc.Where(k => k.MaPhieu == maPhieu)
            .OrderByDescending(k => k.ThoiGianKham)
            .Select(k => new KhamSangLocTomTatResponse(
                k.BacSi.HoTen, k.CanNang, k.NhietDo, k.HuyetAp, k.NhipTim, k.KetQuaKham, k.KetLuan, k.ThoiGianKham))
            .FirstOrDefaultAsync(ct);

        var laDichVu = phieu.LoaiPhieu == LoaiChuongTrinh.DichVu;
        var choTiem = phieu.ChiTiet.Where(c => c.TrangThai == TrangThaiChiTiet.DuocChiDinh).ToList();
        var maVaccine = choTiem.Select(c => c.MaVaccine).Distinct().ToList();
        var thongTinVaccine = await db.Vaccine.Where(v => maVaccine.Contains(v.MaVaccine))
            .ToDictionaryAsync(v => v.MaVaccine, v => new { v.DuongDung, v.LieuLuong }, ct);
        var lo = await LoDungDuoc(coSo, laDichVu)
            .Where(l => maVaccine.Contains(l.MaVaccine))
            .Select(l => new { l.MaVaccine, Lo = new LoVaccineResponse(l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon, l.NguonCap) })
            .ToListAsync(ct);

        return new PhieuTiemResponse(
            phieu, hoSo.TienSuBenh, hoSo.DiUng, kham,
            DuocTiem: !laDichVu || phieu.TrangThaiThanhToan == TrangThaiThanhToanPhieu.DaThanhToan,
            choTiem.Select(c => new LoChoMuiResponse(
                    c.MaChiTiet, lo.Where(x => x.MaVaccine == c.MaVaccine).Select(x => x.Lo).ToList(),
                    thongTinVaccine[c.MaVaccine].DuongDung, thongTinVaccine[c.MaVaccine].LieuLuong))
                .ToList());
    }

    public async Task<string> TiemAsync(string maChiTiet, TiemMuiRequest request, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var chiTiet = await TimChiTietAsync(maChiTiet, coSo, ct);
        var phieu = chiTiet.Phieu;
        if (phieu.LaDichVu() && phieu.TrangThaiThanhToan != TrangThaiThanhToanPhieu.DaThanhToan)
            throw new ConflictException("Phiếu dịch vụ chưa thanh toán. Đề nghị người tiêm thanh toán tại quầy thu ngân trước khi tiêm.");
        if (!ViTriTiem.KhopDuongDung(request.ViTriTiem, chiTiet.Vaccine.DuongDung))
            throw new BadRequestException(chiTiet.Vaccine.DuongDung == DuongDung.Uong
                ? $"{chiTiet.Vaccine.TenVaccine} là vaccine uống – chọn vị trí \"Uống\"."
                : $"{chiTiet.Vaccine.TenVaccine} là vaccine tiêm – không chọn vị trí \"Uống\".");

        var loPhuHop = LoDungDuoc(coSo, phieu.LaDichVu()).Where(l => l.MaVaccine == chiTiet.MaVaccine);
        var lo = request.MaLo is { } maLo
            ? await loPhuHop.FirstOrDefaultAsync(l => l.MaLo == maLo, ct)
              ?? throw new ConflictException("Lô đã chọn không dùng được: hết hàng, hết hạn hoặc không đúng vaccine/nguồn cấp.")
            : await loPhuHop.FirstOrDefaultAsync(ct)
              ?? throw new ConflictException($"Cơ sở đã hết {chiTiet.Vaccine.TenVaccine} còn hạn sử dụng.");

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // Trừ tồn kho nguyên tử: hai điều dưỡng cùng lấy liều cuối thì chỉ một người thành công
        var daTru = await db.LoVaccine.Where(l => l.MaLo == lo.MaLo && l.SoLuongTon > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(l => l.SoLuongTon, l => l.SoLuongTon - 1), ct);
        if (daTru == 0) throw new ConflictException($"Lô {lo.SoLo} vừa hết hàng, vui lòng chọn lô khác.");

        var bayGio = DateTime.UtcNow;
        var lichSu = new LichSuTiem
        {
            MaHoSo = phieu.MaHoSo, MaChiTiet = chiTiet.MaChiTiet, MaVaccine = chiTiet.MaVaccine, MaLo = lo.MaLo,
            MaDieuDuong = currentUser.Id, MaCoSo = coSo, MuiThu = chiTiet.MuiThu, NgayTiem = bayGio, ViTriTiem = request.ViTriTiem,
            NgayHenMuiTiep = await ruleEngine.TinhNgayHenMuiTiepAsync(
                chiTiet.MaVaccine, chiTiet.MuiThu, GioVietNam.Today, phieu.HoSo.NgaySinh, ct),
            TrangThai = TrangThaiLichSu.DaTiem,
        };
        var theoDoi = new TheoDoiSauTiem
        {
            LichSu = lichSu, MaNguoiTheoDoi = currentUser.Id, ThoiGianBatDau = bayGio, CoPhanUng = false,
            KetLuan = KetLuanTheoDoi.DangTheoDoi,
        };
        db.LichSuTiem.Add(lichSu);
        db.TheoDoiSauTiem.Add(theoDoi);
        chiTiet.TrangThai = TrangThaiChiTiet.DaTiem;
        phieu.NgayCapNhat = bayGio;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return theoDoi.MaTheoDoi;
    }

    public async Task HuyMuiAsync(string maChiTiet, CancellationToken ct = default)
    {
        var chiTiet = await TimChiTietAsync(maChiTiet, currentUser.CoSoBatBuoc, ct);
        chiTiet.TrangThai = TrangThaiChiTiet.DaHuy;
        chiTiet.Phieu.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await HoanThanhNeuXongAsync(chiTiet.MaPhieu, ct);
    }

    public Task<List<TheoDoiResponse>> DangTheoDoiAsync(CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        return db.TheoDoiSauTiem.Where(t => t.ThoiGianKetThuc == null && t.LichSu.MaCoSo == coSo)
            .OrderBy(t => t.ThoiGianBatDau)
            .Select(t => new TheoDoiResponse(
                t.MaTheoDoi, t.MaLichSu, t.LichSu.ChiTiet.MaPhieu, t.LichSu.ChiTiet.Phieu.SoDon, t.LichSu.HoSo.HoTen,
                t.LichSu.HoSo.NgaySinh, t.LichSu.Vaccine.TenVaccine, t.LichSu.MuiThu, t.LichSu.Lo != null ? t.LichSu.Lo.SoLo : null,
                t.LichSu.ViTriTiem, t.ThoiGianBatDau, t.ThoiGianBatDau.AddMinutes(QuyTrinhTaiCoSo.SoPhutTheoDoiToiThieu),
                t.NguoiTheoDoi.HoTen))
            .ToListAsync(ct);
    }

    public async Task KetThucTheoDoiAsync(string maTheoDoi, KetThucTheoDoiRequest request, CancellationToken ct = default)
    {
        var coSo = currentUser.CoSoBatBuoc;
        var theoDoi = await db.TheoDoiSauTiem.Include(t => t.LichSu).ThenInclude(l => l.ChiTiet)
                          .FirstOrDefaultAsync(t => t.MaTheoDoi == maTheoDoi && t.LichSu.MaCoSo == coSo, ct)
                      ?? throw new NotFoundException("Không tìm thấy lượt theo dõi sau tiêm tại cơ sở của bạn.");
        if (theoDoi.ThoiGianKetThuc != null) throw new ConflictException("Lượt theo dõi này đã kết thúc.");
        KiemTraPhanUng(request);

        var bayGio = DateTime.UtcNow;
        var conLai = theoDoi.ThoiGianBatDau.AddMinutes(QuyTrinhTaiCoSo.SoPhutTheoDoiToiThieu) - bayGio;
        var phanUngNang = request.CoPhanUng && request.MucDo == MucDoPhanUng.Nang;
        if (conLai > TimeSpan.Zero && !phanUngNang)
            throw new ConflictException(
                $"Cần theo dõi đủ {QuyTrinhTaiCoSo.SoPhutTheoDoiToiThieu} phút sau tiêm (còn {Math.Ceiling(conLai.TotalMinutes)} phút). "
                + "Chỉ kết thúc sớm khi ghi nhận phản ứng nặng để chuyển xử trí.");

        theoDoi.ThoiGianKetThuc = bayGio;
        theoDoi.CoPhanUng = request.CoPhanUng;
        theoDoi.MucDo = request.CoPhanUng ? request.MucDo : null;
        theoDoi.MoTaPhanUng = request.CoPhanUng ? request.MoTaPhanUng?.Trim() : null;
        theoDoi.XuLy = string.IsNullOrWhiteSpace(request.XuLy) ? null : request.XuLy.Trim();
        theoDoi.KetLuan = request.KetLuan;
        theoDoi.LichSu.TrangThai = TrangThaiLichSu.HoanTat;
        await db.SaveChangesAsync(ct);
        await HoanThanhNeuXongAsync(theoDoi.LichSu.ChiTiet.MaPhieu, ct);
    }

    // ---------------- Hỗ trợ ----------------

    /// <summary>Lô còn hàng, còn hạn tại cơ sở, đúng nguồn (TCMR dùng vaccine nhà nước cấp, dịch vụ dùng vaccine mua) – hết hạn trước dùng trước.</summary>
    private IQueryable<LoVaccine> LoDungDuoc(string coSo, bool laDichVu)
    {
        var nguon = laDichVu ? NguonCap.Mua : NguonCap.NhaNuocCap;
        var homNay = GioVietNam.Today;
        return db.LoVaccine.AsNoTracking()
            .Where(l => l.MaCoSo == coSo && l.NguonCap == nguon && l.SoLuongTon > 0 && l.HanSuDung >= homNay)
            .OrderBy(l => l.HanSuDung).ThenBy(l => l.NgayNhap);
    }

    /// <summary>Mũi đã được bác sĩ chỉ định, đang chờ tiêm, thuộc cơ sở của điều dưỡng.</summary>
    private async Task<ChiTietPhieuDangKy> TimChiTietAsync(string maChiTiet, string coSo, CancellationToken ct)
    {
        var chiTiet = await db.ChiTietPhieuDangKy
                          .Include(c => c.Vaccine).Include(c => c.Phieu).ThenInclude(p => p.HoSo)
                          .FirstOrDefaultAsync(c => c.MaChiTiet == maChiTiet && c.Phieu.MaCoSo == coSo, ct)
                      ?? throw new NotFoundException("Không tìm thấy mũi tiêm tại cơ sở của bạn.");
        if (chiTiet.Phieu.TrangThai != TrangThaiPhieu.ChoTiem)
            throw new ConflictException("Phiếu chưa được khám sàng lọc hoặc đã hoàn thành.");
        if (chiTiet.TrangThai != TrangThaiChiTiet.DuocChiDinh)
            throw new ConflictException("Mũi này không được chỉ định tiêm hoặc đã được xử lý.");
        return chiTiet;
    }

    private static void KiemTraPhanUng(KetThucTheoDoiRequest r)
    {
        if (!r.CoPhanUng) return;
        if (string.IsNullOrWhiteSpace(r.MucDo) || string.IsNullOrWhiteSpace(r.MoTaPhanUng))
            throw new BadRequestException("Có phản ứng sau tiêm thì cần chọn mức độ và mô tả phản ứng.");
        if (r.MucDo == MucDoPhanUng.Nang && string.IsNullOrWhiteSpace(r.XuLy))
            throw new BadRequestException("Phản ứng nặng cần ghi rõ cách xử trí.",
                new Dictionary<string, string[]> { ["xuLy"] = ["Ghi cách xử trí phản ứng nặng."] });
    }

    /// <summary>
    /// Mọi mũi đã có kết cục và mọi mũi đã tiêm đã theo dõi xong → phiếu HOAN_THANH,
    /// ghi nhận hoàn tiền phần không tiêm, gửi dặn dò sau tiêm cho người đặt.
    /// </summary>
    private async Task HoanThanhNeuXongAsync(string maPhieu, CancellationToken ct)
    {
        var phieu = await db.PhieuDangKy
            .Include(p => p.HoSo).Include(p => p.CoSo).Include(p => p.DsThanhToan).Include(p => p.DsChiTietPhieuDangKy)
            .FirstAsync(p => p.MaPhieu == maPhieu, ct);
        if (phieu.TrangThai != TrangThaiPhieu.ChoTiem
            || phieu.DsChiTietPhieuDangKy.Any(c => !QuyTrinhTaiCoSo.ChiTietDaXong.Contains(c.TrangThai)))
            return;

        var maChiTiet = phieu.DsChiTietPhieuDangKy.Select(c => c.MaChiTiet).ToList();
        var daTiem = await db.LichSuTiem.Where(l => maChiTiet.Contains(l.MaChiTiet))
            .OrderBy(l => l.Vaccine.TenVaccine)
            .Select(l => new { l.TrangThai, l.Vaccine.TenVaccine, l.MuiThu, l.NgayHenMuiTiep })
            .ToListAsync(ct);
        if (daTiem.Any(l => l.TrangThai == TrangThaiLichSu.DaTiem)) return; // còn người đang theo dõi

        phieu.TrangThai = TrangThaiPhieu.HoanThanh;
        phieu.NgayCapNhat = DateTime.UtcNow;
        var soTienHoan = PhieuTaiCoSo.HoanTienPhanChuaTiem(phieu);
        await db.SaveChangesAsync(ct);

        var noiDung = daTiem.Count == 0
            ? $"Phiếu {phieu.SoDon} của {phieu.HoSo.HoTen} đã kết thúc, không có mũi nào được tiêm."
            : $"{phieu.HoSo.HoTen} đã tiêm {string.Join(", ", daTiem.Select(l => $"{l.TenVaccine} (mũi {l.MuiThu})"))} "
              + $"tại {phieu.CoSo.TenCoSo}. Tiếp tục theo dõi tại nhà ít nhất 24 giờ: đo nhiệt độ, quan sát vết tiêm, "
              + "tinh thần, ăn ngủ. Đưa ngay đến cơ sở y tế gần nhất nếu sốt cao từ 39 °C, co giật, khó thở, tím tái, "
              + "li bì, phát ban toàn thân hoặc quấy khóc kéo dài." + LichHen(daTiem.Select(l => (l.TenVaccine, l.MuiThu, l.NgayHenMuiTiep)));
        await thongBaoService.TaoAsync(new TaoThongBaoRequest(
            phieu.MaTaiKhoan, daTiem.Count == 0 ? "Phiếu tiêm đã kết thúc" : "Dặn dò sau tiêm",
            noiDung + PhieuTaiCoSo.CauHoanTien(soTienHoan),
            daTiem.Count == 0 ? LoaiThongBao.HeThong : LoaiThongBao.DanDoSauTiem, phieu.MaPhieu), ct);
    }

    private static string LichHen(IEnumerable<(string TenVaccine, int MuiThu, DateOnly? NgayHen)> muiDaTiem)
    {
        var hen = muiDaTiem.Where(m => m.NgayHen != null)
            .Select(m => $"{m.TenVaccine} mũi {m.MuiThu + 1} ngày {m.NgayHen:dd/MM/yyyy}")
            .ToList();
        return hen.Count == 0 ? "" : $" Lịch hẹn mũi tiếp theo: {string.Join("; ", hen)}.";
    }
}
