namespace TiemChung.Application.Dtos.LichTiem.Responses;

/// <summary>Trạng thái 1 mũi trong lịch tiêm của một người.</summary>
public static class TrangThaiMuiDeXuat
{
    public const string DaTiem = "DA_TIEM";
    /// <summary>Đã đủ tuổi và đủ khoảng cách với mũi trước – nên tiêm ngay.</summary>
    public const string DenHan = "DEN_HAN";
    /// <summary>Đến hạn từ hơn 1 tháng trước mà chưa tiêm.</summary>
    public const string QuaHan = "QUA_HAN";
    public const string ChuaDenHan = "CHUA_DEN_HAN";
}

public record MuiTiemDeXuatResponse(
    string MaVaccine,
    string TenVaccine,
    bool ThuocTcmr,
    int MuiThu,
    int? DoTuoiThang,
    DateOnly NgayDuKien,
    string TrangThai,
    string? GhiChu);

/// <summary>Kết quả Rule Engine kiểm tra một người có được tiêm một vaccine vào một ngày hay không.</summary>
public record KiemTraTiemResponse(
    bool DuocTiem,
    int MuiThu,
    DateOnly? NgaySomNhat,
    IReadOnlyList<string> LyDo);
