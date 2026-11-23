namespace TiemChung.Domain.Entities;

/// <summary>Bảng VaccineNhomBenh (sinh tự động từ ERD – không sửa tay).</summary>
public partial class VaccineNhomBenh
{
    public string MaVaccine { get; set; } = null!;
    public string MaNhomBenh { get; set; } = null!;

    public Vaccine Vaccine { get; set; } = null!;
    public NhomBenh NhomBenh { get; set; } = null!;
}
