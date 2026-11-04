using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TiemChung.Application.Common.Ai;
using TiemChung.Application.Common.Interfaces;
using TiemChung.Application.Services.Interfaces;
using TiemChung.Domain.Constants;

namespace TiemChung.Application.Services;

public class KhoTriThucService(IAppDbContext db, IFileStorage fileStorage, BoNhoChiMucTriThuc boNho) : IKhoTriThucService
{
    private static readonly CultureInfo TiengViet = CultureInfo.GetCultureInfo("vi-VN");

    public async Task<List<DoanTriThuc>> TimTaiLieuAsync(string cauHoi, int soLuong = 4, CancellationToken ct = default)
    {
        var chiMuc = await boNho.LayAsync(() => TaoChiMucAsync(ct));
        return chiMuc.TimKiem(cauHoi, soLuong);
    }

    public async Task<List<string>> TimVaccineAsync(string cauHoi, int soLuong = 4, CancellationToken ct = default)
    {
        // Danh mục vaccine nhỏ và hay đổi (giá, trạng thái) nên đọc thẳng CSDL mỗi lần thay vì lưu bộ nhớ
        var dsVaccine = await db.Vaccine.Where(v => v.TrangThai)
            .Select(v => new
            {
                v.TenVaccine, v.DoTuoiTu, v.DoTuoiDen, v.Gia, v.ChongChiDinh,
                Tcmr = v.ChuongTrinh.LoaiChuongTrinh == LoaiChuongTrinh.Tcmr,
                Benh = v.DsVaccineNhomBenh.Select(b => b.NhomBenh.TenNhomBenh).ToList(),
                PhacDo = v.DsPhacDoTiem.OrderBy(p => p.MuiThu).Select(p => new { p.MuiThu, p.KhoangCachNgay }).ToList(),
            })
            .ToListAsync(ct);

        // Chỉ đưa vaccine mà câu hỏi thực sự nhắc tới (tên vaccine hoặc tên bệnh đầy đủ) – tránh lôi cả danh mục
        // vào những câu hỏi chung như "sau tiêm bao lâu được về"
        var cau = cauHoi.ToLowerInvariant();
        var dong = dsVaccine.Where(v => DuocNhacToi(cau, v.TenVaccine, v.Benh)).Select(v =>
        {
            var loai = v.Tcmr ? "tiêm chủng mở rộng, miễn phí" : $"dịch vụ, giá tham khảo {v.Gia.ToString("N0", TiengViet)} đ/mũi";
            var phacDo = string.Join("; ", v.PhacDo.Select(p =>
                p.MuiThu == 1 ? "mũi 1" : $"mũi {p.MuiThu} cách mũi trước {p.KhoangCachNgay} ngày"));
            var chongChiDinh = string.IsNullOrWhiteSpace(v.ChongChiDinh) ? "" : $"; chống chỉ định: {v.ChongChiDinh}";
            return (Nguon: v.TenVaccine,
                NoiDung: $"{v.TenVaccine} ({loai}) – phòng: {string.Join(", ", v.Benh)}; độ tuổi: {MoTaDoTuoi(v.DoTuoiTu, v.DoTuoiDen)}; "
                         + $"phác đồ {v.PhacDo.Count} mũi: {phacDo}{chongChiDinh}.");
        });
        return ChiMucTriThuc.Tao(dong, catDoan: false).TimKiem(cauHoi, soLuong).Select(d => d.NoiDung).ToList();
    }

    public void LamMoi() => boNho.LamMoi();

    /// <summary>Từ đầu tên vaccine quá chung, không đủ để nhận ra vaccine cụ thể.</summary>
    private static readonly HashSet<string> TuChung = ["vắc", "vaccine", "viêm", "uốn", "engerix-b"];

    /// <summary>
    /// Câu hỏi nhắc tới vaccine khi chứa tên thương mại (vd. "hexaxim", "rotateq") hoặc trọn tên một bệnh vaccine phòng.
    /// So khớp có dấu để "sốt" không trùng "sốt xuất huyết", "dài" không trùng "dại".
    /// </summary>
    private static bool DuocNhacToi(string cauHoiThuong, string tenVaccine, List<string> dsBenh)
    {
        var tuDau = tenVaccine.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();
        if (tuDau.Length >= 3 && !TuChung.Contains(tuDau) && cauHoiThuong.Contains(tuDau)) return true;
        return dsBenh.Any(b => Regex.IsMatch(
            cauHoiThuong, $@"(^|[^\p{{L}}]){Regex.Escape(b.ToLowerInvariant())}($|[^\p{{L}}])"));
    }

    private async Task<ChiMucTriThuc> TaoChiMucAsync(CancellationToken ct)
    {
        var taiLieu = await db.TaiLieuAi.Where(t => t.TrangThai)
            .Select(t => new { t.TenTaiLieu, t.DuongDanFile })
            .ToListAsync(ct);

        var noiDung = new List<(string, string)>();
        foreach (var t in taiLieu)
        {
            // Tệp bị xóa ngoài hệ thống thì bỏ qua, không làm hỏng cả kho tri thức
            if (await fileStorage.DocVanBanAsync(t.DuongDanFile, ct) is { } vanBan) noiDung.Add((t.TenTaiLieu, vanBan));
        }
        return ChiMucTriThuc.Tao(noiDung);
    }

    private static string MoTaDoTuoi(int? tu, int? den)
    {
        static string Tuoi(int thang) => thang < 24 ? $"{thang} tháng" : $"{thang / 12} tuổi";
        return (tu, den) switch
        {
            (null or 0, null) => "mọi lứa tuổi",
            (null or 0, { } d) => $"đến {Tuoi(d)}",
            ({ } t, null) => $"từ {Tuoi(t)}",
            ({ } t, { } d) => $"từ {Tuoi(t)} đến {Tuoi(d)}",
        };
    }
}
