namespace TiemChung.Domain.Entities;

/// <summary>Bảng LichTiemChuongTrinh (sinh tự động từ ERD – không sửa tay).</summary>
public partial class LichTiemChuongTrinh
{
    public string MaLichCt { get; set; } = null!;
    public string MaChuongTrinh { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public int MuiThu { get; set; }
    public int DoTuoiThang { get; set; }
    public bool BatBuoc { get; set; }
    public string? GhiChu { get; set; }

    public ChuongTrinhTiemChung ChuongTrinh { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
}
