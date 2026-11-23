namespace TiemChung.Domain.Entities;

/// <summary>Bảng KhamSangLoc (sinh tự động từ ERD – không sửa tay).</summary>
public partial class KhamSangLoc
{
    public string MaKham { get; set; } = null!;
    public string MaPhieu { get; set; } = null!;
    public string MaBacSi { get; set; } = null!;
    public decimal? CanNang { get; set; }
    public decimal NhietDo { get; set; }
    public string? HuyetAp { get; set; }
    public int? NhipTim { get; set; }
    public string? KetQuaKham { get; set; }
    public string KetLuan { get; set; } = null!;
    public bool CamKetTiem { get; set; }
    public DateTime ThoiGianKham { get; set; }

    public PhieuDangKy Phieu { get; set; } = null!;
    public TaiKhoan BacSi { get; set; } = null!;
}
