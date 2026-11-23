using System.Globalization;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.TaiCoSo.Responses;
using TiemChung.Domain.Constants;
using TiemChung.Domain.Entities;

namespace TiemChung.Application.Services.TaiCoSo;

/// <summary>Truy vấn và quy tắc dùng chung của quy trình tại cơ sở: tiếp nhận → khám sàng lọc → tiêm.</summary>
internal static class PhieuTaiCoSo
{
    private static readonly CultureInfo VietNam = CultureInfo.GetCultureInfo("vi-VN");

    /// <summary>Phiếu dịch vụ gắn khung giờ (có thu phí); phiếu TCMR gắn đợt tiêm (miễn phí).</summary>
    public static bool LaDichVu(this PhieuDangKy p) => p.MaKhungGio != null;

    /// <summary>Phiếu của cơ sở nhân viên đang làm việc; phiếu cơ sở khác báo 404.</summary>
    public static async Task<PhieuDangKy> TimTaiCoSoAsync(
        this IQueryable<PhieuDangKy> query, string maPhieu, string maCoSo, CancellationToken ct) =>
        await query.FirstOrDefaultAsync(p => p.MaPhieu == maPhieu && p.MaCoSo == maCoSo, ct)
        ?? throw new NotFoundException("Không tìm thấy phiếu đăng ký tại cơ sở của bạn.");

    /// <summary>Tìm theo số đơn, họ tên / số định danh người tiêm, SĐT người đặt hoặc người liên hệ.</summary>
    public static IQueryable<PhieuDangKy> LocTuKhoa(this IQueryable<PhieuDangKy> query, string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa)) return query;
        var k = tuKhoa.Trim().ToLower();
        return query.Where(p => p.SoDon.ToLower().Contains(k) || p.HoSo.HoTen.ToLower().Contains(k)
                                 || (p.TaiKhoan != null && p.TaiKhoan.SoDienThoai.Contains(k))
                                 || (p.HoSo.SdtNguoiLienHe != null && p.HoSo.SdtNguoiLienHe.Contains(k))
                                 || (p.HoSo.SoDinhDanh != null && p.HoSo.SoDinhDanh.Contains(k)));
    }

    /// <summary>Khoảng ngày được check-in (cần nạp KhungGio/Dot).</summary>
    public static (DateOnly Tu, DateOnly Den) NgayHen(PhieuDangKy p) =>
        p.KhungGio is { } kg ? (kg.Ngay, kg.Ngay)
        : p.Dot is { } dot ? (dot.NgayBatDau, dot.NgayKetThuc)
        : throw new InvalidOperationException("Phiếu phải gắn khung giờ hoặc đợt tiêm.");

    public static Expression<Func<PhieuDangKy, PhieuTaiCoSoResponse>> ToResponse(IAppDbContext db) => p => new PhieuTaiCoSoResponse(
        p.MaPhieu, p.SoDon, p.MaKhungGio != null ? LoaiChuongTrinh.DichVu : LoaiChuongTrinh.Tcmr,
        p.MaHoSo, p.HoSo.HoTen, p.HoSo.NgaySinh, GioVietNam.TuoiThang(p.HoSo.NgaySinh, GioVietNam.Today), p.HoSo.GioiTinh,
        p.TaiKhoan != null ? p.TaiKhoan.HoTen : p.HoSo.HoTenNguoiLienHe ?? "",
        p.TaiKhoan != null ? p.TaiKhoan.SoDienThoai : p.HoSo.SdtNguoiLienHe ?? "",
        p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayBatDau,
        p.KhungGio != null ? p.KhungGio.Ngay : p.Dot!.NgayKetThuc,
        p.KhungGio != null ? p.KhungGio.GioBatDau : p.Dot!.GioBatDau,
        p.KhungGio != null ? p.KhungGio.GioKetThuc : p.Dot!.GioKetThuc,
        p.Dot != null ? p.Dot.TenDot : null,
        p.TongTien,
        p.DsChiTietPhieuDangKy.Where(c => !QuyTrinhTaiCoSo.ChiTietKhongTinhTien.Contains(c.TrangThai)).Sum(c => c.DonGia),
        p.TrangThai, p.TrangThaiThanhToan, p.LyDo,
        db.HoaDon.Any(h => h.MaPhieu == p.MaPhieu),
        p.NgayCapNhat,
        p.DsChiTietPhieuDangKy.OrderBy(c => c.Vaccine.TenVaccine)
            .Select(c => new ChiTietPhieuResponse(c.MaChiTiet, c.MaVaccine, c.Vaccine.TenVaccine, c.MuiThu, c.DonGia, c.TrangThai))
            .ToList());

    /// <summary>
    /// Ghi nhận hoàn phần tiền đã thu nhưng không tiêm: hoàn = đã thu − tổng đơn giá các mũi DA_TIEM.
    /// Dùng khi từ chối phiếu, tạm hoãn sau khám và khi hoàn thành phiếu còn mũi không tiêm.
    /// Cần nạp sẵn DsThanhToan và DsChiTietPhieuDangKy. Trả về số tiền hoàn thêm lần này.
    /// </summary>
    public static decimal HoanTienPhanChuaTiem(PhieuDangKy phieu)
    {
        var daThu = phieu.DsThanhToan
            .Where(t => t.TrangThai is TrangThaiThanhToan.ThanhCong or TrangThaiThanhToan.DaHoanTien)
            .OrderByDescending(t => t.NgayThanhToan) // hoàn vào giao dịch gần nhất trước
            .ToList();
        var phaiTra = phieu.DsChiTietPhieuDangKy.Where(c => c.TrangThai == TrangThaiChiTiet.DaTiem).Sum(c => c.DonGia);
        var conPhaiHoan = daThu.Sum(t => t.SoTien - (t.SoTienHoan ?? 0)) - phaiTra;
        if (conPhaiHoan <= 0) return 0;

        var daHoan = conPhaiHoan;
        foreach (var tt in daThu)
        {
            var hoan = Math.Min(conPhaiHoan, tt.SoTien - (tt.SoTienHoan ?? 0));
            if (hoan <= 0) continue;
            tt.SoTienHoan = (tt.SoTienHoan ?? 0) + hoan;
            if (tt.SoTienHoan == tt.SoTien) tt.TrangThai = TrangThaiThanhToan.DaHoanTien;
            conPhaiHoan -= hoan;
            if (conPhaiHoan == 0) break;
        }
        if (phaiTra == 0) phieu.TrangThaiThanhToan = TrangThaiThanhToanPhieu.HoanTien;
        return daHoan;
    }

    /// <summary>"1.098.000 đ"</summary>
    public static string Tien(decimal soTien) => $"{soTien.ToString("#,##0", VietNam)} đ";

    /// <summary>Câu báo hoàn tiền thêm vào cuối thông báo (rỗng nếu không hoàn).</summary>
    public static string CauHoanTien(decimal soTienHoan) =>
        soTienHoan > 0 ? $" Số tiền {Tien(soTienHoan)} sẽ được hoàn lại theo phương thức bạn đã thanh toán." : "";
}
