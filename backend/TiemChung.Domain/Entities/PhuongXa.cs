namespace TiemChung.Domain.Entities;

/// <summary>Bảng PhuongXa (sinh tự động từ ERD – không sửa tay).</summary>
public partial class PhuongXa
{
    public string MaPhuongXa { get; set; } = null!;
    public string TenPhuongXa { get; set; } = null!;
    public string Loai { get; set; } = null!;

    public ICollection<CoSoYTe> DsCoSoYTe { get; set; } = new List<CoSoYTe>();
    public ICollection<DotTiemPhuongXa> DsDotTiemPhuongXa { get; set; } = new List<DotTiemPhuongXa>();
    public ICollection<HoSoBenhNhan> DsHoSoBenhNhan { get; set; } = new List<HoSoBenhNhan>();
}
