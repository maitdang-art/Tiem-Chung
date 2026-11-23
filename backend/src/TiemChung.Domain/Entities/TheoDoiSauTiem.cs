namespace TiemChung.Domain.Entities;

/// <summary>Bảng TheoDoiSauTiem (sinh tự động từ ERD – không sửa tay).</summary>
public partial class TheoDoiSauTiem
{
    public string MaTheoDoi { get; set; } = null!;
    public string MaLichSu { get; set; } = null!;
    public string MaNguoiTheoDoi { get; set; } = null!;
    public DateTime ThoiGianBatDau { get; set; }
    public DateTime? ThoiGianKetThuc { get; set; }
    public bool CoPhanUng { get; set; }
    public string? MucDo { get; set; }
    public string? MoTaPhanUng { get; set; }
    public string? XuLy { get; set; }
    public string KetLuan { get; set; } = null!;

    public LichSuTiem LichSu { get; set; } = null!;
    public TaiKhoan NguoiTheoDoi { get; set; } = null!;
}
