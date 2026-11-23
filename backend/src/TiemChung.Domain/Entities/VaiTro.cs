namespace TiemChung.Domain.Entities;

/// <summary>Bảng VaiTro (sinh tự động từ ERD – không sửa tay).</summary>
public partial class VaiTro
{
    public string MaVaiTro { get; set; } = null!;
    public string TenVaiTro { get; set; } = null!;
    public string? MoTa { get; set; }

    public ICollection<TaiKhoan> DsTaiKhoan { get; set; } = new List<TaiKhoan>();
}
