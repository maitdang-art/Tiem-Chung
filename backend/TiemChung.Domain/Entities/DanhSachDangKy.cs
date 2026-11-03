namespace TiemChung.Domain.Entities;

/// <summary>Bảng DanhSachDangKy (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DanhSachDangKy
{
    public Guid MaHoSo { get; set; }
    public Guid MaVaccine { get; set; }
    public Guid MaTaiKhoan { get; set; }
    public DateTime NgayThem { get; set; }

    public HoSoBenhNhan HoSo { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
    public TaiKhoan TaiKhoan { get; set; } = null!;
}
