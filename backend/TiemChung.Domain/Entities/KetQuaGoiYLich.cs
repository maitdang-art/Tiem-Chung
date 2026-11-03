namespace TiemChung.Domain.Entities;

/// <summary>Bảng KetQuaGoiYLich (sinh tự động từ ERD – không sửa tay).</summary>
public partial class KetQuaGoiYLich
{
    public Guid MaGoiY { get; set; }
    public Guid MaHoSo { get; set; }
    public Guid? MaCuocTroChuyen { get; set; }
    public Guid MaVaccine { get; set; }
    public int MuiThu { get; set; }
    public DateOnly NgayGoiY { get; set; }
    public string? GiaiThichAi { get; set; }
    public DateTime NgayTao { get; set; }

    public HoSoBenhNhan HoSo { get; set; } = null!;
    public CuocTroChuyen? CuocTroChuyen { get; set; }
    public Vaccine Vaccine { get; set; } = null!;
}
