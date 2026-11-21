namespace TiemChung.Domain.Entities;

/// <summary>Bảng MoiTiem (sinh tự động từ ERD – không sửa tay).</summary>
public partial class MoiTiem
{
    public string MaMoiTiem { get; set; } = null!;
    public string MaDot { get; set; } = null!;
    public string MaHoSo { get; set; } = null!;
    public string? MaNguoiThucHien { get; set; }
    public string Kenh { get; set; } = null!;
    public string TrangThai { get; set; } = null!;
    public bool TuDong { get; set; }
    public DateTime ThoiGian { get; set; }
    public string? GhiChu { get; set; }

    public DotTiemChung Dot { get; set; } = null!;
    public HoSoBenhNhan HoSo { get; set; } = null!;
    public TaiKhoan? NguoiThucHien { get; set; }
}
