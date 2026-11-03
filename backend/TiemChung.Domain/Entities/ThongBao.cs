namespace TiemChung.Domain.Entities;

/// <summary>Bảng ThongBao (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ThongBao
{
    public Guid MaThongBao { get; set; }
    public Guid MaNguoiNhan { get; set; }
    public Guid? MaPhieu { get; set; }
    public Guid? MaDot { get; set; }
    public string TieuDe { get; set; } = null!;
    public string NoiDung { get; set; } = null!;
    public string LoaiThongBao { get; set; } = null!;
    public string KenhGui { get; set; } = null!;
    public bool DaDoc { get; set; }
    public DateTime NgayTao { get; set; }

    public TaiKhoan NguoiNhan { get; set; } = null!;
    public PhieuDangKy? Phieu { get; set; }
    public DotTiemChung? Dot { get; set; }
}
