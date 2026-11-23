using TiemChung.Application.Common.Utilities;
using TiemChung.Application.Dtos.LichTiem.Responses;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Common.Ai;

/// <summary>Chuyển kết quả Rule Engine thành các dòng dữ kiện để AI giải thích (AI không tự tính lịch).</summary>
public static class NguCanhLichTiem
{
    /// <summary>
    /// Mũi nên quan tâm của mỗi vaccine: mũi chưa tiêm có số thứ tự nhỏ nhất (đến hạn, quá hạn hoặc mũi kế tiếp),
    /// sắp theo ngày dự kiến.
    /// </summary>
    public static List<MuiTiemDeXuatResponse> ChonMuiGoiY(IEnumerable<MuiTiemDeXuatResponse> lich) =>
        lich.Where(m => m.TrangThai != TrangThaiMuiDeXuat.DaTiem)
            .GroupBy(m => m.MaVaccine)
            .Select(g => g.OrderBy(m => m.MuiThu).First())
            .OrderBy(m => m.NgayDuKien).ThenBy(m => m.TenVaccine)
            .ToList();

    public static List<string> MoTa(ThongTinHoSoAi hoSo, IReadOnlyList<MuiTiemDeXuatResponse> lich, DateOnly homNay)
    {
        var dong = new List<string>
        {
            $"- Người được tư vấn: {hoSo.HoTen}, {(hoSo.GioiTinh == GioiTinh.Nu ? "nữ" : "nam")}, sinh ngày {hoSo.NgaySinh:dd/MM/yyyy} "
            + $"({MoTaTuoi(GioVietNam.TuoiThang(hoSo.NgaySinh, homNay))}).",
        };
        if (!string.IsNullOrWhiteSpace(hoSo.TienSuBenh)) dong.Add($"- Tiền sử bệnh (người dùng khai): {hoSo.TienSuBenh}.");
        if (!string.IsNullOrWhiteSpace(hoSo.DiUng)) dong.Add($"- Dị ứng (người dùng khai): {hoSo.DiUng}.");

        var daTiem = lich.Where(m => m.TrangThai == TrangThaiMuiDeXuat.DaTiem).ToList();
        dong.Add(daTiem.Count == 0
            ? "- Đã tiêm: chưa có mũi nào trong lịch tiêm chủng mở rộng được ghi nhận."
            : $"- Đã tiêm theo lịch tiêm chủng mở rộng ({daTiem.Count} mũi): " + string.Join("; ", daTiem.Select(m => $"{m.TenVaccine} mũi {m.MuiThu} ({m.NgayDuKien:dd/MM/yyyy})")) + ".");

        var goiY = ChonMuiGoiY(lich);
        if (goiY.Count == 0) dong.Add("- Rule Engine: không còn mũi nào cần tiêm trong lịch hiện có.");
        foreach (var m in goiY)
        {
            var loai = m.ThuocTcmr ? "tiêm chủng mở rộng – miễn phí" : "dịch vụ";
            var ghiChu = string.IsNullOrWhiteSpace(m.GhiChu) ? "" : $" Ghi chú: {m.GhiChu}.";
            dong.Add($"- [{NhanTrangThai(m.TrangThai)}] {m.TenVaccine} ({loai}) – mũi {m.MuiThu}: "
                     + $"tiêm được từ ngày {m.NgayDuKien:dd/MM/yyyy}{MoTaDoTuoi(m.DoTuoiThang)}.{ghiChu}");
        }
        return dong;
    }

    public static string NhanTrangThai(string trangThai) => trangThai switch
    {
        TrangThaiMuiDeXuat.QuaHan => "QUÁ HẠN",
        TrangThaiMuiDeXuat.DenHan => "ĐẾN HẠN",
        TrangThaiMuiDeXuat.ChuaDenHan => "CHƯA ĐẾN HẠN",
        _ => "ĐÃ TIÊM",
    };

    private static string MoTaDoTuoi(int? thang) => thang is { } t ? $" (theo lịch lúc {MoTaTuoi(t)})" : "";

    private static string MoTaTuoi(int thang) => thang switch
    {
        < 1 => "dưới 1 tháng tuổi",
        < 24 => $"{thang} tháng tuổi",
        _ => $"{thang / 12} tuổi",
    };
}

/// <summary>Thông tin hồ sơ cần cho AI (không gồm CCCD, địa chỉ).</summary>
public record ThongTinHoSoAi(string HoTen, DateOnly NgaySinh, string GioiTinh, string? TienSuBenh, string? DiUng);
