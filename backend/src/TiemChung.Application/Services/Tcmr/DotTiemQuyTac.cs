using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.PhuongXa;
using TiemChung.Application.Dtos.Tcmr.Responses;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.Tcmr;

/// <summary>
/// Quy tắc (ngày xét, độ tuổi, nhận đăng ký) và truy vấn dùng chung của đợt TCMR – cho quản trị đợt,
/// đăng ký của người dân và mời tiêm.
/// </summary>
internal static class DotTiemQuyTac
{
    /// <summary>Ngày dùng để tính tuổi và mũi đến hạn: ngày bắt đầu đợt, hoặc hôm nay nếu đợt đã bắt đầu.</summary>
    public static DateOnly NgayXet(this DotTiemChung dot) =>
        dot.NgayBatDau > GioVietNam.Today ? dot.NgayBatDau : GioVietNam.Today;

    public static bool TrongDoTuoi(this DotTiemChung dot, DateOnly ngaySinh)
    {
        var tuoi = GioVietNam.TuoiThang(ngaySinh, dot.NgayXet());
        return (dot.DoTuoiTuThang is not { } tu || tuoi >= tu) && (dot.DoTuoiDenThang is not { } den || tuoi <= den);
    }

    /// <summary>Đợt đang mở và chưa qua ngày kết thúc.</summary>
    public static bool DangNhanDangKy(this DotTiemChung dot) =>
        TcmrConstants.TrangThaiDotMo.Contains(dot.TrangThai) && GioVietNam.Today <= dot.NgayKetThuc;

    public static string MoTaDoTuoi(this DotTiemChung dot) => (dot.DoTuoiTuThang, dot.DoTuoiDenThang) switch
    {
        (null, null) => "mọi lứa tuổi",
        ({ } tu, null) => $"từ {MoTaThang(tu)}",
        (null, { } den) => $"đến {MoTaThang(den)}",
        ({ } tu, { } den) => $"từ {MoTaThang(tu)} đến {MoTaThang(den)}",
    };

    /// <summary>"ngày 12/11/2026, 07:30–11:00 tại Trạm Y tế… (địa chỉ)" – đợt phải nạp kèm cơ sở.</summary>
    public static string MoTaLich(this DotTiemChung dot) =>
        $"ngày {dot.NgayBatDau:dd/MM/yyyy}" + (dot.NgayKetThuc > dot.NgayBatDau ? $"–{dot.NgayKetThuc:dd/MM/yyyy}" : "")
        + $", {dot.GioBatDau:HH:mm}–{dot.GioKetThuc:HH:mm} tại {dot.CoSo.TenCoSo} ({dot.CoSo.DiaChi})";

    /// <summary>Chiếu đợt sang DTO, số đã đăng ký = số phiếu còn hiệu lực.</summary>
    public static readonly Expression<Func<DotTiemChung, DotTiemResponse>> ToResponse = d => new DotTiemResponse(
        d.MaDot, d.TenDot, d.MaCoSo, d.CoSo.TenCoSo, d.CoSo.DiaChi, d.NgayBatDau, d.NgayKetThuc, d.GioBatDau, d.GioKetThuc,
        d.DoTuoiTuThang, d.DoTuoiDenThang, d.SoLuongToiDa,
        d.DsPhieuDangKy.Count(p => TrangThaiPhieu.ConHieuLuc.Contains(p.TrangThai)), d.TrangThai,
        d.DsDotTiemVaccine.OrderBy(v => v.Vaccine.DoTuoiTu).ThenBy(v => v.Vaccine.TenVaccine)
            .Select(v => new DotVaccineResponse(v.MaVaccine, v.Vaccine.TenVaccine, v.SoLuongCap)).ToList(),
        d.DsDotTiemPhuongXa.OrderBy(p => p.PhuongXa.TenPhuongXa)
            .Select(p => new PhuongXaResponse(p.MaPhuongXa, p.PhuongXa.TenPhuongXa, p.PhuongXa.Loai)).ToList());

    /// <summary>Trạm y tế phường/xã (mã cơ sở TYT-…): quản lý TCMR đúng địa bàn phường/xã nơi đặt trạm.</summary>
    public static bool LaTramYTe(string maCoSo) => maCoSo.StartsWith("TYT-");

    /// <summary>Số mũi đã đăng ký (phiếu còn hiệu lực, chi tiết chưa hủy) theo từng vắc xin của đợt.</summary>
    public static async Task<Dictionary<string, int>> DemLieuDaDangKyAsync(this IAppDbContext db, string maDot, CancellationToken ct) =>
        (await db.ChiTietPhieuDangKy
            .Where(c => c.Phieu.MaDot == maDot && TrangThaiPhieu.ConHieuLuc.Contains(c.Phieu.TrangThai)
                        && c.TrangThai != TrangThaiChiTiet.DaHuy)
            .GroupBy(c => c.MaVaccine).Select(g => new { MaVaccine = g.Key, So = g.Count() })
            .ToListAsync(ct))
        .ToDictionary(x => x.MaVaccine, x => x.So);

    private static string MoTaThang(int thang) => thang < 24 ? $"{thang} tháng tuổi" : $"{thang / 12} tuổi";
}
