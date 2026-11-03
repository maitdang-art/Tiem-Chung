namespace TiemChung.Domain.Entities;

/// <summary>Bảng DotTiemVaccine (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DotTiemVaccine
{
    public Guid MaDot { get; set; }
    public Guid MaVaccine { get; set; }
    public int SoLuongCap { get; set; }

    public DotTiemChung Dot { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
