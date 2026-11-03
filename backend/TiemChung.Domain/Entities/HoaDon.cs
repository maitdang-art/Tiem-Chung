namespace TiemChung.Domain.Entities;

/// <summary>Bảng HoaDon (sinh tự động từ ERD – không sửa tay).</summary>
public partial class HoaDon
{
    public Guid MaHoaDon { get; set; }
    public Guid MaPhieu { get; set; }
    public Guid MaNguoiLap { get; set; }
    public string SoHoaDon { get; set; } = null!;
    public decimal TongTienTruocThue { get; set; }
    public decimal ThueSuat { get; set; }
    public decimal TienThue { get; set; }
    public decimal TongThanhToan { get; set; }
    public DateTime NgayLap { get; set; }

    public PhieuDangKy Phieu { get; set; } = null!;
    public TaiKhoan NguoiLap { get; set; } = null!;
}
