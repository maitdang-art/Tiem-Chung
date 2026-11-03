namespace TiemChung.Domain.Entities;

/// <summary>Bảng KhungGio (sinh tự động từ ERD – không sửa tay).</summary>
public partial class KhungGio
{
    public Guid MaKhungGio { get; set; }
    public Guid MaCoSo { get; set; }
    public DateOnly Ngay { get; set; }
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }
    public int SoLuongToiDa { get; set; }
    public int SoLuongDaDat { get; set; }

    public CoSoYTe CoSo { get; set; } = null!;

    public ICollection<PhieuDangKy> DsPhieuDangKy { get; set; } = new List<PhieuDangKy>();
}
