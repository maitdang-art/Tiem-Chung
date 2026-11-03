namespace TiemChung.Domain.Entities;

/// <summary>Bảng ChiTietPhieuDangKy (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ChiTietPhieuDangKy
{
    public Guid MaChiTiet { get; set; }
    public Guid MaPhieu { get; set; }
    public Guid MaVaccine { get; set; }
    public int MuiThu { get; set; }
    public decimal DonGia { get; set; }
    public string TrangThai { get; set; } = null!;

    public PhieuDangKy Phieu { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
