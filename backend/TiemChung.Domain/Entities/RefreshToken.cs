namespace TiemChung.Domain.Entities;

/// <summary>Bảng RefreshToken (sinh tự động từ ERD – không sửa tay).</summary>
public partial class RefreshToken
{
    public string MaRefreshToken { get; set; } = null!;
    public string MaTaiKhoan { get; set; } = null!;
    public string Token { get; set; } = null!;
    public DateTime NgayTao { get; set; }
    public DateTime NgayHetHan { get; set; }
    public DateTime HetHanKhongHoatDong { get; set; }

    public TaiKhoan TaiKhoan { get; set; } = null!;
}
