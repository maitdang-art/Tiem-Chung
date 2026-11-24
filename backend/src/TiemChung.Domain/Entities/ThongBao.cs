namespace TiemChung.Domain.Entities;

/// <summary>Bảng ThongBao (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ThongBao
{
    public string MaThongBao { get; set; } = null!;
    public string MaNguoiNhan { get; set; } = null!;
    public string? MaPhieu { get; set; }
    public string? MaDot { get; set; }
    public string TieuDe { get; set; } = null!;
    public string NoiDung { get; set; } = null!;
    public string LoaiThongBao { get; set; } = null!;
    public string KenhGui { get; set; } = null!;
    public bool DaDoc { get; set; }
    public DateTime NgayTao { get; set; }

    public TaiKhoan NguoiNhan { get; set; } = null!;
    public PhieuDangKy? Phieu { get; set; }
    public DotTiemChung? Dot { get; set; }

    public ICollection<NhatKyEmail> DsNhatKyEmail { get; set; } = new List<NhatKyEmail>();
}
