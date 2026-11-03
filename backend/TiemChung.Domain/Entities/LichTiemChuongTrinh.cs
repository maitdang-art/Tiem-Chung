namespace TiemChung.Domain.Entities;

/// <summary>Bảng LichTiemChuongTrinh (sinh tự động từ ERD – không sửa tay).</summary>
public partial class LichTiemChuongTrinh
{
    public Guid MaLichCt { get; set; }
    public Guid MaChuongTrinh { get; set; }
    public Guid MaVaccine { get; set; }
    public int MuiThu { get; set; }
    public int DoTuoiThang { get; set; }
    public bool BatBuoc { get; set; }
    public string? GhiChu { get; set; }

    public ChuongTrinhTiemChung ChuongTrinh { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
