namespace TiemChung.Domain.Entities;

/// <summary>Bảng TaiLieuAi (sinh tự động từ ERD – không sửa tay).</summary>
public partial class TaiLieuAi
{
    public string MaTaiLieu { get; set; } = null!;
    public string MaNguoiTao { get; set; } = null!;
    public string TenTaiLieu { get; set; } = null!;
    public string LoaiTaiLieu { get; set; } = null!;
    public string DuongDanFile { get; set; } = null!;
    public bool TrangThai { get; set; }
    public DateTime NgayTao { get; set; }

    public TaiKhoan NguoiTao { get; set; } = null!;
}
