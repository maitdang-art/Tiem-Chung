namespace TiemChung.Domain.Entities;

/// <summary>Bảng ChuongTrinhTiemChung (sinh tự động từ ERD – không sửa tay).</summary>
public partial class ChuongTrinhTiemChung
{
    public string MaChuongTrinh { get; set; } = null!;
    public string TenChuongTrinh { get; set; } = null!;
    public string LoaiChuongTrinh { get; set; } = null!;
    public bool MienPhi { get; set; }
    public int? DoTuoiTuThang { get; set; }
    public int? DoTuoiDenThang { get; set; }
    public string? CoQuanBanHanh { get; set; }
    public string? MoTa { get; set; }
    public bool TrangThai { get; set; }

    public ICollection<DotTiemChung> DsDotTiemChung { get; set; } = new List<DotTiemChung>();
    public ICollection<LichTiemChuongTrinh> DsLichTiemChuongTrinh { get; set; } = new List<LichTiemChuongTrinh>();
    public ICollection<Vaccine> DsVaccine { get; set; } = new List<Vaccine>();
}
