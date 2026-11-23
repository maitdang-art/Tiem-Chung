namespace TiemChung.Domain.Entities;

/// <summary>Bảng NhomBenh (sinh tự động từ ERD – không sửa tay).</summary>
public partial class NhomBenh
{
    public string MaNhomBenh { get; set; } = null!;
    public string TenNhomBenh { get; set; } = null!;
    public string? MoTa { get; set; }

    public ICollection<VaccineNhomBenh> DsVaccineNhomBenh { get; set; } = new List<VaccineNhomBenh>();
}
