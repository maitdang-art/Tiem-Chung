using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Services.DatLich;
using TiemChung.Application.Services.HoSo;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

public class DangKyTcmrService(IAppDbContext db, ICurrentUser currentUser, IHoSoService hoSoService, IDieuKienTcmrService dieuKien)
    : IDangKyTcmrService
{
    public Task<List<DotTiemResponse>> LayDotDangMoAsync(CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        return db.DotTiemChung
            .Where(d => TcmrConstants.TrangThaiDotMo.Contains(d.TrangThai) && d.NgayKetThuc >= homNay)
            .OrderBy(d => d.NgayBatDau).ThenBy(d => d.GioBatDau)
            .Select(DotTiemQuyTac.ToResponse)
            .ToListAsync(ct);
    }

    public async Task<List<HoSoTrongDotResponse>> LayHoSoTrongDotAsync(string maDot, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var dot = await TimDotDangMoAsync(maDot, ct);
        var hoSo = await db.HoSoBenhNhan.Where(h => h.MaTaiKhoan == ma)
            .OrderBy(h => h.QuanHe != QuanHe.BanThan).ThenBy(h => h.NgaySinh)
            .ToListAsync(ct);
        var phieu = await db.PhieuDangKy
            .Where(p => p.MaDot == maDot && p.MaTaiKhoan == ma && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai))
            .Select(p => new
            {
                p.MaHoSo, p.MaPhieu, p.SoDon, p.TrangThai, p.NgayTao,
                Mui = p.DsChiTietPhieuDangKy.OrderBy(c => c.Vaccine.TenVaccine)
                    .Select(c => new MuiDangKyResponse(c.MaVaccine, c.Vaccine.TenVaccine, c.MuiThu, c.TrangThai)).ToList(),
            })
            .ToListAsync(ct);
        var duocHuy = GioVietNam.Today < dot.NgayBatDau;

        var ketQua = new List<HoSoTrongDotResponse>();
        foreach (var h in hoSo)
        {
            var p = phieu.FirstOrDefault(x => x.MaHoSo == h.MaHoSo);
            var daDangKy = p is null ? null : new PhieuTrongDotResponse(
                p.MaPhieu, p.SoDon, p.TrangThai, p.NgayTao, duocHuy && TcmrConstants.TrangThaiPhieuDuocHuy.Contains(p.TrangThai), p.Mui);
            var trongDoTuoi = dot.TrongDoTuoi(h.NgaySinh);
            List<MuiCoTheTiemResponse> mui = trongDoTuoi && daDangKy is null ? await dieuKien.MuiCoTheTiemAsync(h.MaHoSo, dot, ct) : [];
            var lyDo = daDangKy is not null ? null
                : !trongDoTuoi ? $"Ngoài độ tuổi của đợt ({dot.MoTaDoTuoi()})."
                : mui.Count == 0 ? "Không có mũi tiêm chủng mở rộng nào đến hạn trong đợt này."
                : null;
            ketQua.Add(new HoSoTrongDotResponse(
                h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, dot.NgayXet()), h.QuanHe, mui, daDangKy, lyDo));
        }
        return ketQua;
    }

    public async Task<KetQuaDangKyTcmrResponse> DangKyAsync(string maDot, DangKyDotRequest request, CancellationToken ct = default)
    {
        await hoSoService.KiemTraQuyenAsync(request.MaHoSo, ct);
        return await TaoPhieuAsync(maDot, request.MaHoSo, request.MaVaccine, null, ct);
    }

    public async Task<KetQuaDangKyTcmrResponse> TaoPhieuAsync(
        string maDot, string maHoSo, List<string> dsMaVaccine, string? maNguoiTiepNhan, CancellationToken ct = default)
    {
        var hoSo = await db.HoSoBenhNhan.FirstOrDefaultAsync(h => h.MaHoSo == maHoSo, ct)
                   ?? throw new NotFoundException("Không tìm thấy hồ sơ người tiêm.");
        var taiQuay = maNguoiTiepNhan is not null;

        await using var giaoDich = await db.Database.BeginTransactionAsync(ct);
        await KhoaDotAsync(maDot, ct);
        var dot = await TimDotDangMoAsync(maDot, ct);

        if (!dot.TrongDoTuoi(hoSo.NgaySinh))
            throw new BadRequestException($"{hoSo.HoTen} không thuộc độ tuổi của đợt tiêm ({dot.MoTaDoTuoi()}).");
        if (await db.PhieuDangKy.AnyAsync(
                p => p.MaDot == maDot && p.MaHoSo == hoSo.MaHoSo && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai), ct))
            throw new ConflictException($"{hoSo.HoTen} đã đăng ký đợt tiêm này.");
        if (await db.PhieuDangKy.CountAsync(p => p.MaDot == maDot && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai), ct)
            >= dot.SoLuongToiDa)
            throw new ConflictException("Đợt tiêm đã đủ số lượng đăng ký.");

        if (taiQuay && (GioVietNam.Today < dot.NgayBatDau || GioVietNam.Today > dot.NgayKetThuc))
            throw new ConflictException("Hôm nay không nằm trong thời gian của đợt tiêm.");

        var mui = await ChonMuiAsync(dot, hoSo, dsMaVaccine.Distinct().ToList(), ct);
        // Không trùng với phiếu khác đang chờ tiêm (dịch vụ hoặc đợt khác) cùng vaccine / cùng bệnh
        await db.KiemTraTrungPhieuDangMoAsync(hoSo.MaHoSo, await db.LayVaccineVaBenhAsync(mui.Select(m => m.MaVaccine), ct), ct);
        var phieu = new PhieuDangKy
        {
            MaTaiKhoan = hoSo.MaTaiKhoan, MaHoSo = hoSo.MaHoSo, MaCoSo = dot.MaCoSo, MaDot = dot.MaDot,
            TongTien = 0, MaNguoiTiepNhan = maNguoiTiepNhan,
            TrangThai = taiQuay ? TrangThaiPhieu.ChoKham : TrangThaiPhieu.DaDatLich,
            TrangThaiThanhToan = TrangThaiThanhToanPhieu.MienPhi,
            NgayTao = DateTime.UtcNow, NgayCapNhat = DateTime.UtcNow,
        };
        foreach (var m in mui)
            phieu.DsChiTietPhieuDangKy.Add(new ChiTietPhieuDangKy
            {
                MaVaccine = m.MaVaccine, MuiThu = m.MuiThu, DonGia = 0, TrangThai = TrangThaiChiTiet.ChoTiem,
            });
        db.PhieuDangKy.Add(phieu);
        await db.SaveChangesAsync(ct);
        await giaoDich.CommitAsync(ct);
        return new KetQuaDangKyTcmrResponse(phieu.MaPhieu, phieu.SoDon);
    }

    public async Task HuyAsync(string maPhieu, HuyDangKyRequest request, CancellationToken ct = default)
    {
        var ma = currentUser.Id;
        var phieu = await db.PhieuDangKy.Include(p => p.Dot).Include(p => p.DsChiTietPhieuDangKy)
                        .FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaTaiKhoan == ma && p.MaDot != null, ct)
                    ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký tiêm chủng mở rộng.");
        if (!TcmrConstants.TrangThaiPhieuDuocHuy.Contains(phieu.TrangThai))
            throw new ConflictException("Phiếu đã được tiếp nhận hoặc đã hủy nên không thể hủy.");
        if (GioVietNam.Today >= phieu.Dot!.NgayBatDau)
            throw new ConflictException("Chỉ hủy được đăng ký trước ngày diễn ra đợt tiêm.");

        phieu.TrangThai = TrangThaiPhieu.DaHuy;
        phieu.LyDo = string.IsNullOrWhiteSpace(request.LyDo) ? "Người dân hủy đăng ký." : request.LyDo.Trim();
        phieu.NgayCapNhat = DateTime.UtcNow;
        foreach (var c in phieu.DsChiTietPhieuDangKy) c.TrangThai = TrangThaiChiTiet.DaHuy;
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<DotTiemChung> TimDotDangMoAsync(string maDot, CancellationToken ct)
    {
        var dot = await db.DotTiemChung.Include(d => d.DsDotTiemVaccine).ThenInclude(v => v.Vaccine)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        if (!dot.DangNhanDangKy()) throw new ConflictException("Đợt tiêm không còn nhận đăng ký.");
        return dot;
    }

    /// <summary>
    /// Khóa dòng đợt tới hết giao dịch (UPDATE giữ khóa dòng) để hai người đăng ký cùng lúc
    /// không vượt số lượng tối đa của đợt hoặc số liều được cấp.
    /// </summary>
    private Task KhoaDotAsync(string maDot, CancellationToken ct) =>
        db.DotTiemChung.Where(d => d.MaDot == maDot)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.SoLuongToiDa, d => d.SoLuongToiDa), ct);

    /// <summary>Mỗi vắc xin chọn phải có trong đợt, còn liều và đang đến hạn với hồ sơ theo Rule Engine.</summary>
    private async Task<List<MuiCoTheTiemResponse>> ChonMuiAsync(
        DotTiemChung dot, HoSoBenhNhan hoSo, List<string> maVaccine, CancellationToken ct)
    {
        var coTheTiem = await dieuKien.MuiCoTheTiemAsync(hoSo.MaHoSo, dot, ct);
        var daDung = await db.DemLieuDaDangKyAsync(dot.MaDot, ct);
        var ketQua = new List<MuiCoTheTiemResponse>();
        foreach (var ma in maVaccine)
        {
            var trongDot = dot.DsDotTiemVaccine.FirstOrDefault(v => v.MaVaccine == ma)
                           ?? throw new BadRequestException("Vắc xin đã chọn không có trong đợt tiêm.");
            var mui = coTheTiem.FirstOrDefault(m => m.MaVaccine == ma)
                      ?? throw new BadRequestException($"{trongDot.Vaccine.TenVaccine} chưa đến hạn tiêm với {hoSo.HoTen}.");
            if (daDung.GetValueOrDefault(ma) >= trongDot.SoLuongCap)
                throw new ConflictException($"{trongDot.Vaccine.TenVaccine} trong đợt đã hết số liều được cấp.");
            ketQua.Add(mui);
        }
        return ketQua;
    }
}
