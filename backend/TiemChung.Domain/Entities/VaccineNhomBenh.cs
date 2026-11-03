namespace TiemChung.Domain.Entities;

/// <summary>Bảng VaccineNhomBenh (sinh tự động từ ERD – không sửa tay).</summary>
public partial class VaccineNhomBenh
{
    public Guid MaVaccine { get; set; }
    public Guid MaNhomBenh { get; set; }

    public Vaccine Vaccine { get; set; } = null!;
    public NhomBenh NhomBenh { get; set; } = null!;
}
