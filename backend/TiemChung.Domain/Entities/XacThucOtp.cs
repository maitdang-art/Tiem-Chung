namespace TiemChung.Domain.Entities;

/// <summary>Bảng XacThucOtp (sinh tự động từ ERD – không sửa tay).</summary>
public partial class XacThucOtp
{
    public Guid MaOtp { get; set; }
    public Guid MaTaiKhoan { get; set; }
    public string MaCode { get; set; } = null!;
    public int LoaiOtp { get; set; }
    public bool DaSuDung { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayHetHan { get; set; }

    public TaiKhoan TaiKhoan { get; set; } = null!;
}
