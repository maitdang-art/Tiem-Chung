using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Application.Dtos.ThongBao;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services;

public class MoiTiemService(IAppDbContext db, IDieuKienTcmrService dieuKien, IThongBaoService thongBaoService) : IMoiTiemService
{
    public async Task<XemTruocMoiTiemResponse> XemTruocAsync(string maDot, CancellationToken ct = default)
    {
        var ungVien = await TimUngVienAsync(await TimDotAsync(maDot, ct), ct);
        var soTaiKhoan = ungVien.Where(u => u.SeMoi).Select(u => u.MaTaiKhoan).Distinct().Count();
        return new XemTruocMoiTiemResponse(soTaiKhoan, ungVien);
    }

    public async Task<int> GuiAsync(string maDot, CancellationToken ct = default)
    {
        var dot = await TimDotAsync(maDot, ct);
        var moi = (await TimUngVienAsync(dot, ct)).Where(u => u.SeMoi).GroupBy(u => u.MaTaiKhoan)
            .Select(g => new TaoThongBaoRequest(
                g.Key, $"Mời tiêm chủng mở rộng {dot.NgayBatDau:dd/MM/yyyy}", NoiDungMoi(dot, g.First().ChuTaiKhoan, g),
                LoaiThongBao.MoiTiemTcmr, MaDot: dot.MaDot))
            .ToList();
        if (moi.Count > 0) await thongBaoService.TaoNhieuAsync(moi, ct);
        return moi.Count;
    }

    // ---------------- Hỗ trợ ----------------

    private async Task<DotTiemChung> TimDotAsync(string maDot, CancellationToken ct)
    {
        var dot = await db.DotTiemChung.Include(d => d.CoSo).Include(d => d.DsDotTiemVaccine)
                      .FirstOrDefaultAsync(d => d.MaDot == maDot, ct)
                  ?? throw new NotFoundException("Không tìm thấy đợt tiêm.");
        if (!dot.DangNhanDangKy()) throw new ConflictException("Chỉ mời tiêm cho đợt sắp diễn ra hoặc đang diễn ra.");
        return dot;
    }

    /// <summary>Hồ sơ trong độ tuổi của đợt có ít nhất 1 mũi đến hạn/quá hạn với vắc xin của đợt.</summary>
    private async Task<List<UngVienMoiTiemResponse>> TimUngVienAsync(DotTiemChung dot, CancellationToken ct)
    {
        var ngay = dot.NgayXet();
        // Chỉ mời được hồ sơ đã gắn tài khoản (lời mời gửi qua thông báo của tài khoản)
        var q = db.HoSoBenhNhan.Where(h => h.TaiKhoan != null && h.TaiKhoan.TrangThai == TrangThaiTaiKhoan.HoatDong
                                          && h.TaiKhoan.VaiTro.TenVaiTro == VaiTros.NguoiDan);
        // Lọc thô theo ngày sinh (nới 1 tháng mỗi đầu), tuổi chính xác kiểm tra bằng TrongDoTuoi bên dưới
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
        var hoSo = await q.OrderBy(h => h.NgaySinh)
            .Select(h => new { h.MaHoSo, h.HoTen, h.NgaySinh, MaTaiKhoan = h.MaTaiKhoan!, ChuTaiKhoan = h.TaiKhoan!.HoTen, h.TaiKhoan.SoDienThoai })
            .ToListAsync(ct);

        var daMoi = (await db.ThongBao.Where(t => t.MaDot == dot.MaDot && t.LoaiThongBao == LoaiThongBao.MoiTiemTcmr)
            .Select(t => t.MaNguoiNhan).ToListAsync(ct)).ToHashSet();
        var daDangKy = (await db.PhieuDangKy.Where(p => p.MaDot == dot.MaDot && TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai))
            .Select(p => p.MaHoSo).ToListAsync(ct)).ToHashSet();

        var ketQua = new List<UngVienMoiTiemResponse>();
        foreach (var h in hoSo.Where(h => dot.TrongDoTuoi(h.NgaySinh)))
        {
            var mui = await dieuKien.MuiCoTheTiemAsync(h.MaHoSo, dot, ct);
            if (mui.Count == 0) continue;
            ketQua.Add(new UngVienMoiTiemResponse(
                h.MaHoSo, h.HoTen, h.NgaySinh, GioVietNam.TuoiThang(h.NgaySinh, ngay), h.MaTaiKhoan, h.ChuTaiKhoan, h.SoDienThoai,
                mui, daMoi.Contains(h.MaTaiKhoan), daDangKy.Contains(h.MaHoSo)));
        }
        return ketQua;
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
