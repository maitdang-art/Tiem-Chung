namespace TiemChung.Domain.Entities;

/// <summary>Bảng LichSuTiem (sinh tự động từ ERD – không sửa tay).</summary>
public partial class LichSuTiem
{
    public string MaLichSu { get; set; } = null!;
    public string MaHoSo { get; set; } = null!;
    public string MaChiTiet { get; set; } = null!;
    public string MaVaccine { get; set; } = null!;
    public string? MaLo { get; set; }
    public string? MaDieuDuong { get; set; }
    public string? MaCoSo { get; set; }
    public int MuiThu { get; set; }
    public DateTime NgayTiem { get; set; }
    public string? ViTriTiem { get; set; }
    public DateOnly? NgayHenMuiTiep { get; set; }
    public string TrangThai { get; set; } = null!;

    public HoSoBenhNhan HoSo { get; set; } = null!;
    public ChiTietPhieuDangKy ChiTiet { get; set; } = null!;
    public Vaccine Vaccine { get; set; } = null!;
    public LoVaccine? Lo { get; set; }
    public TaiKhoan? DieuDuong { get; set; }
    public CoSoYTe? CoSo { get; set; }
}
