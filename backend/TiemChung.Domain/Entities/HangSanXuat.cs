namespace TiemChung.Domain.Entities;

/// <summary>Bảng HangSanXuat (sinh tự động từ ERD – không sửa tay).</summary>
public partial class HangSanXuat
{
    public string MaHang { get; set; } = null!;
    public string TenHang { get; set; } = null!;
    public string? QuocGia { get; set; }

    public ICollection<Vaccine> DsVaccine { get; set; } = new List<Vaccine>();
}
