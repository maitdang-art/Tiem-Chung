namespace TiemChung.Domain.Entities;

/// <summary>Bảng VaccineQuanTam (sinh tự động từ ERD – không sửa tay).</summary>
public partial class VaccineQuanTam
{
    public Guid MaTaiKhoan { get; set; }
    public Guid MaVaccine { get; set; }
    public DateTime NgayThem { get; set; }

    public TaiKhoan TaiKhoan { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
