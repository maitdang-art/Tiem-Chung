namespace TiemChung.Domain.Entities;

/// <summary>Bảng LoVaccine (sinh tự động từ ERD – không sửa tay).</summary>
public partial class LoVaccine
{
    public string MaLo { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public string MaCoSo { get; set; } = null!;
    public string SoLo { get; set; } = null!;
    public DateOnly? NgaySanXuat { get; set; }
    public DateOnly HanSuDung { get; set; }
    public DateOnly NgayNhap { get; set; }
    public string NguonCap { get; set; } = null!;
    public int SoLuongNhap { get; set; }
    public int SoLuongTon { get; set; }
    public string DonViTinh { get; set; } = null!;
    public int SoLieuMoiDonVi { get; set; }
    public int SoLieuHuy { get; set; }
    public string? LyDoHuy { get; set; }

    public Vaccine Vaccine { get; set; } = null!;
    public CoSoYTe CoSo { get; set; } = null!;

    public ICollection<LichSuTiem> DsLichSuTiem { get; set; } = new List<LichSuTiem>();
}
