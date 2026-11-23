namespace TiemChung.Domain.Entities;

/// <summary>Bảng DotTiemPhuongXa (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DotTiemPhuongXa
{
    public string MaDot { get; set; } = null!;
    public string MaPhuongXa { get; set; } = null!;

    public DotTiemChung Dot { get; set; } = null!;
    public PhuongXa PhuongXa { get; set; } = null!;
}
