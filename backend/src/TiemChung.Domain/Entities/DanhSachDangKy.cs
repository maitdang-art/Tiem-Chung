namespace TiemChung.Domain.Entities;

/// <summary>Bảng DanhSachDangKy (sinh tự động từ ERD – không sửa tay).</summary>
public partial class DanhSachDangKy
{
    public string MaHoSo { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public string MaTaiKhoan { get; set; } = null!;
    public DateTime NgayThem { get; set; }

    public HoSoBenhNhan HoSo { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
    public TaiKhoan TaiKhoan { get; set; } = null!;
}
