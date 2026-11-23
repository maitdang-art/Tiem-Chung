using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Exceptions;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Common.Utilities;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services.DatLich;

/// <summary>Ràng buộc nghiệp vụ dùng chung của giỏ tiêm, đặt lịch, hủy phiếu và thanh toán trực tuyến.</summary>
internal static class DieuKienDatLich
{
    /// <summary>Một vaccine kèm tên các bệnh nó phòng (để phát hiện hai vaccine phòng trùng bệnh).</summary>
    public record VaccineVaBenh(string MaVaccine, string TenVaccine, List<string> Benh);

    /// <summary>Cặp vaccine bị trùng: cùng một vaccine, hoặc cùng phòng ít nhất một bệnh.</summary>
    public record CapTrung(VaccineVaBenh Moi, VaccineVaBenh DaCo, List<string> BenhChung);

    /// <summary>Hủy / đổi lịch được khi chưa đến cơ sở (DA_DAT_LICH) và chưa qua ngày hẹn – kể cả đúng ngày hẹn.</summary>
    public static bool DuocHuy(string trangThai, DateOnly ngayHen) =>
        QuyDinhDatLich.PhieuDuocHuy.Contains(trangThai) && ngayHen >= GioVietNam.Today;

    /// <summary>Khung giờ đặt được: từ hôm nay; khung hôm nay phải chưa kết thúc.</summary>
    public static bool KhungGioConDatDuoc(DateOnly ngay, TimeOnly gioKetThuc) =>
        ngay > GioVietNam.Today || (ngay == GioVietNam.Today && gioKetThuc > TimeOnly.FromDateTime(GioVietNam.Now));

    /// <summary>Chỉ phiếu dịch vụ (có khung giờ) còn nợ tiền mới thanh toán trực tuyến được; phiếu TCMR miễn phí.</summary>
    public static bool DuocThanhToanOnline(bool laPhieuDichVu, string trangThai, string trangThaiThanhToan, decimal tongTien) =>
        laPhieuDichVu && tongTien > 0 && trangThaiThanhToan == TrangThaiThanhToanPhieu.ChuaThanhToan
        && QuyDinhDatLich.PhieuDuocThanhToanOnline.Contains(trangThai);

    public static async Task<List<VaccineVaBenh>> LayVaccineVaBenhAsync(
        this IAppDbContext db, IEnumerable<string> dsMaVaccine, CancellationToken ct)
    {
        var ids = dsMaVaccine.Distinct().ToList();
        return await db.Vaccine.Where(v => ids.Contains(v.MaVaccine))
            .Select(v => new VaccineVaBenh(v.MaVaccine, v.TenVaccine, v.DsVaccineNhomBenh.Select(b => b.NhomBenh.TenNhomBenh).ToList()))
            .ToListAsync(ct);
    }

    /// <summary>Vaccine còn đang chờ tiêm trong các phiếu chưa xong (dịch vụ hoặc TCMR) của hồ sơ.</summary>
    public static async Task<List<VaccineVaBenh>> LayVaccineDangChoTiemAsync(this IAppDbContext db, string maHoSo, CancellationToken ct)
    {
        var ids = await db.ChiTietPhieuDangKy
            .Where(c => c.Phieu.MaHoSo == maHoSo && QuyDinhDatLich.PhieuDangMo.Contains(c.Phieu.TrangThai)
                        && QuyDinhDatLich.ChiTietDangCho.Contains(c.TrangThai))
            .Select(c => c.MaVaccine)
            .ToListAsync(ct);
        return await db.LayVaccineVaBenhAsync(ids, ct);
    }

    public static CapTrung? TimTrung(IEnumerable<VaccineVaBenh> dsMoi, IReadOnlyCollection<VaccineVaBenh> dsDaCo)
    {
        foreach (var moi in dsMoi)
            foreach (var daCo in dsDaCo)
            {
                var benhChung = moi.Benh.Intersect(daCo.Benh).ToList();
                if (moi.MaVaccine == daCo.MaVaccine || benhChung.Count > 0) return new CapTrung(moi, daCo, benhChung);
            }
        return null;
    }

    /// <summary>Báo xung đột nếu vaccine định đặt trùng với vaccine trong phiếu đang chờ tiêm của hồ sơ.</summary>
    public static async Task KiemTraTrungPhieuDangMoAsync(
        this IAppDbContext db, string maHoSo, IEnumerable<VaccineVaBenh> dsMoi, CancellationToken ct)
    {
        var trung = TimTrung(dsMoi, await db.LayVaccineDangChoTiemAsync(maHoSo, ct));
        if (trung is null) return;
        throw new ConflictException(trung.Moi.MaVaccine == trung.DaCo.MaVaccine
            ? $"Hồ sơ đã có phiếu đăng ký đang chờ tiêm {trung.Moi.TenVaccine}."
            : $"Hồ sơ đã có phiếu đang chờ tiêm {trung.DaCo.TenVaccine} cùng phòng {string.Join(", ", trung.BenhChung)} " +
              $"nên không thể đăng ký thêm {trung.Moi.TenVaccine}.");
    }
}
