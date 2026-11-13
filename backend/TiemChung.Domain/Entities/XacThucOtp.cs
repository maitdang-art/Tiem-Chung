namespace TiemChung.Domain.Entities;

/// <summary>Bảng XacThucOtp (sinh tự động từ ERD – không sửa tay).</summary>
public partial class XacThucOtp
{
    public string MaOtp { get; set; } = null!;
    public string MaTaiKhoan { get; set; } = null!;
    public string MaCode { get; set; } = null!;
    public int LoaiOtp { get; set; }
    public bool DaSuDung { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayHetHan { get; set; }

    public TaiKhoan TaiKhoan { get; set; } = null!;
}
