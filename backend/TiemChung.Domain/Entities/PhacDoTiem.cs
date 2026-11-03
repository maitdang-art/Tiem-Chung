namespace TiemChung.Domain.Entities;

/// <summary>Bảng PhacDoTiem (sinh tự động từ ERD – không sửa tay).</summary>
public partial class PhacDoTiem
{
    public Guid MaPhacDo { get; set; }
    public Guid MaVaccine { get; set; }
    public int MuiThu { get; set; }
    public int KhoangCachNgay { get; set; }
    public int? DoTuoiToiThieu { get; set; }
    public string? GhiChu { get; set; }

    public Vaccine Vaccine { get; set; } = null!;
}
