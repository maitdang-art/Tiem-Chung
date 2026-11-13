namespace TiemChung.Domain.Entities;

/// <summary>Bảng ChiTietPhieuDangKy (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ChiTietPhieuDangKy
{
    public string MaChiTiet { get; set; } = null!;
    public string MaPhieu { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public int MuiThu { get; set; }
    public decimal DonGia { get; set; }
    public string TrangThai { get; set; } = null!;

    public PhieuDangKy Phieu { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
