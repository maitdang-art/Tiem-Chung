namespace TiemChung.Domain.Entities;

/// <summary>Bảng CauHinhAi (sinh tự động từ ERD – không sửa tay).</summary>
public partial class CauHinhAi
{
    public string MaCauHinh { get; set; } = null!;
    public string MaNguoiCapNhat { get; set; } = null!;
    public string TenCauHinh { get; set; } = null!;
    public string MoHinhAi { get; set; } = null!;
    public string PromptHeThong { get; set; } = null!;
    public decimal NhietDo { get; set; }
    public bool DangSuDung { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public TaiKhoan NguoiCapNhat { get; set; } = null!;
}
