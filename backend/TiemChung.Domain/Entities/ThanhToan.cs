namespace TiemChung.Domain.Entities;

/// <summary>Bảng ThanhToan (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ThanhToan
{
    public string MaThanhToan { get; set; } = null!;
    public string MaPhieu { get; set; } = null!;
    public string? MaNguoiThu { get; set; }
    public string PhuongThuc { get; set; } = null!;
    public decimal SoTien { get; set; }
    public string? MaGiaoDich { get; set; }
    public string TrangThai { get; set; } = null!;
    public decimal? SoTienHoan { get; set; }
    public DateTime NgayThanhToan { get; set; }

    public PhieuDangKy Phieu { get; set; } = null!;
    public TaiKhoan? NguoiThu { get; set; }
}
