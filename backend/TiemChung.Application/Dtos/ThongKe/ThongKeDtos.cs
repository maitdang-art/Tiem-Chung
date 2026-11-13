namespace TiemChung.Application.Dtos.ThongKe;

/// <summary>Khoảng ngày (giờ Việt Nam, mặc định 30 ngày gần nhất) và cơ sở (bỏ trống = toàn thành phố).</summary>
public class ThongKeQuery
{
    public DateOnly? TuNgay { get; set; }
    public DateOnly? DenNgay { get; set; }
    public string? MaCoSo { get; set; }
}

/// <summary>Một cặp nhãn – số lượng (trạng thái phiếu, loại chương trình, mức độ phản ứng…).</summary>
public record SoLuongTheoNhom(string Nhom, int SoLuong);

public record MuiTiemTheoNgay(DateOnly Ngay, int SoMui);

public record TopVaccine(string MaVaccine, string TenVaccine, int SoMui);

public record DoanhThuResponse(decimal TongThu, decimal TongHoan, decimal DoanhThu);

public record PhanUngSauTiemResponse(int SoCaTheoDoi, int SoCaPhanUng, List<SoLuongTheoNhom> TheoMucDo);

/// <summary>Ảnh chụp kho tại thời điểm xem (không phụ thuộc khoảng ngày).</summary>
public record KhoThongKeResponse(int SoTonThap, int SoLoSapHetHan, int SoLoDaHetHan);

public record ThongKeResponse(
    DateOnly TuNgay, DateOnly DenNgay, int TongMuiDaTiem, int SoNguoiDuocTiem, int TongPhieu,
    List<SoLuongTheoNhom> PhieuTheoTrangThai, DoanhThuResponse DoanhThu, List<MuiTiemTheoNgay> MuiTiemTheoNgay,
    List<TopVaccine> TopVaccine, List<SoLuongTheoNhom> MuiTheoChuongTrinh, PhanUngSauTiemResponse PhanUng,
    KhoThongKeResponse Kho);
