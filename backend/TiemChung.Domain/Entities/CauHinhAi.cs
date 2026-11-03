namespace TiemChung.Domain.Entities;

/// <summary>Bảng CauHinhAi (sinh tự động từ ERD – không sửa tay).</summary>
public partial class CauHinhAi
{
    public Guid MaCauHinh { get; set; }
    public Guid MaNguoiCapNhat { get; set; }
    public string TenCauHinh { get; set; } = null!;
    public string MoHinhAi { get; set; } = null!;
    public string PromptHeThong { get; set; } = null!;
    public decimal NhietDo { get; set; }
    public bool DangSuDung { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public TaiKhoan NguoiCapNhat { get; set; } = null!;
}
