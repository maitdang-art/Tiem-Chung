namespace TiemChung.Domain.Entities;

/// <summary>Bảng NhatKyEmail (sinh tự động từ ERD – không sửa tay).</summary>
public partial class NhatKyEmail
{
    public string MaEmail { get; set; } = null!;
    public string? MaThongBao { get; set; }
    public string NguoiNhan { get; set; } = null!;
    public string TieuDe { get; set; } = null!;
    public string NoiDung { get; set; } = null!;
    public string LoaiEmail { get; set; } = null!;
    public int UuTien { get; set; }
    public string TrangThai { get; set; } = null!;
    public int SoLanThu { get; set; }
    public string? LoiGanNhat { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime? LanThuCuoi { get; set; }
    public DateTime? NgayGui { get; set; }

    public ThongBao? ThongBao { get; set; }
}
