namespace TiemChung.Domain.Entities;

/// <summary>Bảng TinNhan (sinh tự động từ ERD – không sửa tay).</summary>
public partial class TinNhan
{
    public string MaTinNhan { get; set; } = null!;
    public string MaCuocTroChuyen { get; set; } = null!;
    public string? MaNguoiGui { get; set; }
    public string LoaiNguoiGui { get; set; } = null!;
    public string NoiDung { get; set; } = null!;
    public bool DaDoc { get; set; }
    public DateTime ThoiGianGui { get; set; }

    public CuocTroChuyen CuocTroChuyen { get; set; } = null!;
    public TaiKhoan? NguoiGui { get; set; }
}
