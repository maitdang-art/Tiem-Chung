namespace TiemChung.Domain.Entities;

/// <summary>Bảng DotTiemVaccine (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DotTiemVaccine
{
    public string MaDot { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public int SoLuongCap { get; set; }

    public DotTiemChung Dot { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
