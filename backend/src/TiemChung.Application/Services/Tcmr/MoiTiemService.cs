using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.PhuongXa;
using TiemChung.Application.Dtos.Tcmr.Requests;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.ThongBaoNhacLich;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

public class MoiTiemService(
    IAppDbContext db, IDieuKienTcmrService dieuKien, IThongBaoService thongBaoService, ICurrentUser currentUser) : IMoiTiemService
{
    public async Task<XemTruocMoiTiemResponse> XemTruocAsync(string maDot, CancellationToken ct = default)
    {
        var dot = await TimDotDangMoAsync(maDot, ct);
        var phamVi = await PhamViAsync(dot.MaDot, ct);
        var ungVien = await TimUngVienAsync(dot, phamVi, ct);
        var seMoi = ungVien.Where(u => u.SeMoi).ToList();
        return new XemTruocMoiTiemResponse(
            seMoi.Where(u => u.Kenh == KenhMoiTiem.TaiKhoan).Select(u => u.MaTaiKhoan).Distinct().Count(),
            seMoi.Count(u => u.Kenh == KenhMoiTiem.LienHe),
            await DemChuaKhaiPhuongXaAsync(dot, phamVi, ct), phamVi, ungVien);
    }

    public async Task<KetQuaMoiTiemResponse> GuiAsync(string maDot, CancellationToken ct = default) =>
        await MoiAsync(await TimDotDangMoAsync(maDot, ct), tuDong: false, ct);

    public async Task<int> TuDongMoiAsync(int soNgayMoiTruoc, CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var denNgay = homNay.AddDays(soNgayMoiTruoc);
        var dsDot = await db.DotTiemChung.Include(d => d.CoSo).Include(d => d.DsDotTiemVaccine)
            .Where(d => TcmrConstants.TrangThaiDotMo.Contains(d.TrangThai) && d.NgayBatDau <= denNgay && d.NgayKetThuc >= homNay
                        && d.DsPhieuDangKy.Count(p => TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai)) < d.SoLuongToiDa)
            .OrderBy(d => d.NgayBatDau)
            .ToListAsync(ct);

        var tong = 0;
        foreach (var dot in dsDot) tong += (await MoiAsync(dot, tuDong: true, ct)).Tong;
        return tong;
    }

    public async Task<List<DotMoiTiemResponse>> LayDotAsync(CancellationToken ct = default)
    {
        var homNay = GioVietNam.Today;
        var q = db.DotTiemChung.Where(d => TcmrConstants.TrangThaiDotMo.Contains(d.TrangThai) && d.NgayKetThuc >= homNay);
        if (!LaQuanTri) q = q.Where(d => d.MaCoSo == currentUser.CoSoBatBuoc);
        return await q.OrderBy(d => d.NgayBatDau).ThenBy(d => d.TenDot)
            .Select(d => new DotMoiTiemResponse(
                d.MaDot, d.TenDot, d.MaCoSo, d.CoSo.TenCoSo, d.NgayBatDau, d.NgayKetThuc, d.TrangThai,
                d.DsPhieuDangKy.Count(p => TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai)), d.SoLuongToiDa,
                d.DsMoiTiem.Count(m => m.Kenh == KenhMoiTiem.TaiKhoan),
                d.DsMoiTiem.Count(m => m.Kenh == KenhMoiTiem.LienHe),
                d.DsMoiTiem.Count(m => m.Kenh == KenhMoiTiem.LienHe && m.TrangThai == TrangThaiMoiTiem.ChoLienHe),
                d.DsDotTiemPhuongXa.OrderBy(p => p.PhuongXa.TenPhuongXa)
                    .Select(p => new PhuongXaResponse(p.MaPhuongXa, p.PhuongXa.TenPhuongXa, p.PhuongXa.Loai)).ToList()))
            .ToListAsync(ct);
    }

    public async Task<List<LienHeMoiTiemResponse>> LayCanLienHeAsync(string maDot, CancellationToken ct = default)
    {
        var dot = await db.DotTiemChung.Include(d => d.CoSo).Include(d => d.DsDotTiemVaccine)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        KiemTraQuyenCoSo(dot.MaCoSo);

        var ds = await db.MoiTiem.Where(m => m.MaDot == maDot && m.Kenh == KenhMoiTiem.LienHe)
            .OrderBy(m => m.TrangThai == TrangThaiMoiTiem.ChoLienHe ? 0 : 1).ThenBy(m => m.HoSo.NgaySinh)
            .Select(m => new
            {
                m.MaMoiTiem, m.MaHoSo, m.HoSo.HoTen, m.HoSo.NgaySinh, m.HoSo.GioiTinh, m.HoSo.HoTenNguoiLienHe, m.HoSo.SdtNguoiLienHe,
                m.HoSo.DiaChi, TenPhuongXa = m.HoSo.PhuongXa != null ? m.HoSo.PhuongXa.TenPhuongXa : null,
                m.TrangThai, m.GhiChu, m.ThoiGian, NguoiCapNhat = m.NguoiThucHien != null ? m.NguoiThucHien.HoTen : null, m.TuDong,
                DaDangKy = m.HoSo.DsPhieuDangKy.Any(p => p.MaDot == maDot && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai)),
            })
            .ToListAsync(ct);

        var ngay = dot.NgayXet();
        var ketQua = new List<LienHeMoiTiemResponse>();
        foreach (var m in ds)
        {
            // Mũi cần tiêm tính lại tại thời điểm xem (trẻ có thể đã tiêm ở nơi khác sau khi được mời)
            var mui = await dieuKien.MuiCoTheTiemAsync(m.MaHoSo, dot, ct);
            ketQua.Add(new LienHeMoiTiemResponse(
                m.MaMoiTiem, m.MaHoSo, m.HoTen, m.NgaySinh, GioVietNam.TuoiThang(m.NgaySinh, ngay), m.GioiTinh,
                m.HoTenNguoiLienHe, m.SdtNguoiLienHe, m.DiaChi, m.TenPhuongXa, mui, m.TrangThai, m.GhiChu, m.ThoiGian,
                m.NguoiCapNhat, m.TuDong, m.DaDangKy));
        }
        return ketQua;
    }

    public async Task CapNhatLienHeAsync(string maMoiTiem, CapNhatLienHeMoiTiemRequest request, CancellationToken ct = default)
    {
        var moi = await db.MoiTiem.Include(m => m.Dot).FirstOrDefaultAsync(m => m.MaMoiTiem == maMoiTiem, ct)
                  ?? throw new NotFoundException("Không tìm thấy lời mời.");
        KiemTraQuyenCoSo(moi.Dot.MaCoSo);
        if (moi.Kenh != KenhMoiTiem.LienHe)
            throw new ConflictException("Lời mời đã gửi qua tài khoản, không cần ghi kết quả liên hệ.");
        if (!TrangThaiMoiTiem.KetQuaLienHe.Contains(request.TrangThai))
            throw BadRequestException.Truong("trangThai", "Kết quả liên hệ không hợp lệ.");

        moi.TrangThai = request.TrangThai;
        moi.GhiChu = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim();
        moi.MaNguoiThucHien = currentUser.Id;
        moi.ThoiGian = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    // ---------------- Hỗ trợ ----------------

    private bool LaQuanTri => currentUser.VaiTro == VaiTros.QuanTriVien;

    /// <summary>Lễ tân chỉ làm việc với đợt do cơ sở mình tổ chức; quản trị viên xem được mọi đợt.</summary>
    private void KiemTraQuyenCoSo(string maCoSo)
    {
        if (!LaQuanTri && currentUser.CoSoBatBuoc != maCoSo)
            throw new ForbiddenException("Đợt tiêm thuộc cơ sở khác.");
    }

    private async Task<DotTiemChung> TimDotDangMoAsync(string maDot, CancellationToken ct)
    {
        var dot = await db.DotTiemChung.Include(d => d.CoSo).Include(d => d.DsDotTiemVaccine)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        KiemTraQuyenCoSo(dot.MaCoSo);
        if (!dot.DangNhanDangKy()) throw new ConflictException("Chỉ mời tiêm cho đợt sắp diễn ra hoặc đang diễn ra.");
        return dot;
    }

    private Task<List<PhuongXaResponse>> PhamViAsync(string maDot, CancellationToken ct) =>
        db.DotTiemPhuongXa.Where(p => p.MaDot == maDot).OrderBy(p => p.PhuongXa.TenPhuongXa)
            .Select(p => new PhuongXaResponse(p.MaPhuongXa, p.PhuongXa.TenPhuongXa, p.PhuongXa.Loai))
            .ToListAsync(ct);

    /// <summary>Ghi lời mời cho mọi hồ sơ chưa mời / chưa đăng ký, rồi gửi thông báo (1 thông báo/tài khoản, gộp các hồ sơ).</summary>
    private async Task<KetQuaMoiTiemResponse> MoiAsync(DotTiemChung dot, bool tuDong, CancellationToken ct)
    {
        var moi = (await TimUngVienAsync(dot, await PhamViAsync(dot.MaDot, ct), ct)).Where(u => u.SeMoi).ToList();
        if (moi.Count == 0) return new KetQuaMoiTiemResponse(0, 0);

        var bayGio = DateTime.UtcNow;
        db.MoiTiem.AddRange(moi.Select(u => new MoiTiem
        {
            MaDot = dot.MaDot, MaHoSo = u.MaHoSo, Kenh = u.Kenh,
            TrangThai = u.Kenh == KenhMoiTiem.TaiKhoan ? TrangThaiMoiTiem.DaGui : TrangThaiMoiTiem.ChoLienHe,
            TuDong = tuDong, MaNguoiThucHien = tuDong ? null : currentUser.Id, ThoiGian = bayGio,
        }));
        await db.SaveChangesAsync(ct);

        var thongBao = moi.Where(u => u.Kenh == KenhMoiTiem.TaiKhoan).GroupBy(u => u.MaTaiKhoan!)
            .Select(g => new TaoThongBaoRequest(
                g.Key, $"Mời tiêm chủng mở rộng {dot.NgayBatDau:dd/MM/yyyy}", NoiDungMoi(dot, g.First().ChuTaiKhoan, g),
                LoaiThongBao.MoiTiemTcmr, MaDot: dot.MaDot))
            .ToList();
        if (thongBao.Count > 0) await thongBaoService.TaoNhieuAsync(thongBao, ct);
        return new KetQuaMoiTiemResponse(thongBao.Count, moi.Count(u => u.Kenh == KenhMoiTiem.LienHe));
    }

    /// <summary>
    /// Đối tượng mời: hồ sơ thuộc phạm vi địa bàn (phạm vi trống = toàn thành phố), trong độ tuổi của đợt,
    /// có ít nhất 1 mũi đến hạn/quá hạn với vắc xin của đợt. Hồ sơ có tài khoản phải là tài khoản người dân đang hoạt động;
    /// hồ sơ chưa có tài khoản phải có SĐT người liên hệ.
    /// </summary>
    private async Task<List<UngVienMoiTiemResponse>> TimUngVienAsync(DotTiemChung dot, List<PhuongXaResponse> phamVi, CancellationToken ct)
    {
        var ngay = dot.NgayXet();
        var maPhamVi = phamVi.Select(p => p.MaPhuongXa).ToList();
        var q = LocDoTuoi(db.HoSoBenhNhan, dot, ngay)
            .Where(h => h.TaiKhoan != null
                ? h.TaiKhoan.TrangThai == TrangThaiTaiKhoan.HoatDong && h.TaiKhoan.VaiTro.TenVaiTro == VaiTros.NguoiDan
                : h.SdtNguoiLienHe != null);
        if (maPhamVi.Count > 0) q = q.Where(h => h.MaPhuongXa != null && maPhamVi.Contains(h.MaPhuongXa));

        var hoSo = await q.OrderBy(h => h.NgaySinh)
            .Select(h => new
            {
                h.MaHoSo, h.HoTen, h.NgaySinh, h.MaTaiKhoan,
                ChuTaiKhoan = h.TaiKhoan != null ? h.TaiKhoan.HoTen : h.HoTenNguoiLienHe ?? h.HoTen,
                SoDienThoai = h.TaiKhoan != null ? h.TaiKhoan.SoDienThoai : h.SdtNguoiLienHe!,
                TenPhuongXa = h.PhuongXa != null ? h.PhuongXa.TenPhuongXa : null,
            })
            .ToListAsync(ct);

        var daMoi = (await db.MoiTiem.Where(m => m.MaDot == dot.MaDot).Select(m => m.MaHoSo).ToListAsync(ct)).ToHashSet();
        var daDangKy = (await db.PhieuDangKy.Where(p => p.MaDot == dot.MaDot && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai))
            .Select(p => p.MaHoSo).ToListAsync(ct)).ToHashSet();

        var ketQua = new List<UngVienMoiTiemResponse>();
        foreach (var h in hoSo.Where(h => dot.TrongDoTuoi(h.NgaySinh)))
        {
            var mui = await dieuKien.MuiCoTheTiemAsync(h.MaHoSo, dot, ct);
            if (mui.Count == 0) continue;
            ketQua.Add(new UngVienMoiTiemResponse(
                h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, ngay),
                h.MaTaiKhoan is null ? KenhMoiTiem.LienHe : KenhMoiTiem.TaiKhoan, h.MaTaiKhoan, h.ChuTaiKhoan, h.SoDienThoai,
                h.TenPhuongXa, mui, daMoi.Contains(h.MaHoSo), daDangKy.Contains(h.MaHoSo)));
        }
        return ketQua;
    }

    /// <summary>Hồ sơ trong độ tuổi của đợt nhưng chưa khai phường/xã – chỉ tính khi đợt có phạm vi địa bàn.</summary>
    private async Task<int> DemChuaKhaiPhuongXaAsync(DotTiemChung dot, List<PhuongXaResponse> phamVi, CancellationToken ct)
    {
        if (phamVi.Count == 0) return 0;
        var ngaySinh = await LocDoTuoi(db.HoSoBenhNhan, dot, dot.NgayXet()).Where(h => h.MaPhuongXa == null)
            .Select(h => h.NgaySinh).ToListAsync(ct);
        return ngaySinh.Count(dot.TrongDoTuoi);
    }

    /// <summary>Lọc thô theo ngày sinh (nới 1–2 tháng mỗi đầu); tuổi chính xác kiểm tra bằng TrongDoTuoi.</summary>
    private static IQueryable<HoSoBenhNhan> LocDoTuoi(IQueryable<HoSoBenhNhan> q, DotTiemChung dot, DateOnly ngay)
    {
        if (dot.DoTuoiTuThang is { } tu)
        {
            var sinhMuonNhat = ngay.AddMonths(1 - tu);
            q = q.Where(h => h.NgaySinh <= sinhMuonNhat);
        }
        if (dot.DoTuoiDenThang is { } den)
        {
            var sinhSomNhat = ngay.AddMonths(-den - 2);
            q = q.Where(h => h.NgaySinh >= sinhSomNhat);
        }
        return q;
    }

    private static string NoiDungMoi(DotTiemChung dot, string chuTaiKhoan, IEnumerable<UngVienMoiTiemResponse> hoSo)
    {
        var danhSach = string.Join("; ", hoSo.Select(h =>
            $"{h.HoTen} ({string.Join(", ", h.Mui.Select(m => $"{m.TenVaccine} mũi {m.MuiThu}"))})"));
        return $"Kính gửi {chuTaiKhoan}: {danhSach} đã đến lịch tiêm chủng mở rộng miễn phí. "
               + $"Đợt \"{dot.TenDot}\" diễn ra {dot.MoTaLich()}. "
               + "Vui lòng đăng ký tham gia tại mục Tiêm chủng mở rộng và mang theo sổ tiêm chủng khi đến tiêm.";
    }
}
